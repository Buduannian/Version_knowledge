using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision
{
    /// <summary>
    /// CSV文件
    /// </summary>
    public class Csv:Fold
    {
        #region Field
        /// <summary>
        /// Log锁
        /// </summary>
        private object LockObjLog = new object();
        #endregion
        public Csv(string program_name):base(program_name) { }
        #region Constructor
        #endregion

        #region Property
        /// <summary>
        /// 保存文件目录路径
        /// </summary>
        private string FilePath { get => storage_Folder[6]; }
        /// <summary>
        /// 文件名
        /// </summary>
        private string FileName { get => DateTime.Now.ToString("yy-MM-dd"); }
        /// <summary>
        /// 文件后缀
        /// </summary>
        private string FileSuffixe { get => ".csv"; }

        /// <summary>
        /// 第一行 标题
        /// </summary>
        private string Title { get; set; } = "设备运行记录";

        /// <summary>
        /// 是否保存
        /// </summary>
        public bool IsSave { get; set; } = true;

        /// <summary>
        /// 保存多少天
        /// </summary>
        public int HowManyDays { get; set; } = 30;
        /// <summary>
        /// 换行回车符
        /// </summary>
        string newLine="\r\n";
        #endregion

        #region Method
        /// <summary>
        ///  保存数据
        /// </summary>
        /// <param name="content">保存内容</param>
        /// <param name="isAsync">是否异步保存</param>
        public void SaveCsv(string content, bool isAsync = true)
        {
            if (IsSave)
            {
                if (isAsync)
                {
                    new Task(() =>
                    {
                       Save(content);
                    }).Start();
                }
                else
                {
                    Save(content);
                }
            }
        }

        /// <summary>
        /// 保存数据到CSV文件
        /// </summary>
        /// <param name="content"></param>
        private void Save(object obj)
        {
            lock (LockObjLog)
            {
                try
                {
                    if (!File.Exists(FilePath + string.Format(@"\{0}{1}", FileName,FileSuffixe)))
                    {
                        File.WriteAllText(FilePath + string.Format(@"\{0}{1}", FileName, FileSuffixe), Title + newLine, Encoding.Default);
                        
                    }
                    else
                    {
                      
                        File.AppendAllText(FilePath + string.Format(@"\{0}{1}", FileName, FileSuffixe), obj.ToString() + " " + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + newLine, Encoding.Default);
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }
        }
        public void SaveCsv(string filename,string context,bool isasync=true)
        {
            if (isasync)
            {
                new Task(() =>
                {
                    Save(filename, context);
                }).Start();
            }
            else
            {
                Save(filename, context);
            }
        }
        private void Save(string filename, string context)
        {
            try
            {
                if (!File.Exists(filename +FileSuffixe))
                {
                    File.WriteAllText(filename + FileSuffixe, context+newLine , Encoding.Default);
                    
                   
                }
                else
                {

                    File.AppendAllText(filename + FileSuffixe,context+newLine, Encoding.Default);
                }
            }
            catch (Exception ex)
            {
                
            }
        }
        public void DeleteData(string filename)
        {
            if (File.Exists(filename + FileSuffixe))
            {
                File.WriteAllText(filename + FileSuffixe, "", Encoding.Default);


            }
        }
        /// <summary>
        /// 将DataTable中数据写入到CSV文件中
        /// </summary>
        /// <param name="dt">提供保存数据的DataTable</param>
        /// <param name="fileName">CSV的文件路径</param>
        public void ConvertDataTableToVSV(DataTable dt, string fullPath)
        {
            FileInfo fi = new FileInfo(fullPath);
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }
            FileStream fs = new FileStream(fullPath, System.IO.FileMode.Create, System.IO.FileAccess.Write);
            //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
            StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8);
            string data = "";
            //写出列名称
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                data += dt.Columns[i].ColumnName.ToString();
                if (i < dt.Columns.Count - 1)
                {
                    data += ",";
                }
            }
            sw.WriteLine(data);
            //写出各行数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                data = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    string str = dt.Rows[i][j].ToString();
                    str = str.Replace("\"", "\"\"");//替换英文冒号 英文冒号需要换成两个冒号
                    if (str.Contains(',') || str.Contains('"')
                        || str.Contains('\r') || str.Contains('\n')) //含逗号 冒号 换行符的需要放到引号中
                    {
                        str = string.Format("\"{0}\"", str);
                    }

                    data += str;
                    if (j < dt.Columns.Count - 1)
                    {
                        data += ",";
                    }
                }
                sw.WriteLine(data);
            }
            sw.Close();
            fs.Close();
        }

        /// <summary>
        /// 读取csv文件
        /// </summary>
        /// <param name="filePath">路径</param>
        /// <param name="strSplit">行分隔符号</param>
        /// <returns>DataTable</returns>
        public DataTable ReadCSV(string filePath, char strSplit)
        {
            DataTable dt = new DataTable();
            try
            {
                FileStream fs = new FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                StreamReader sr = new StreamReader(fs, Encoding.Default);
                string fileContent = sr.ReadToEnd();
                sr.Close();
                fs.Close();
                sr.Dispose();
                fs.Dispose();
                string[] aryLine = fileContent.Replace("\r\n", ";").Split(';');
                string[] tableHead = aryLine[0].Split(strSplit);
                //标示列数
                if (tableHead != null)
                {
                    //创建列
                    for (int i = 0; i < tableHead.Length; i++)
                    {
                        DataColumn dc = new DataColumn(tableHead[i]);
                        dt.Columns.Add(dc);
                    }
                }
                if (aryLine != null)
                {
                    //创建行
                    for (int i = 1; i < aryLine.Length; i++)
                    {
                        DataRow dr = dt.NewRow();
                        if (!string.IsNullOrEmpty(aryLine[i]))
                        {
                            var col = aryLine[i].Split(strSplit);
                            for (int j = 0; j < tableHead.Length; j++)
                            {
                                dr[j] = col[j];
                            }
                        }
                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {
               
            }
            return dt;
        }

        /// <summary>
        /// 读取csv文件
        /// </summary>
        /// <param name="filePath">路径及文件名</param>
        /// <returns>string[]</returns>
        public string[] ReadCSV(string filePath)
        {
            try
            {
                FileStream fs = new FileStream(filePath + FileSuffixe, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                StreamReader sr = new StreamReader(fs, Encoding.Default);
                string fileContent = sr.ReadToEnd();
                sr.Close();
                fs.Close();
                sr.Dispose();
                fs.Dispose();
                return fileContent.Replace("\r\n", ";").Split(new char[] { ';' },StringSplitOptions.RemoveEmptyEntries);

            }
            catch (Exception ex)
            {
           
                return null;
            }
        }
        public string[] ReadCSV(DateTime dt)
        {
            try
            {
                string filePath1 = AppDomain.CurrentDomain.BaseDirectory + @"Error\";
                filePath1 = filePath1 + dt.ToString("yyyy-MM-dd") + FileSuffixe;
                FileStream fs = new FileStream(filePath1, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                StreamReader sr = new StreamReader(fs, Encoding.Default);
                string fileContent = sr.ReadToEnd();
                sr.Close();
                fs.Close();
                sr.Dispose();
                fs.Dispose();
                return fileContent.Replace("\r\n", ";").Split(';');
            }
            catch (Exception ex)
            {
                return new string[] { };
            }
        }

        /// <summary>
        /// 删除多余Log文件：支持文件名为"yyyyMMdd.csv"格式
        /// </summary>
        /// <param name="howManyDays"></param>
        private void DeleteOverFile()
        {
            try
            {
                DirectoryInfo theFolder = new DirectoryInfo(FilePath);
                FileInfo[] fileInfo = theFolder.GetFiles();
                foreach (FileInfo NextFile in fileInfo)
                {
                    if (int.Parse(DateTime.Now.AddDays(-HowManyDays).ToString("yyyyMMdd")) >= int.Parse(NextFile.Name.Substring(0, 8)))
                    {
                        File.Delete(FilePath + string.Format(@"{0}", NextFile));
                    }
                }
            }
            catch (Exception ex)
            {
               
            }
        }

        #endregion


        #region 读写CSV文件
        /// <summary>
        /// 读取CSV文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>数据列表</returns>
        public static List<string[]> ReadCsv(string filePath)
        {
            List<string[]> dataList = new List<string[]>();
            StreamReader reader;
            try
            {
                using (reader = new StreamReader(filePath, System.Text.Encoding.GetEncoding("GB2312")))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        string[] data = line.Split(',');
                        dataList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                foreach (Process process in Process.GetProcesses())
                {
                    if (process.ProcessName.ToUpper().Equals("EXCEL"))
                        process.Kill();
                }
                GC.Collect();
                Thread.Sleep(50);
                Console.WriteLine(ex.StackTrace);
                using (reader = new StreamReader(filePath, System.Text.Encoding.GetEncoding("GB2312")))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        string[] data = line.Split(',');
                        dataList.Add(data);
                    }
                }
            }
            reader.Close();
            return dataList;
        }

        /// <summary>
        /// 写入CSV文件，删去了以前的值
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="dataList">数据列表</param>
        public static void WriteCSV(string filePath, List<string[]> dataList)
        {
            StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.Default);
            foreach (string[] data in dataList)
            {
                writer.WriteLine(string.Join(",", data));
            }
            writer.Close();
        }
        #endregion

        #region CSV导入到DataTable
        public static bool OpenCSVFile(ref DataTable dt)
        {
            string path = GetImportCsvFilePath();
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }
            return OpenCSVFile(ref dt, path);
        }
        /// <summary>
        /// 打开文件对话框
        /// </summary>
        /// <returns></returns>
        private static string GetImportCsvFilePath()
        {
            // Displays an OpenFileDialog and shows the read/only files.

            OpenFileDialog dlgOpenFile = new OpenFileDialog();
            dlgOpenFile.ShowReadOnly = true;
            dlgOpenFile.Filter = "CSV (*.CSV)|*.csv";
            dlgOpenFile.FilterIndex = 1;
            dlgOpenFile.RestoreDirectory = true;
            dlgOpenFile.Title = "Choose csv File";
            if (dlgOpenFile.ShowDialog() == DialogResult.OK)
            {
                //文件路径 和文件名字  
                return dlgOpenFile.FileName;
                // 获取文件名字
                // fileName = Path.GetFileName(filePath);
                // 获取文件后缀  
                //fileExtension = Path.GetExtension(filePath);
            }
            return "";
        }
        /// <summary>
        /// 读取CSV文件到DataTable
        /// </summary>
        /// <param name="mycsvdt"></param>
        /// <param name="filepath"></param>
        /// <returns></returns>
        private static bool OpenCSVFile(ref DataTable mycsvdt, string filepath)
        {
            string strpath = filepath; //csv文件的路径

            try
            {
                int intColCount = 0;
                bool blnFlag = true;

                DataColumn mydc;

                string strline;
                string[] aryline;
                StreamReader mysr = new StreamReader(strpath, System.Text.Encoding.Default);
                mycsvdt = new DataTable();
                while ((strline = mysr.ReadLine()) != null)
                {
                    aryline = strline.Split(new char[] { ',' });
                    //第一行是列的名字，给datatable加上列名,
                    if (blnFlag)
                    {
                        blnFlag = false;
                        intColCount = aryline.Length;

                        #region 序号作为列头
                        //int col = 0;
                        //for (int i = 0; i < intColCount; i++)
                        //{
                        //    col = i + 1;
                        //    mydc = new DataColumn(col.ToString());
                        //    mycsvdt.Columns.Add(mydc);
                        //}
                        #endregion

                        #region 第一行作为列头
                        for (int i = 0; i < intColCount; i++)
                        {
                            mydc = new DataColumn(aryline[i]);
                            mycsvdt.Columns.Add(mydc);
                        }
                        continue;
                        #endregion
                    }
                    //填充数据并加入到datatable中
                    mycsvdt.Rows.Add(aryline);
                }
                mysr.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region datatable中的数据导出到CSV

        /// <summary>
        /// 将datatable中的数据保存到csv中,使用保存对话框
        /// </summary>
        /// <param name="dt">数据来源</param>
        public static void ExportToSvc(DataTable dt, string defaultName = "")
        {
            SaveFileDialog sfd = new SaveFileDialog(); //设置文件类型
            sfd.Filter = "导出数据（*.csv）|*.csv";
            sfd.FileName = defaultName;
            //设置默认文件类型显示顺序
            //sfd.FilterIndex = 1;

            //保存对话框是否记忆上次打开的目录
            sfd.RestoreDirectory = true;

            //点了保存按钮进入
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string localFilePath = sfd.FileName.ToString(); //获得文件路径+文件名
                string fileNameExt = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1); //获取文件名，不带路径
                //获取文件路径，不带文件名
                string FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\"));
                //保存
                ExportToSvc(dt, FilePath, fileNameExt);
                //给文件名前加上时间
                //newFileName = DateTime.Now.ToString("yyyyMMdd") + fileNameExt;
                //在文件名里加字符
                //saveFileDialog1.FileName.Insert(1,"dameng");
                //System.IO.FileStream fs = (System.IO.FileStream)sfd.OpenFile();//输出文件
            }
        }

        /// <summary>
        /// 将datatable中的数据保存到csv中
        /// </summary>
        /// <param name="dt">数据来源</param>
        /// <param name="savaPath">保存的路径</param>
        /// <param name="strName">保存文件的名称</param>
        public static void ExportToSvc(DataTable dt, string savaPath, string strName)
        {
            //string strPath = Path.GetTempPath() + strName + ".csv";//保存到本项目文件夹下

            string strPath = savaPath + "\\" + strName;//保存到指定目录下

            if (File.Exists(strPath))
            {
                File.Delete(strPath);
            }
            //先打印标头
            StringBuilder strColu = new StringBuilder();
            StringBuilder strValue = new StringBuilder();
            int i = 0;
            //StreamWriter sw = new StreamWriter(new FileStream(strPath, FileMode.CreateNew), Encoding.GetEncoding("GB2312"));
            StreamWriter sw = new StreamWriter(new FileStream(strPath, FileMode.CreateNew), Encoding.Default);
            try
            {
                for (i = 0; i <= dt.Columns.Count - 1; i++)
                {
                    strColu.Append(dt.Columns[i].ColumnName);
                    strColu.Append(",");
                }
                strColu.Remove(strColu.Length - 1, 1);//移出掉最后一个,字符
                sw.WriteLine(strColu);
                foreach (DataRow dr in dt.Rows)
                {
                    strValue.Remove(0, strValue.Length);//移出
                    for (i = 0; i <= dt.Columns.Count - 1; i++)
                    {
                        strValue.Append(dr[i].ToString());
                        strValue.Append(",");
                    }
                    strValue.Remove(strValue.Length - 1, 1);//移出掉最后一个,字符
                    sw.WriteLine(strValue);
                }
                sw.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                sw.Close();
            }
            // 完成导出后，打开
            //System.Diagnostics.Process.Start(strPath);
        }
        #endregion
    }
}
