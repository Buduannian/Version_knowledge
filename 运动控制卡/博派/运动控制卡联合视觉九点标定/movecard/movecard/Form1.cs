using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using movecard.Application;
using movecard.Application.Contracts;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;
using WinFormsApplication = System.Windows.Forms.Application;

namespace movecard
{
    public partial class Form1 : Form
    {
        private AppSettings settings;
        private MotionService motion;
        private CalibrationService calibration;
        private DrawingService drawing;
        private CalibrationImportService calibrationImport;
        private ICalibrationStore legacyCalibrationStore;
        private System.Windows.Forms.Timer uiTimer;
        private volatile bool closing;
        // 旧插补参数：50 pulse/ms、0.5 pulse/ms²（按 Exact 换算后的业务单位）
        private static readonly MotionSpeed GridSpeed = new MotionSpeed(31.25, 312.5);
        // 旧绘制参数：600 pulse/ms、0.2 pulse/ms²
        private static readonly MotionSpeed DrawSpeed = new MotionSpeed(375, 125);

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        /// <summary>组合根在 Program.cs 中完成，窗体只接收已装配好的服务。</summary>
        internal void Initialize(
            AppSettings appSettings,
            MotionService motionService,
            CalibrationService calibrationService,
            DrawingService drawingService,
            CalibrationImportService calibrationImportService,
            ICalibrationStore legacyStore)
        {
            settings = appSettings;
            motion = motionService;
            calibration = calibrationService;
            drawing = drawingService;
            calibrationImport = calibrationImportService;
            legacyCalibrationStore = legacyStore;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (motion == null)
                return;

            Thread thread = new Thread(monitor);
            thread.IsBackground = true;
            thread.Start();

            uiTimer = new System.Windows.Forms.Timer { Interval = 200 };
            uiTimer.Tick += (s, args) => UpdateButtonStates();
            uiTimer.Start();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;

            if (uiTimer != null)
                uiTimer.Stop();

            try
            {
                if (motion != null)
                    motion.Dispose();
            }
            catch
            {
                // 退出阶段不再抛异常
            }
        }

        private void UpdateButtonStates()
        {
            if (motion == null)
                return;

            MotionState state = motion.State;
            bool idle = state == MotionState.Idle;
            bool canJog = state == MotionState.Idle || state == MotionState.Jogging;
            bool open = state != MotionState.Closed;

            x1_left.Enabled = canJog;
            x1_right.Enabled = canJog;
            y2_up.Enabled = canJog;
            y2_down.Enabled = canJog;
            z3_up.Enabled = canJog;
            z3_down.Enabled = canJog;

            button1.Enabled = idle;
            button2.Enabled = idle;
            button3.Enabled = idle;
            button4.Enabled = idle;

            bt_start.Enabled = idle;
            button9.Enabled = idle;
            button10.Enabled = idle;
            button11.Enabled = idle;
            to_qpoint.Enabled = idle;
            solve_calibration.Enabled = idle && i >= 9;

            button7.Enabled = state == MotionState.Closed;
            button8.Enabled = open;
            bt_stop.Enabled = open;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                motion.Open(settings.Card, settings.Axes);
                MessageBox.Show("板卡打开成功");
            }
            catch (Exception)
            {
                MessageBox.Show("板卡打开失败");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            close_card();
        }
        private void close_card()
        {
            try
            {
                motion.Close();
                MessageBox.Show("板卡关闭成功");
            }
            catch (Exception)
            {
                MessageBox.Show("板卡关闭失败");
            }
        }
        // M3e：限位配置已迁至 GoogolMotionController.Open（ConfigureLimits）

        private async void Jog_move(object sender, MouseEventArgs e)
        {
            Button button = sender as Button;
            if (button == null || motion == null)
                return;

            int axisNo = ParseAxisFromName(button.Name);
            if (axisNo == 0)
                return;

            // 与迁移前一致：left / y2_down / z3_up 为负方向；200 pulse/ms 对应 125 mm/s
            double velocityMmPerSec = IsNegativeJogButton(button.Name) ? -125.0 : 125.0;

            try
            {
                await Task.Run(() => motion.StartJog(axisNo, velocityMmPerSec));
            }
            catch
            {
                // 与迁移前一致：点动失败不弹窗
            }
        }

        private void Jog_stop(object sender, MouseEventArgs e)
        {
            if (motion == null)
                return;

            try
            {
                motion.Stop();
            }
            catch
            {
                // 与迁移前一致：停止失败不弹窗
            }
        }

