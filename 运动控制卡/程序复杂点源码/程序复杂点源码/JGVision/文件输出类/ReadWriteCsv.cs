using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision
{
    public class ReadWriteCsv
    {
      /*一、CSV文件
      逗号分隔值（Comma-Separated Values，CSV，有时也称为字符分隔值，因为分隔字符也可以不是逗号），其文件以纯文本形式存储表格数据（数字和文本）。
      纯文本意味着该文件是一个字符序列，不含必须像二进制数字那样被解读的数据。CSV文件由任意数目的记录组成，记录间以某种换行符分隔；每条记录由字段组成
      ，字段间的分隔符是其它字符或字符串，最常见的是逗号或制表符。通常，所有记录都有完全相同的字段序列。通常都是纯文本文件。建议使用WORDPAD或是记事本来开启，
      再则先另存新档后用EXCEL开启，也是方法之一。
      CSV文件格式的通用标准并不存在，但是在RFC 4180中有基础性的描述。使用的字符编码同样没有被指定，但是bitASCII是最基本的通用编码。

     * 二、使用规则
     1、开头是不留空，以行为单位。
     2、可含或不含列名，含列名则居文件第一行。
     3、一行数据不跨行，无空行。
     4、以半角逗号（即，）作分隔符，列为空也要表达其存在。
     5、列内容如存在半角引号（即"），替换成半角双引号（“”）转义，即用半角引号（即""）将该字段值包含起来。
     6、文件读写时引号，逗号操作规则互逆。
     7、内码格式不限，可为 ASCII、Unicode 或者其他。
     8、不支持数字
     9、不支持特殊字符
    */
        #region 读写CSV文件
        /// <summary>
        /// 读取CSV文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>数据列表</returns>
        public static List<string[]> ReadCSV(string filePath)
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
        /// 按照指定的列号读取CSV文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>数据列表</returns>
        public static List<string[]> ReadCSV(string filePath,int xcolnum,int zcolnum)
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
                        if (Regex.Match(line, @"[\u4e00-\u9fa5]").Success == true) continue;
                        string[]  data = line.Split(',');
                        string []data1 =new  string[]{ data[xcolnum],data[zcolnum]};
                        dataList.Add(data1);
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
                        if (Regex.Match(line, @"[\u4e00-\u9fa5]").Success == true) continue;

                        string[] data = line.Split(',');
                        string[] data1 = new string[] { data[xcolnum], data[zcolnum] };
                        dataList.Add(data1);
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
                ExportToSvc(dt, FilePath, fileNameExt,false);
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
        public static void ExportToSvc(DataTable dt, string savaPath, string strName,bool isopen)
        {
            string strPath=string.Empty;
            if (savaPath.EndsWith(@"\"))
                strPath = savaPath + strName;
            else
            strPath = savaPath + "\\" + strName;//保存到指定目录下

            try
            {
                if (File.Exists(strPath))
                {
                  
                    File.Delete(strPath);
                }
            }
            catch (IOException)
            {
                MessageBox.Show( "请先关闭之前打开的excel文件，否则无法重新写入excel文件", "提示");
                return;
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
            if(isopen)
           // System.Diagnostics.Process.Start(strPath);
            sw.Close();
        }
        #endregion

    }
}
