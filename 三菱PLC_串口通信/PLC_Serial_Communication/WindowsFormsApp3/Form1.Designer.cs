namespace WindowsFormsApp3
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.bt_save_para = new System.Windows.Forms.Button();
            this.bt_open = new System.Windows.Forms.Button();
            this.bt_close = new System.Windows.Forms.Button();
            this.bt_loop = new System.Windows.Forms.Button();
            this.bt_reset = new System.Windows.Forms.Button();
            this.串口号 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_port_name = new System.Windows.Forms.ComboBox();
            this.cmb_parity = new System.Windows.Forms.ComboBox();
            this.cmb_stop_bit = new System.Windows.Forms.ComboBox();
            this.cmb_data_bit = new System.Windows.Forms.ComboBox();
            this.cmb_baud = new System.Windows.Forms.ComboBox();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.bt_1 = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.bt_1_left = new System.Windows.Forms.Button();
            this.bt_1_start_pos = new System.Windows.Forms.Button();
            this.lbl_1_pos = new System.Windows.Forms.TextBox();
            this.lbl_1_end_pos = new System.Windows.Forms.TextBox();
            this.lbl_1_start_pos = new System.Windows.Forms.TextBox();
            this.lbl_2_pos = new System.Windows.Forms.TextBox();
            this.bt_1_loop = new System.Windows.Forms.Button();
            this.bt_2_loop = new System.Windows.Forms.Button();
            this.lbl_2_start_pos = new System.Windows.Forms.TextBox();
            this.lbl_2_end_pos = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bt_12 = new System.Windows.Forms.Button();
            this.lbl_12 = new System.Windows.Forms.Label();
            this.bt_11 = new System.Windows.Forms.Button();
            this.lbl_11 = new System.Windows.Forms.Label();
            this.bt_10 = new System.Windows.Forms.Button();
            this.lbl_10 = new System.Windows.Forms.Label();
            this.bt_9 = new System.Windows.Forms.Button();
            this.lbl_9 = new System.Windows.Forms.Label();
            this.bt_8 = new System.Windows.Forms.Button();
            this.lbl_8 = new System.Windows.Forms.Label();
            this.bt_7 = new System.Windows.Forms.Button();
            this.lbl_7 = new System.Windows.Forms.Label();
            this.bt_6 = new System.Windows.Forms.Button();
            this.lbl_6 = new System.Windows.Forms.Label();
            this.bt_5 = new System.Windows.Forms.Button();
            this.lbl_5 = new System.Windows.Forms.Label();
            this.bt_4 = new System.Windows.Forms.Button();
            this.lbl_4 = new System.Windows.Forms.Label();
            this.bt_3 = new System.Windows.Forms.Button();
            this.lbl_3 = new System.Windows.Forms.Label();
            this.bt_2 = new System.Windows.Forms.Button();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.lbl_client_statu = new System.Windows.Forms.Label();
            this.bt_2_left = new System.Windows.Forms.Button();
            this.bt_2_right = new System.Windows.Forms.Button();
            this.bt_1_right = new System.Windows.Forms.Button();
            this.bt_1_end_pos = new System.Windows.Forms.Button();
            this.bt_2_end_pos = new System.Windows.Forms.Button();
            this.bt_2_start_pos = new System.Windows.Forms.Button();
            this.label21 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.trackBar3 = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.bt_close_light = new System.Windows.Forms.Button();
            this.bt_open_light = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_save_para
            // 
            this.bt_save_para.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_save_para.Location = new System.Drawing.Point(66, 222);
            this.bt_save_para.Name = "bt_save_para";
            this.bt_save_para.Size = new System.Drawing.Size(100, 35);
            this.bt_save_para.TabIndex = 0;
            this.bt_save_para.Text = "保存数据";
            this.bt_save_para.UseVisualStyleBackColor = false;
            this.bt_save_para.Click += new System.EventHandler(this.bt_save_para_Click);
            // 
            // bt_open
            // 
            this.bt_open.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_open.Location = new System.Drawing.Point(66, 281);
            this.bt_open.Name = "bt_open";
            this.bt_open.Size = new System.Drawing.Size(100, 40);
            this.bt_open.TabIndex = 1;
            this.bt_open.Text = "打开串口";
            this.bt_open.UseVisualStyleBackColor = false;
            this.bt_open.Click += new System.EventHandler(this.bt_open_Click);
            // 
            // bt_close
            // 
            this.bt_close.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_close.Location = new System.Drawing.Point(66, 345);
            this.bt_close.Name = "bt_close";
            this.bt_close.Size = new System.Drawing.Size(100, 37);
            this.bt_close.TabIndex = 2;
            this.bt_close.Text = "关闭串口";
            this.bt_close.UseVisualStyleBackColor = false;
            this.bt_close.Click += new System.EventHandler(this.bt_close_Click);
            // 
            // bt_loop
            // 
            this.bt_loop.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_loop.Location = new System.Drawing.Point(396, 254);
            this.bt_loop.Name = "bt_loop";
            this.bt_loop.Size = new System.Drawing.Size(90, 50);
            this.bt_loop.TabIndex = 3;
            this.bt_loop.Text = "循环点亮";
            this.bt_loop.UseVisualStyleBackColor = false;
            this.bt_loop.Click += new System.EventHandler(this.bt_loop_Click);
            // 
            // bt_reset
            // 
            this.bt_reset.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_reset.Location = new System.Drawing.Point(579, 254);
            this.bt_reset.Name = "bt_reset";
            this.bt_reset.Size = new System.Drawing.Size(90, 50);
            this.bt_reset.TabIndex = 4;
            this.bt_reset.Text = "复位";
            this.bt_reset.UseVisualStyleBackColor = false;
            this.bt_reset.Click += new System.EventHandler(this.bt_reset_Click);
            // 
            // 串口号
            // 
            this.串口号.AutoSize = true;
            this.串口号.Location = new System.Drawing.Point(13, 36);
            this.串口号.Name = "串口号";
            this.串口号.Size = new System.Drawing.Size(67, 15);
            this.串口号.TabIndex = 5;
            this.串口号.Text = "串口号：";
            this.串口号.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "波特率：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "数据位：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "停止位：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "校验位：";
            // 
            // cmb_port_name
            // 
            this.cmb_port_name.FormattingEnabled = true;
            this.cmb_port_name.Location = new System.Drawing.Point(83, 28);
            this.cmb_port_name.Name = "cmb_port_name";
            this.cmb_port_name.Size = new System.Drawing.Size(121, 23);
            this.cmb_port_name.TabIndex = 10;
            // 
            // cmb_parity
            // 
            this.cmb_parity.FormattingEnabled = true;
            this.cmb_parity.Location = new System.Drawing.Point(83, 178);
            this.cmb_parity.Name = "cmb_parity";
            this.cmb_parity.Size = new System.Drawing.Size(121, 23);
            this.cmb_parity.TabIndex = 11;
            // 
            // cmb_stop_bit
            // 
            this.cmb_stop_bit.FormattingEnabled = true;
            this.cmb_stop_bit.Location = new System.Drawing.Point(83, 144);
            this.cmb_stop_bit.Name = "cmb_stop_bit";
            this.cmb_stop_bit.Size = new System.Drawing.Size(121, 23);
            this.cmb_stop_bit.TabIndex = 12;
            // 
            // cmb_data_bit
            // 
            this.cmb_data_bit.FormattingEnabled = true;
            this.cmb_data_bit.Location = new System.Drawing.Point(83, 108);
            this.cmb_data_bit.Name = "cmb_data_bit";
            this.cmb_data_bit.Size = new System.Drawing.Size(121, 23);
            this.cmb_data_bit.TabIndex = 13;
            // 
            // cmb_baud
            // 
            this.cmb_baud.FormattingEnabled = true;
            this.cmb_baud.Location = new System.Drawing.Point(83, 64);
            this.cmb_baud.Name = "cmb_baud";
            this.cmb_baud.Size = new System.Drawing.Size(121, 23);
            this.cmb_baud.TabIndex = 14;
            // 
            // lbl_1
            // 
            this.lbl_1.BackColor = System.Drawing.Color.Green;
            this.lbl_1.Location = new System.Drawing.Point(32, 5);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(43, 38);
            this.lbl_1.TabIndex = 15;
            this.lbl_1.Click += new System.EventHandler(this.lbl_1_Click);
            // 
            // bt_1
            // 
            this.bt_1.Location = new System.Drawing.Point(32, 59);
            this.bt_1.Name = "bt_1";
            this.bt_1.Size = new System.Drawing.Size(43, 38);
            this.bt_1.TabIndex = 28;
            this.bt_1.Text = "0";
            this.bt_1.UseVisualStyleBackColor = true;
            this.bt_1.Click += new System.EventHandler(this.ChuFa);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label18.Location = new System.Drawing.Point(919, 28);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(92, 17);
            this.label18.TabIndex = 40;
            this.label18.Text = "马达1坐标：";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label19.Location = new System.Drawing.Point(919, 67);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(92, 17);
            this.label19.TabIndex = 41;
            this.label19.Text = "马达2坐标：";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label20.Location = new System.Drawing.Point(868, 266);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(137, 17);
            this.label20.TabIndex = 42;
            this.label20.Text = "马达1起始点坐标：";
            // 
            // bt_1_left
            // 
            this.bt_1_left.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_1_left.Location = new System.Drawing.Point(970, 132);
            this.bt_1_left.Name = "bt_1_left";
            this.bt_1_left.Size = new System.Drawing.Size(106, 31);
            this.bt_1_left.TabIndex = 44;
            this.bt_1_left.Text = "<--马达1";
            this.bt_1_left.UseVisualStyleBackColor = false;
            this.bt_1_left.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Jog_Move);
            this.bt_1_left.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Jog_Stop);
            // 
            // bt_1_start_pos
            // 
            this.bt_1_start_pos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_1_start_pos.Location = new System.Drawing.Point(1203, 260);
            this.bt_1_start_pos.Name = "bt_1_start_pos";
            this.bt_1_start_pos.Size = new System.Drawing.Size(75, 23);
            this.bt_1_start_pos.TabIndex = 48;
            this.bt_1_start_pos.Text = "记录";
            this.bt_1_start_pos.UseVisualStyleBackColor = false;
            // 
            // lbl_1_pos
            // 
            this.lbl_1_pos.Location = new System.Drawing.Point(1015, 18);
            this.lbl_1_pos.Name = "lbl_1_pos";
            this.lbl_1_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_1_pos.TabIndex = 50;
            // 
            // lbl_1_end_pos
            // 
            this.lbl_1_end_pos.Location = new System.Drawing.Point(1009, 296);
            this.lbl_1_end_pos.Name = "lbl_1_end_pos";
            this.lbl_1_end_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_1_end_pos.TabIndex = 51;
            // 
            // lbl_1_start_pos
            // 
            this.lbl_1_start_pos.Location = new System.Drawing.Point(1009, 260);
            this.lbl_1_start_pos.Name = "lbl_1_start_pos";
            this.lbl_1_start_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_1_start_pos.TabIndex = 52;
            // 
            // lbl_2_pos
            // 
            this.lbl_2_pos.Location = new System.Drawing.Point(1015, 61);
            this.lbl_2_pos.Name = "lbl_2_pos";
            this.lbl_2_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_2_pos.TabIndex = 53;
            // 
            // bt_1_loop
            // 
            this.bt_1_loop.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_1_loop.Location = new System.Drawing.Point(1015, 327);
            this.bt_1_loop.Name = "bt_1_loop";
            this.bt_1_loop.Size = new System.Drawing.Size(89, 38);
            this.bt_1_loop.TabIndex = 54;
            this.bt_1_loop.Text = "循环";
            this.bt_1_loop.UseVisualStyleBackColor = false;
            // 
            // bt_2_loop
            // 
            this.bt_2_loop.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_2_loop.Location = new System.Drawing.Point(1026, 443);
            this.bt_2_loop.Name = "bt_2_loop";
            this.bt_2_loop.Size = new System.Drawing.Size(78, 38);
            this.bt_2_loop.TabIndex = 61;
            this.bt_2_loop.Text = "循环";
            this.bt_2_loop.UseVisualStyleBackColor = false;
            // 
            // lbl_2_start_pos
            // 
            this.lbl_2_start_pos.Location = new System.Drawing.Point(1009, 376);
            this.lbl_2_start_pos.Name = "lbl_2_start_pos";
            this.lbl_2_start_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_2_start_pos.TabIndex = 60;
            // 
            // lbl_2_end_pos
            // 
            this.lbl_2_end_pos.Location = new System.Drawing.Point(1009, 412);
            this.lbl_2_end_pos.Name = "lbl_2_end_pos";
            this.lbl_2_end_pos.Size = new System.Drawing.Size(188, 25);
            this.lbl_2_end_pos.TabIndex = 59;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label25.Location = new System.Drawing.Point(41, 423);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(69, 17);
            this.label25.TabIndex = 63;
            this.label25.Text = "连接状态";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bt_12);
            this.panel1.Controls.Add(this.lbl_12);
            this.panel1.Controls.Add(this.bt_11);
            this.panel1.Controls.Add(this.lbl_11);
            this.panel1.Controls.Add(this.bt_10);
            this.panel1.Controls.Add(this.lbl_10);
            this.panel1.Controls.Add(this.bt_9);
            this.panel1.Controls.Add(this.lbl_9);
            this.panel1.Controls.Add(this.bt_8);
            this.panel1.Controls.Add(this.lbl_8);
            this.panel1.Controls.Add(this.bt_7);
            this.panel1.Controls.Add(this.lbl_7);
            this.panel1.Controls.Add(this.bt_6);
            this.panel1.Controls.Add(this.lbl_6);
            this.panel1.Controls.Add(this.bt_5);
            this.panel1.Controls.Add(this.lbl_5);
            this.panel1.Controls.Add(this.bt_4);
            this.panel1.Controls.Add(this.lbl_4);
            this.panel1.Controls.Add(this.bt_3);
            this.panel1.Controls.Add(this.lbl_3);
            this.panel1.Controls.Add(this.bt_2);
            this.panel1.Controls.Add(this.lbl_2);
            this.panel1.Controls.Add(this.bt_1);
            this.panel1.Controls.Add(this.lbl_1);
            this.panel1.Location = new System.Drawing.Point(230, 18);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(626, 230);
            this.panel1.TabIndex = 64;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // bt_12
            // 
            this.bt_12.Location = new System.Drawing.Point(561, 181);
            this.bt_12.Name = "bt_12";
            this.bt_12.Size = new System.Drawing.Size(43, 38);
            this.bt_12.TabIndex = 61;
            this.bt_12.Text = "11";
            this.bt_12.UseVisualStyleBackColor = true;
            this.bt_12.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_12
            // 
            this.lbl_12.BackColor = System.Drawing.Color.Green;
            this.lbl_12.Location = new System.Drawing.Point(558, 129);
            this.lbl_12.Name = "lbl_12";
            this.lbl_12.Size = new System.Drawing.Size(43, 38);
            this.lbl_12.TabIndex = 60;
            // 
            // bt_11
            // 
            this.bt_11.Location = new System.Drawing.Point(439, 181);
            this.bt_11.Name = "bt_11";
            this.bt_11.Size = new System.Drawing.Size(43, 38);
            this.bt_11.TabIndex = 59;
            this.bt_11.Text = "10";
            this.bt_11.UseVisualStyleBackColor = true;
            this.bt_11.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_11
            // 
            this.lbl_11.BackColor = System.Drawing.Color.Green;
            this.lbl_11.Location = new System.Drawing.Point(436, 129);
            this.lbl_11.Name = "lbl_11";
            this.lbl_11.Size = new System.Drawing.Size(43, 38);
            this.lbl_11.TabIndex = 58;
            // 
            // bt_10
            // 
            this.bt_10.Location = new System.Drawing.Point(335, 181);
            this.bt_10.Name = "bt_10";
            this.bt_10.Size = new System.Drawing.Size(43, 38);
            this.bt_10.TabIndex = 57;
            this.bt_10.Text = "9";
            this.bt_10.UseVisualStyleBackColor = true;
            this.bt_10.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_10
            // 
            this.lbl_10.BackColor = System.Drawing.Color.Green;
            this.lbl_10.Location = new System.Drawing.Point(332, 129);
            this.lbl_10.Name = "lbl_10";
            this.lbl_10.Size = new System.Drawing.Size(43, 38);
            this.lbl_10.TabIndex = 56;
            // 
            // bt_9
            // 
            this.bt_9.Location = new System.Drawing.Point(213, 181);
            this.bt_9.Name = "bt_9";
            this.bt_9.Size = new System.Drawing.Size(43, 38);
            this.bt_9.TabIndex = 55;
            this.bt_9.Text = "8";
            this.bt_9.UseVisualStyleBackColor = true;
            this.bt_9.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_9
            // 
            this.lbl_9.BackColor = System.Drawing.Color.Green;
            this.lbl_9.Location = new System.Drawing.Point(210, 129);
            this.lbl_9.Name = "lbl_9";
            this.lbl_9.Size = new System.Drawing.Size(43, 38);
            this.lbl_9.TabIndex = 54;
            // 
            // bt_8
            // 
            this.bt_8.Location = new System.Drawing.Point(124, 181);
            this.bt_8.Name = "bt_8";
            this.bt_8.Size = new System.Drawing.Size(43, 38);
            this.bt_8.TabIndex = 53;
            this.bt_8.Text = "7";
            this.bt_8.UseVisualStyleBackColor = true;
            this.bt_8.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_8
            // 
            this.lbl_8.BackColor = System.Drawing.Color.Green;
            this.lbl_8.Location = new System.Drawing.Point(121, 129);
            this.lbl_8.Name = "lbl_8";
            this.lbl_8.Size = new System.Drawing.Size(43, 38);
            this.lbl_8.TabIndex = 52;
            // 
            // bt_7
            // 
            this.bt_7.Location = new System.Drawing.Point(32, 181);
            this.bt_7.Name = "bt_7";
            this.bt_7.Size = new System.Drawing.Size(43, 38);
            this.bt_7.TabIndex = 51;
            this.bt_7.Text = "6";
            this.bt_7.UseVisualStyleBackColor = true;
            this.bt_7.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_7
            // 
            this.lbl_7.BackColor = System.Drawing.Color.Green;
            this.lbl_7.Location = new System.Drawing.Point(29, 129);
            this.lbl_7.Name = "lbl_7";
            this.lbl_7.Size = new System.Drawing.Size(43, 38);
            this.lbl_7.TabIndex = 50;
            // 
            // bt_6
            // 
            this.bt_6.Location = new System.Drawing.Point(561, 59);
            this.bt_6.Name = "bt_6";
            this.bt_6.Size = new System.Drawing.Size(43, 38);
            this.bt_6.TabIndex = 49;
            this.bt_6.Text = "5";
            this.bt_6.UseVisualStyleBackColor = true;
            this.bt_6.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_6
            // 
            this.lbl_6.BackColor = System.Drawing.Color.Green;
            this.lbl_6.Location = new System.Drawing.Point(561, 5);
            this.lbl_6.Name = "lbl_6";
            this.lbl_6.Size = new System.Drawing.Size(43, 38);
            this.lbl_6.TabIndex = 48;
            // 
            // bt_5
            // 
            this.bt_5.Location = new System.Drawing.Point(439, 59);
            this.bt_5.Name = "bt_5";
            this.bt_5.Size = new System.Drawing.Size(43, 38);
            this.bt_5.TabIndex = 47;
            this.bt_5.Text = "4";
            this.bt_5.UseVisualStyleBackColor = true;
            this.bt_5.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_5
            // 
            this.lbl_5.BackColor = System.Drawing.Color.Green;
            this.lbl_5.Location = new System.Drawing.Point(439, 5);
            this.lbl_5.Name = "lbl_5";
            this.lbl_5.Size = new System.Drawing.Size(43, 38);
            this.lbl_5.TabIndex = 46;
            // 
            // bt_4
            // 
            this.bt_4.Location = new System.Drawing.Point(335, 59);
            this.bt_4.Name = "bt_4";
            this.bt_4.Size = new System.Drawing.Size(43, 38);
            this.bt_4.TabIndex = 45;
            this.bt_4.Text = "3";
            this.bt_4.UseVisualStyleBackColor = true;
            this.bt_4.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_4
            // 
            this.lbl_4.BackColor = System.Drawing.Color.Green;
            this.lbl_4.Location = new System.Drawing.Point(335, 5);
            this.lbl_4.Name = "lbl_4";
            this.lbl_4.Size = new System.Drawing.Size(43, 38);
            this.lbl_4.TabIndex = 44;
            // 
            // bt_3
            // 
            this.bt_3.Location = new System.Drawing.Point(213, 59);
            this.bt_3.Name = "bt_3";
            this.bt_3.Size = new System.Drawing.Size(43, 38);
            this.bt_3.TabIndex = 43;
            this.bt_3.Text = "2";
            this.bt_3.UseVisualStyleBackColor = true;
            this.bt_3.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_3
            // 
            this.lbl_3.BackColor = System.Drawing.Color.Green;
            this.lbl_3.Location = new System.Drawing.Point(213, 5);
            this.lbl_3.Name = "lbl_3";
            this.lbl_3.Size = new System.Drawing.Size(43, 38);
            this.lbl_3.TabIndex = 42;
            // 
            // bt_2
            // 
            this.bt_2.Location = new System.Drawing.Point(124, 59);
            this.bt_2.Name = "bt_2";
            this.bt_2.Size = new System.Drawing.Size(43, 38);
            this.bt_2.TabIndex = 41;
            this.bt_2.Text = "1";
            this.bt_2.UseVisualStyleBackColor = true;
            this.bt_2.Click += new System.EventHandler(this.ChuFa);
            // 
            // lbl_2
            // 
            this.lbl_2.BackColor = System.Drawing.Color.Green;
            this.lbl_2.Location = new System.Drawing.Point(124, 5);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(43, 38);
            this.lbl_2.TabIndex = 40;
            // 
            // lbl_client_statu
            // 
            this.lbl_client_statu.BackColor = System.Drawing.Color.Green;
            this.lbl_client_statu.Location = new System.Drawing.Point(114, 415);
            this.lbl_client_statu.Name = "lbl_client_statu";
            this.lbl_client_statu.Size = new System.Drawing.Size(43, 38);
            this.lbl_client_statu.TabIndex = 62;
            // 
            // bt_2_left
            // 
            this.bt_2_left.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_2_left.Location = new System.Drawing.Point(970, 178);
            this.bt_2_left.Name = "bt_2_left";
            this.bt_2_left.Size = new System.Drawing.Size(106, 31);
            this.bt_2_left.TabIndex = 65;
            this.bt_2_left.Text = "<--马达2";
            this.bt_2_left.UseVisualStyleBackColor = false;

            this.bt_2_left.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Jog_Move);
            this.bt_2_left.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Jog_Stop);
            // 
            // bt_2_right
            // 
            this.bt_2_right.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_2_right.Location = new System.Drawing.Point(1127, 178);
            this.bt_2_right.Name = "bt_2_right";
            this.bt_2_right.Size = new System.Drawing.Size(106, 31);
            this.bt_2_right.TabIndex = 67;
            this.bt_2_right.Text = "马达2-->";
            this.bt_2_right.UseVisualStyleBackColor = false;

            this.bt_2_right.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Jog_Move);
            this.bt_2_right.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Jog_Stop);
            // 
            // bt_1_right
            // 
            this.bt_1_right.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_1_right.Location = new System.Drawing.Point(1127, 132);
            this.bt_1_right.Name = "bt_1_right";
            this.bt_1_right.Size = new System.Drawing.Size(106, 31);
            this.bt_1_right.TabIndex = 66;
            this.bt_1_right.Text = "马达1-->";
            this.bt_1_right.UseVisualStyleBackColor = false;

            this.bt_1_right.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Jog_Move);
            this.bt_1_right.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Jog_Stop);
            // 
            // bt_1_end_pos
            // 
            this.bt_1_end_pos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_1_end_pos.Location = new System.Drawing.Point(1203, 300);
            this.bt_1_end_pos.Name = "bt_1_end_pos";
            this.bt_1_end_pos.Size = new System.Drawing.Size(75, 23);
            this.bt_1_end_pos.TabIndex = 68;
            this.bt_1_end_pos.Text = "记录";
            this.bt_1_end_pos.UseVisualStyleBackColor = false;
            // 
            // bt_2_end_pos
            // 
            this.bt_2_end_pos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_2_end_pos.Location = new System.Drawing.Point(1203, 415);
            this.bt_2_end_pos.Name = "bt_2_end_pos";
            this.bt_2_end_pos.Size = new System.Drawing.Size(75, 23);
            this.bt_2_end_pos.TabIndex = 70;
            this.bt_2_end_pos.Text = "记录";
            this.bt_2_end_pos.UseVisualStyleBackColor = false;
            // 
            // bt_2_start_pos
            // 
            this.bt_2_start_pos.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_2_start_pos.Location = new System.Drawing.Point(1203, 375);
            this.bt_2_start_pos.Name = "bt_2_start_pos";
            this.bt_2_start_pos.Size = new System.Drawing.Size(75, 23);
            this.bt_2_start_pos.TabIndex = 69;
            this.bt_2_start_pos.Text = "记录";
            this.bt_2_start_pos.UseVisualStyleBackColor = false;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label21.Location = new System.Drawing.Point(868, 308);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(137, 17);
            this.label21.TabIndex = 71;
            this.label21.Text = "马达1结束点坐标：";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label24.Location = new System.Drawing.Point(868, 383);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(137, 17);
            this.label24.TabIndex = 72;
            this.label24.Text = "马达2起始点坐标：";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label26.Location = new System.Drawing.Point(868, 415);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(137, 17);
            this.label26.TabIndex = 73;
            this.label26.Text = "马达2结束点坐标：";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(248, 284);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(97, 19);
            this.checkBox1.TabIndex = 74;
            this.checkBox1.Text = "运行逻辑1";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(248, 327);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(97, 19);
            this.checkBox2.TabIndex = 75;
            this.checkBox2.Text = "运行逻辑2";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // trackBar3
            // 
            this.trackBar3.Location = new System.Drawing.Point(396, 423);
            this.trackBar3.Maximum = 255;
            this.trackBar3.Name = "trackBar3";
            this.trackBar3.Size = new System.Drawing.Size(339, 56);
            this.trackBar3.TabIndex = 77;
            this.trackBar3.Scroll += new System.EventHandler(this.trackBar3_Scroll);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(312, 425);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 78;
            this.label1.Text = "光源控制：";
            // 
            // bt_close_light
            // 
            this.bt_close_light.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_close_light.Location = new System.Drawing.Point(547, 485);
            this.bt_close_light.Name = "bt_close_light";
            this.bt_close_light.Size = new System.Drawing.Size(100, 40);
            this.bt_close_light.TabIndex = 79;
            this.bt_close_light.Text = "关闭串口";
            this.bt_close_light.UseVisualStyleBackColor = false;
            this.bt_close_light.Click += new System.EventHandler(this.bt_close_light_Click);
            // 
            // bt_open_light
            // 
            this.bt_open_light.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bt_open_light.Location = new System.Drawing.Point(417, 485);
            this.bt_open_light.Name = "bt_open_light";
            this.bt_open_light.Size = new System.Drawing.Size(100, 40);
            this.bt_open_light.TabIndex = 80;
            this.bt_open_light.Text = "打开串口";
            this.bt_open_light.UseVisualStyleBackColor = false;
            this.bt_open_light.Click += new System.EventHandler(this.bt_open_light_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(741, 425);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(15, 15);
            this.label8.TabIndex = 81;
            this.label8.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 682);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.bt_open_light);
            this.Controls.Add(this.bt_close_light);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.trackBar3);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.bt_2_end_pos);
            this.Controls.Add(this.bt_2_start_pos);
            this.Controls.Add(this.bt_1_end_pos);
            this.Controls.Add(this.bt_2_right);
            this.Controls.Add(this.bt_1_right);
            this.Controls.Add(this.bt_2_left);
            this.Controls.Add(this.lbl_client_statu);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.bt_2_loop);
            this.Controls.Add(this.lbl_2_start_pos);
            this.Controls.Add(this.lbl_2_end_pos);
            this.Controls.Add(this.bt_1_loop);
            this.Controls.Add(this.lbl_2_pos);
            this.Controls.Add(this.lbl_1_start_pos);
            this.Controls.Add(this.lbl_1_end_pos);
            this.Controls.Add(this.lbl_1_pos);
            this.Controls.Add(this.bt_1_start_pos);
            this.Controls.Add(this.bt_1_left);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.cmb_baud);
            this.Controls.Add(this.cmb_data_bit);
            this.Controls.Add(this.cmb_stop_bit);
            this.Controls.Add(this.cmb_parity);
            this.Controls.Add(this.cmb_port_name);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.串口号);
            this.Controls.Add(this.bt_reset);
            this.Controls.Add(this.bt_loop);
            this.Controls.Add(this.bt_close);
            this.Controls.Add(this.bt_open);
            this.Controls.Add(this.bt_save_para);
            this.Name = "Form1";
            this.Text = "PLC窗口";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.ChuFa);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_save_para;
        private System.Windows.Forms.Button bt_open;
        private System.Windows.Forms.Button bt_close;
        private System.Windows.Forms.Button bt_loop;
        private System.Windows.Forms.Button bt_reset;
        private System.Windows.Forms.Label 串口号;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_port_name;
        private System.Windows.Forms.ComboBox cmb_parity;
        private System.Windows.Forms.ComboBox cmb_stop_bit;
        private System.Windows.Forms.ComboBox cmb_data_bit;
        private System.Windows.Forms.ComboBox cmb_baud;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.Button bt_1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button bt_1_left;
        private System.Windows.Forms.Button bt_1_start_pos;
        private System.Windows.Forms.TextBox lbl_1_pos;
        private System.Windows.Forms.TextBox lbl_1_end_pos;
        private System.Windows.Forms.TextBox lbl_1_start_pos;
        private System.Windows.Forms.TextBox lbl_2_pos;
        private System.Windows.Forms.Button bt_1_loop;
        private System.Windows.Forms.Button bt_2_loop;
        private System.Windows.Forms.TextBox lbl_2_start_pos;
        private System.Windows.Forms.TextBox lbl_2_end_pos;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button bt_5;
        private System.Windows.Forms.Label lbl_5;
        private System.Windows.Forms.Button bt_4;
        private System.Windows.Forms.Label lbl_4;
        private System.Windows.Forms.Button bt_3;
        private System.Windows.Forms.Label lbl_3;
        private System.Windows.Forms.Button bt_2;
        private System.Windows.Forms.Label lbl_2;
        private System.Windows.Forms.Button bt_6;
        private System.Windows.Forms.Label lbl_6;
        private System.Windows.Forms.Button bt_12;
        private System.Windows.Forms.Label lbl_12;
        private System.Windows.Forms.Button bt_11;
        private System.Windows.Forms.Label lbl_11;
        private System.Windows.Forms.Button bt_10;
        private System.Windows.Forms.Label lbl_10;
        private System.Windows.Forms.Button bt_9;
        private System.Windows.Forms.Label lbl_9;
        private System.Windows.Forms.Button bt_8;
        private System.Windows.Forms.Label lbl_8;
        private System.Windows.Forms.Button bt_7;
        private System.Windows.Forms.Label lbl_7;
        private System.Windows.Forms.Label lbl_client_statu;
        private System.Windows.Forms.Button bt_2_left;
        private System.Windows.Forms.Button bt_2_right;
        private System.Windows.Forms.Button bt_1_right;
        private System.Windows.Forms.Button bt_1_end_pos;
        private System.Windows.Forms.Button bt_2_end_pos;
        private System.Windows.Forms.Button bt_2_start_pos;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.TrackBar trackBar3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bt_close_light;
        private System.Windows.Forms.Button bt_open_light;
        private System.Windows.Forms.Label label8;
    }
}