        private static int ParseAxisFromName(string name)
        {
            foreach (char c in name)
            {
                if (char.IsDigit(c))
                    return c - '0';
            }

            return 0;
        }

        private static bool IsNegativeJogButton(string name)
        {
            return name.Contains("left") || name.Contains("y2_down") || name.Contains("z3_up");
        }

        private void monitor()
        {
            while (!closing)
            {
                try
                {
                    if (motion != null)
                    {
                        MotionStatus status = motion.GetStatus();
                        AxisStatus ax = status.GetAxis(1);
                        AxisStatus ay = status.GetAxis(2);
                        AxisStatus az = status.GetAxis(3);

                        // 三个标签用一次 BeginInvoke 批量更新，减少 UI 线程压力
                        this.BeginInvoke(new Action(() =>
                        {
                            lbl_x_current_pos.Text = Math.Round(ax.PositionMm, 3).ToString();
                            lbl_x_current_speed.Text = Math.Round(ax.VelocityMmPerSec, 3).ToString();

                            lbl_y_current_pos.Text = Math.Round(ay.PositionMm, 3).ToString();
                            lbl_y_current_speed.Text = Math.Round(ay.VelocityMmPerSec, 3).ToString();

                            lbl_z_current_pos.Text = Math.Round(az.PositionMm, 3).ToString();
                            lbl_z_current_speed.Text = Math.Round(az.VelocityMmPerSec, 3).ToString();
                        }));
                    }
                }
                catch { /* 板卡没开时忽略 */ }

                Thread.Sleep(30);   // 10ms 太密，UI 反而卡；30~50ms 就够实时了
            }

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            try
            {
                // M4：三轴回原由 MotionService 统一调度；按钮保持禁用直到全部完成（安全性改进）
                await Task.Run(() => HomeAllSafelyAsync());
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private async Task HomeAllSafelyAsync()
        {
            if (motion == null)
                return;

            try
            {
                await motion.HomeAllAsync(new[] { 1, 2, 3 });
            }
            catch
            {
                // 与迁移前一致：回原失败不弹窗
            }
        }
        private async void button3_Click(object sender, EventArgs e)
        {
            await Task.Run(() => HomeAxisSafelyAsync(1));
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            await Task.Run(() => HomeAxisSafelyAsync(2));
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await Task.Run(() => HomeAxisSafelyAsync(3));
        }

        private async Task HomeAxisSafelyAsync(int axisNo)
        {
            if (motion == null)
                return;

            try
            {
                await motion.HomeAsync(axisNo);
            }
            catch
            {
                // 与迁移前一致：回原失败不弹窗
            }
        }
        //添加行
        private void add_row_Click(object sender, EventArgs e)
        {
            // ... 获取实际行数用于编号 ...
            int actualRowCount = dataGridView1.Rows.Count;
            if (dataGridView1.AllowUserToAddRows)
            {
                actualRowCount--;
            }
            int newNumber = actualRowCount + 1;

            // 添加新行
            int rowIndex = dataGridView1.Rows.Add();

            // 给新行的“编号”列赋值
            dataGridView1.Rows[rowIndex].Cells["index"].Value = newNumber;
            dataGridView1.Rows[rowIndex].Cells["ColType"].Value = "直线插补";


            // 设置焦点到新行的“插补类型”列
            dataGridView1.CurrentCell = dataGridView1.Rows[rowIndex].Cells["ColType"];
        }
        //删除行
        private void delete_row_Click(object sender, EventArgs e)
        {
            // 1. 检查是否有选中
            if (dataGridView1.SelectedCells.Count == 0)
            {
                MessageBox.Show("请先选中要删除的单元格或行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. 确认删除
            if (MessageBox.Show("确定要删除选中的行吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            // 3. 收集需要删除的行号（使用 HashSet 去重）
            HashSet<int> rowIndexes = new HashSet<int>();
            foreach (DataGridViewCell cell in dataGridView1.SelectedCells)
            {
                if (cell.RowIndex >= 0 && !dataGridView1.Rows[cell.RowIndex].IsNewRow)
                {
                    rowIndexes.Add(cell.RowIndex);
                }
            }

            // 4. 倒序删除行（从下往上删，防止索引错乱）
            var sortedIndexes = rowIndexes.OrderByDescending(i => i).ToList();
            foreach (int index in sortedIndexes)
            {
                dataGridView1.Rows.RemoveAt(index);
            }

            // 5. 【关键步骤】删除完成后，立即调用重新编号的方法！
            ReNumberRows();
        }
        /// <summary>
        /// 重新为第一列（编号）排序赋值，确保从 1 开始连续递增
        /// </summary>
        private void ReNumberRows()
        {
            int num = 1;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // 排除掉底部的自动新增空行 (IsNewRow)
                if (!row.IsNewRow)
                {
                    // ⚠️ 注意：这里的 "编号" 必须与设计器里该列的 (Name) 属性完全一致
                    // 如果你之前把 (Name) 改成了 index，这里请改成 row.Cells["index"]
                    // 或者直接用索引：row.Cells[0].Value = num;
                    row.Cells["index"].Value = num;
                    num++;
                }
            }
        }
        //获取当前XY平面的点
        private void save_point_Click(object sender, EventArgs e)
        {
            // 1. 如果没有当前行，先添加一行
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.Add();
                dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[1];
            }

            DataGridViewRow currentRow = dataGridView1.CurrentRow;

            // 2. 获取坐标
            double x = ExtractNumber(lbl_x_current_pos.Text);
            double y = ExtractNumber(lbl_y_current_pos.Text);
            double z = ExtractNumber(lbl_z_current_pos.Text);

            try
            {
                // 3. 按顺序寻找空位填入
                if (currentRow.Cells[2].Value == null || string.IsNullOrEmpty(currentRow.Cells[2].Value.ToString()))
                {
                    // X1 为空，存入 X1, Y1
                    currentRow.Cells[2].Value = x;
                    currentRow.Cells[3].Value = y;
                    currentRow.Cells[8].Value = z;
                }
                else if (currentRow.Cells[4].Value == null || string.IsNullOrEmpty(currentRow.Cells[4].Value.ToString()))
                {
                    // X1 已存，X2 为空，存入 X2, Y2
                    currentRow.Cells[4].Value = x;
                    currentRow.Cells[5].Value = y;
                }
                else if (currentRow.Cells[6].Value == null || string.IsNullOrEmpty(currentRow.Cells[6].Value.ToString()))
                {
                    // X1, X2 已存，X3 为空，存入 X3, Y3
                    currentRow.Cells[6].Value = x;
                    currentRow.Cells[7].Value = y;
                }
                else
                {
                    // 4. 三个点全存满了，自动新建一行，存入 X1, Y1
                    int newRowIndex = dataGridView1.Rows.Add();
                    DataGridViewRow newRow = dataGridView1.Rows[newRowIndex];

                    newRow.Cells[1].Value = "直线插补";
                    newRow.Cells[2].Value = x;
                    newRow.Cells[3].Value = y;
                    newRow.Cells[8].Value = z;

                    ReNumberRows(); // 重新排编号
                    dataGridView1.CurrentCell = newRow.Cells[1];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message);
            }
        }
        // 从字符串中提取数字（支持负数和小数）
        private double ExtractNumber(string input)
        {
            if (string.IsNullOrEmpty(input)) return 0.0;

            // 匹配负号、数字和小数点
            Match match = Regex.Match(input, @"-?\d+(\.\d+)?");
            if (match.Success && double.TryParse(match.Value, out double result))
            {
                return result;
            }
            return 0.0;
        }
        //启动插补运动
        private void bt_start_Click(object sender, EventArgs e)
        {
            Task.Factory.StartNew(new Action(() => { Run(); }), TaskCreationOptions.LongRunning);
        }
        //运行轨迹
        bool interplation_stop = default(bool);
        ManualResetEvent pause = new ManualResetEvent(true);
        private void Run()
        {
            int loop = 0;

            // 遍历 data 数据集
            foreach (DataGridViewRow item in dataGridView1.Rows)
            {
                if (interplation_stop) return;

                string typeStr = item.Cells[1].Value?.ToString();
                MotionSegment segment = null;

                if (typeStr == "直线插补")
                {
                    dataGridView1.Rows[loop].Selected = false;

                    double.TryParse(item.Cells[2].Value?.ToString(), out double x1);
                    double.TryParse(item.Cells[3].Value?.ToString(), out double y1);
                    double.TryParse(item.Cells[4].Value?.ToString(), out double x2);
                    double.TryParse(item.Cells[5].Value?.ToString(), out double y2);

                    segment = new MotionSegment(
                        SegmentKind.Line,
                        new MachinePoint(x1, y1),
                        new MachinePoint(x2, y2));
                }
                else if (typeStr == "圆弧插补")
                {
                    dataGridView1.Rows[loop].Selected = false;

                    double.TryParse(item.Cells[2].Value?.ToString(), out double x1);
                    double.TryParse(item.Cells[3].Value?.ToString(), out double y1);
                    double.TryParse(item.Cells[4].Value?.ToString(), out double x2);
                    double.TryParse(item.Cells[5].Value?.ToString(), out double y2);
                    double.TryParse(item.Cells[6].Value?.ToString(), out double x3);
                    double.TryParse(item.Cells[7].Value?.ToString(), out double y3);

                    segment = new MotionSegment(
                        SegmentKind.Arc,
                        new MachinePoint(x1, y1),
                        new MachinePoint(x3, y3),
                        new MachinePoint(x2, y2));
                }

                dataGridView1.Rows[loop == 0 ? loop : loop - 1].DefaultCellStyle.BackColor = Color.White;
                dataGridView1.Rows[loop].DefaultCellStyle.BackColor = Color.Red;
                loop++;
                pause.WaitOne();

                if (segment == null)
                    continue;

                try
                {
                    if (motion != null)
                    {
                        motion.RunPathAsync(new[] { segment }, GridSpeed)
                            .GetAwaiter()
                            .GetResult();
                    }
                }
                catch (Exception ex)
                {
                    this.BeginInvoke(new Action(() => MessageBox.Show(ex.Message)));
                }
            }
        }
        // M3d-1/M3d-2：直线、圆弧、绘制路径均已迁至 IMotionController.RunPathAsync
        //停止插补运动
        private void bt_stop_Click(object sender, EventArgs e)
        {
            try
            {
                if (motion != null)
                    motion.Stop();
            }
            catch
            {
                // 与迁移前一致：停止失败不弹窗
            }
        }
        //保存九个点
        double[] Row = new double[9];//y
        double[] Col = new double[9];//x
        //进行点位映射
        private async void to_qpoint_Click(object sender, EventArgs e)
        {
            await Task.Run(()=>point_mapping(37, 158));
        }
        //保存拍照位置
        private void button5_Click(object sender, EventArgs e)
        {
            double x1 = ExtractNumber(lbl_x_current_pos.Text);
            double y1 = ExtractNumber(lbl_y_current_pos.Text);

            string path = Path.Combine(WinFormsApplication.StartupPath, "CapturePoint.bin");

            try
            {
                using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                using (var bw = new BinaryWriter(fs))
                {
                    bw.Write(x1);
                    bw.Write(y1);
                    bw.Write(DateTime.Now.ToBinary());
                }
                // 保存成功提示
                MessageBox.Show($"拍照位置保存成功！\nX = {x1:F3}\nY = {y1:F3}",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message);
            }

        }
        //读取拍照位置
        double camera_x1 = 0;
        double camera_y1 = 0;
        private void button6_Click(object sender, EventArgs e)
        {
           
            DateTime captureTime; // 声明时间变量

            string path = Path.Combine(WinFormsApplication.StartupPath, "CapturePoint.bin");

            if (!File.Exists(path))
            {
                MessageBox.Show("还没有保存过拍照位置。");
                return;
            }

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs))
                {
                    if (fs.Length < 24)
                        throw new InvalidDataException("点位文件数据不完整。");

                    camera_x1 = br.ReadDouble();
                    camera_y1 = br.ReadDouble();
                    // 时间戳可选读，这里跳过
                    // DateTime t = DateTime.FromBinary(br.ReadInt64());
                    // 读取时间戳并赋值给 captureTime
                    captureTime = DateTime.FromBinary(br.ReadInt64());
                }

                

                // 读取成功提示（现在 captureTime 有值了，不会报错）
                MessageBox.Show($"拍照位置读取成功！\nX = {camera_x1:F3}\nY = {camera_y1:F3}\n保存时间：{captureTime:yyyy-MM-dd HH:mm:ss}",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 读取成功提示


                // 后续直接用 x1 / y1 即可
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取失败：" + ex.Message);
            }
        }

        private void point_mapping(double row, double col)
        {
            MachinePoint target = calibration.Map(new ImagePoint(row, col));

            MoveLineTo(target.X, target.Y);
        }
        //移动到拍照位置
        private void button9_Click(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                point_move(camera_x1, camera_y1);
                //// 显示到界面（可选）
                //lbl_x_current_pos.BeginInvoke(new Action(()=> lbl_x_current_pos.Text = camera_x1.ToString("F3")));
                //lbl_y_current_pos.BeginInvoke(new Action(() => lbl_y_current_pos.Text = camera_y1.ToString("F3")));
            });
            
        }
        //绘制图形
        private async void button10_Click(object sender, EventArgs e)
        {
            try
            {
                if (drawing == null)
                    return;

                await Task.Run(() => drawing.DrawAsync(settings.ContourImagePath, DrawSpeed));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //控制轴运动九个点，获取机械坐标
        private async void button11_Click(object sender, EventArgs e)
        {
            await Task.Run(Auto_Get_Points);
        }
        private void Auto_Get_Points()
        {
            i = 0;                                 // 每次进来都从 0 开始
            Sava_Point();                          // 第 1 点（用户手动移到的位置）

            double baseX = ExtractNumber(lbl_x_current_pos.Text);
            double baseY = ExtractNumber(lbl_y_current_pos.Text);
            const double step = 11.0;

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (row == 0 && col == 0) continue;   // 第 1 点已存

                    // ★ Z 型关键：奇数行把列翻转（2-col）
                    int realCol = (row % 2 == 0) ? col : (2 - col);

                    double tx = baseX + realCol * step;
                    double ty = baseY + row * step;

                    point_move(tx, ty);
                    Thread.Sleep(100);
                    Sava_Point();
                }
            }
        }


        //以当前位置为起点运动到指定点位
        private void point_move(double x,double y)
        {
            MoveLineTo(x, y);
        }

        // 以界面显示的当前位置为起点，直线运动到目标点（与迁移前 LineInterpolation 两段下发一致）
        private void MoveLineTo(double x, double y)
        {
            if (motion == null)
                return;

            double x1 = ExtractNumber(lbl_x_current_pos.Text);
            double y1 = ExtractNumber(lbl_y_current_pos.Text);

            var segment = new MotionSegment(
                SegmentKind.Line,
                new MachinePoint(x1, y1),
                new MachinePoint(x, y));

            motion.RunPathAsync(new[] { segment }, GridSpeed)
                .GetAwaiter()
                .GetResult();
        }

       

        private volatile int i = 0;
        private void save_ninepoint_Click(object sender, EventArgs e)
        {
            Sava_Point();
        }
        private void Sava_Point()
        {
            if (i >= 9)
            {
                MessageBox.Show("九点记录成功");
                return;
            }

            Row[i] = ExtractNumber(lbl_x_current_pos.Text);
            Col[i] = ExtractNumber(lbl_y_current_pos.Text);

            i++;
            if (i == 9)
            {
                // 把 double[] 转换成 Halcon 能直接识别的字符串格式
                string halconX = "[" + string.Join(", ", Row) + "]";
                string halconY = "[" + string.Join(", ", Col) + "]";

                // 拼接要保存的内容
                string content = "====== 请把以下代码复制到 Halcon 中 ======\r\n\r\n" +
                                 "MachineX := " + halconX + "\r\n\r\n" +
                                 "MachineY := " + halconY;

                // 保存到桌面（你也可以改成 D 盘或你的项目路径）
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = System.IO.Path.Combine(desktopPath, "Halcon标定数据.txt");

                // 写入文件
                System.IO.File.WriteAllText(filePath, content);

                MessageBox.Show("9个点记录完毕！\n标定数据已保存到电脑桌面的 [Halcon标定数据.txt] 文件中。", "提示");
            }
        }

        private void read_file_Click(object sender, EventArgs e)
        {
            try
            {
                if (legacyCalibrationStore == null)
                    return;

                calibration.Adopt(legacyCalibrationStore.Load());
                MessageBox.Show("反射关系读取成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取失败：" + ex.Message);
            }
        }

        /// <summary>方案 A：导入 9 个像素点（每行 row,col），与已记录的机械点配对求解并保存 JSON。</summary>
        private void solve_calibration_Click(object sender, EventArgs e)
        {
            if (calibrationImport == null)
                return;

            if (i < 9)
            {
                MessageBox.Show("请先完成九点取点（当前 " + i + "/9）", "提示");
                return;
            }

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "选择 9 个像素点文件（每行 row,col，顺序与取点顺序一致）";
                dialog.Filter = "像素点文件 (*.csv;*.txt)|*.csv;*.txt|所有文件 (*.*)|*.*";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                var machinePoints = new List<MachinePoint>(9);
                for (int k = 0; k < 9; k++)
                {
                    machinePoints.Add(new MachinePoint(Row[k], Col[k]));
                }

                try
                {
                    CalibrationData data = calibrationImport.SolveFromFile(dialog.FileName, machinePoints);
                    MessageBox.Show(
                        "标定完成\n残差 RMS：" + data.RmsErrorMm.ToString("F4") + " mm\n已保存 calibration.json",
                        "提示");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("标定失败：" + ex.Message, "错误");
                }
            }
        }
    }
}
