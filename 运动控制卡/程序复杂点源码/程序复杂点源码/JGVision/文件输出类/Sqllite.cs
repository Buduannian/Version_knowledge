using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;
using System.Xml.Linq;
using Sunny.UI.Win32;
using System.Windows.Forms;
using Sunny.UI;

namespace JGVision
{
    /*
     * SQLite中包含5个主要存储类型NULL，INTEGER，REAL，TEXT和BLOB；还有5个主要声明类型：NUMERIC，INTEGER，，REAL，TEXT和BLOB。
     * */
    public enum SqliteStorageType//sqlite支持的存储类型
    {
        NULL,//空值
        INTEGER,//带符号的整数
        REAL,//浮点数 占8个字节
        TEXT,//字符串文本
        BLOB,//二进制对象
        BOOLEAN,//布尔值
        NTEXT,
        VARCHAR,
        CHAR,
        NCHAR,
        NVARCHAR,//带N 可以存储中文 不带N的只能存储英文
        FLOAT,
        DATE,
        DATETIME,
        STRING,
        DOUBLE,
        DECIMAL,
        INT,
        TIME,
        BIGINT,
        NONE,
        NUMERIC,

    }
    public class Sqllite:Fold
    {
        public Sqllite(string program_name) : base(program_name) { }
        static Sqllite sqllite = null;

        /// <summary>
        /// 新建数据库文件
        /// </summary>
        /// <param name="filename">数据库文件路径及名称</param>
        /// <returns>新建成功，返回true，否则返回false</returns>
        public bool CreatNewDbFile(string filename)
        {
            try
            {
                SQLiteConnection.CreateFile( filename);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 判断数据库是否存在
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool DataBaseExist(string filename)
        {
            return File.Exists(storage_Folder[6] + @"\" + filename);
        }
        /// <summary>
        /// 创建表的字段
        /// </summary>
        /// <param name="dbPath">指定数据库文件</param>
        /// <param name="tableName">表名称</param>
        /// <param name="itemName">字段名称</param>
        public void CreatNewTable(string dbPath, string tableName,  params string[] itemName)
        {
            //cmd.CommandText = "CREATE TABLE " + tableName + "(时间 Text,数据 Text, 状态 Text)";
            SQLiteConnection sqliteConn = new SQLiteConnection("data source=" +dbPath);
            if (sqliteConn.State != System.Data.ConnectionState.Open)
            {
                sqliteConn.Open();
                SQLiteCommand cmd = new SQLiteCommand();
                cmd.Connection = sqliteConn;
                string date = string.Empty;
                string comma = ",";
                for (int i = 0; i < itemName.Length; i++)
                {
                    if (i != itemName.Length - 1)
                    {
                        date += itemName[i] + " " + comma;
                    }
                    else
                    {
                        date += itemName[i] + " " ;
                    }
                }
                cmd.CommandText = "CREATE TABLE " + tableName + $"({date})";
            
                cmd.ExecuteNonQuery();//执行SQL语句
            }
            sqliteConn.Close();
            
        }
       /// <summary>
       /// 向指定的表中写入数据
       /// </summary>
       /// <param name="dbPath">数据库路径</param>
       /// <param name="tableName">表名</param>
       /// <param name="keys">字段名</param>
       /// <param name="values">字段值</param>
        public  bool Add(string dbPath, string tableName, string[] keys, List<string[]> values)
        {
            //INSERT INTO TableName(时间,数据,状态) VALUES('时间','数据','状态');
            SQLiteConnection sqliteConn = new SQLiteConnection("data source=" + dbPath);
            sqliteConn.Open();
            string keys_string = "(" + keys[0];
            //string value_string = "('" + values[0]+ "'";
            for (int i = 1; i < keys.Length; i++)
            {
                keys_string += "," + keys[i];
            }
            keys_string += ")";
            int rows=0;
            foreach (string[] value in values)
            {
                string value_string = "('" + value[0] + "'";
                for (int i = 1; i < value.Length; i++)
                {
                    value_string += ",'" + value[i] + "'";
                }
                value_string += ")";
                string sql = string.Format("INSERT INTO " + tableName + " {0} VALUES {1}", keys_string, value_string);
                SQLiteCommand Cmd = new SQLiteCommand(sql, sqliteConn);
                rows = Cmd.ExecuteNonQuery();
            }
            sqliteConn.Close();
            if (rows != 0) return true;
            else return false;
        }
        /// <summary>
        /// 更新数据库 更新一行数据
        /// </summary>
        /// <param name="keys"></param>
        /// <param name="values">新的值</param>
        /// <param name="oldvalues">旧的值</param>
        public  bool Update(string dbPath, string tableName, string[] keys, string[] new_values, string whereid) //修改信息
        {
            //UPDATE TableName SET 时间 = '时间', 数据 = '数据', 状态 = '状态' WHERE 时间 = '时间' AND 数据 = '数据' AND 状态 = '状态';
            //UPDATE TableName SET 字段名1=新值，字段名2=新值2 WHERE id=1
            SQLiteConnection sqliteConn = new SQLiteConnection("data source="+ dbPath);
            sqliteConn.Open();
            string keys_string = keys[0] + "='" + new_values[0] + "'";
            string values_string = string.Empty;
            for (int i = 1; i < new_values.Length; i++)
            {
                keys_string += "," + keys[i] + "='" + new_values[i] + "'";
            }
            string sql = "UPDATE " + tableName + $" SET {keys_string}"+$" WHERE "+$"产品名称='{whereid}'";
            SQLiteCommand Cmd = new SQLiteCommand(sql, sqliteConn);
            int rows = Cmd.ExecuteNonQuery();
        
            sqliteConn.Close();

            if (rows != 0) return true;
            else return false;
        }
        /// <summary>
        /// 查询数据库 查询某一条记录是否存在 存在就只更新 
        /// </summary>
        /// <param name="dbPath"></param>
        /// <param name="tableName"></param>
        /// <param name="queryname"></param>
        /// <returns></returns>
        public bool Query(string dbPath, string tableName, string queryname)
        {
            using (var connection = new SQLiteConnection("data source=" + dbPath))
            {
                connection.Open();
                string sql = "SELECT * FROM " + tableName;
                using (var command = new SQLiteCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // 假设你的表有两列：id 和 name
                            //int id = reader.GetInt32(0);
                            string name = reader.GetString(0);
                            if(queryname.Equals(name))
                            {
                                return true;
                            }
                        }
                    }
                    return false;
                }
            }
        }
        /// <summary>
        /// 读取数据库中指定表的最后一行的数据
        /// </summary>
        /// <param name="dbPath"></param>
        /// <param name="tablename"></param>
        /// <returns></returns>
        public List<string>ReadEndLine(string dbPath,string tablename)
        {
            using (var connection = new SQLiteConnection("data source=" + dbPath))
            {
                connection.Open();
                List<string> list = new List<string>();
                string sql = "SELECT *  FROM "+tablename+" ORDER BY 统计时间 DESC LIMIT 1";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                        list.Add(reader.GetString(1));
                        list.Add(reader.GetString(2));
                        list.Add(reader.GetString(3));
                        list.Add(reader.GetString(4));
                    }
                    
                    
                }
                connection.Close();
                return list;
            }
          
        }
        /// <summary>
        /// 读取数据库中指定表中的某一行数据记录
        /// </summary>
        /// <param name="dbPath"></param>
        /// <param name="tablename"></param>
        /// <param name="readname"></param>
        /// <returns></returns>
        public List<string>ReadLine(string dbPath,string tablename,string readname)
        {
            using (var connection = new SQLiteConnection("data source=" + dbPath))
            {
                connection.Open();
                List<string> lines = new List<string>();
                string sql = "SELECT * FROM " + tablename;
                using (var command = new SQLiteCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // 假设你的表有两列：id 和 name
                            //int id = reader.GetInt32(0);
                            string name = reader.GetString(0);
                            if (readname.Equals(name))
                            {
                               lines.Add(reader.GetString(1));
                               lines.Add(reader.GetString(2));
                               lines.Add(reader.GetString(3));
                               lines.Add(reader.GetString(4));
                               lines.Add(reader.GetString(5));
                               return lines;
                            }
                        }
                    }
                    return null;
                }
            }
        }
        /// <summary>
        /// 替换数据库中的内容 有就替换 没有就插入 此方法有问题 待后面改进
        /// </summary>
        /// <param name="dbPath"></param>
        /// <param name="tableName"></param>
        /// <param name=""></param>
        public void Replace(string dbPath, string tableName, string[] keys, string[] new_values)
        {
            SQLiteConnection sqliteConn = new SQLiteConnection("data source=" + dbPath);
            sqliteConn.Open();
            //string sql = string.Format("REPLACE INTO "+tableName +$"{( string.Join(",",keys))}"+$" VALUES "+$"{ (string.Join(",",new_values))}");

            string sql = string.Format("REPLACE INTO " + tableName + " {0} VALUES {1}",string.Join(",", keys),string.Join(",", new_values));
            SQLiteCommand Cmd = new SQLiteCommand(sql, sqliteConn);
            int rows = Cmd.ExecuteNonQuery();
            sqliteConn.Close();

        }
        /// <summary>
        /// 删除表中所有的数据 
        /// </summary>
        /// <param name="keys"></param>
        /// <param name="values"></param>
        public  bool DeleteAll(string dbPath, string tableName)
        {
            SQLiteConnection sqliteConn = new SQLiteConnection("data source=" + dbPath);
            sqliteConn.Open();
            string sql = string.Format("DELETE FROM " + tableName);
            SQLiteCommand Cmd = new SQLiteCommand(sql, sqliteConn);
            Cmd.Connection = sqliteConn;
            int rows = Cmd.ExecuteNonQuery();
            sqliteConn.Close();
            if (rows != 0) return true;
            else return false;
        }
        /// <summary>
        /// 根据ID号删除表中指定行的数据
        /// </summary>
        /// <param name="dbPath"></param>
        /// <param name="tableName"></param>
        /// <param name="keys"></param>
        /// <param name="values"></param>
        public bool DeleteLine(string dbPath, string tableName, string id_value)
        {
            //DELETE FROM TableName WHERE 时间 = '时间' AND 数据 = '数据' AND 状态 = '状态';
            SQLiteConnection sqliteConn = new SQLiteConnection("data source=" +  dbPath);
            sqliteConn.Open();

            string sql = "DELETE FROM " + tableName + " WHERE " + $"产品名称='{id_value}'";

            SQLiteCommand Cmd = new SQLiteCommand(sql, sqliteConn);
            Cmd.Connection = sqliteConn;
            int rows = Cmd.ExecuteNonQuery();
            sqliteConn.Close();
            if (rows != 0) return true;
            else return false;
        }
        /// <summary>
        /// 读取数据库的内容
        /// </summary>
        public  DataTable[] ReadDateBase(string dataBaseName, string tableName)
        {
            SQLiteConnection sqliteConn = new SQLiteConnection("data source="+ storage_Folder[6] + @"\" + dataBaseName);
            sqliteConn.Open();
            DataSet dataSet1 = new DataSet();
            SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter("SELECT * FROM " + tableName, sqliteConn);//读数据库
            //dataAdapter.FillSchema(dataSet1, SchemaType.Source, tableName);//将数据库表student的架构信息（此时为主键约束）填充到dataSet1的student表中
            dataAdapter.Fill(dataSet1, tableName);//填充DataSet控件
            List<DataTable> list = new List<DataTable>();
            dataSet1.Tables.CopyTo(list.ToArray(),0);//注意，DataSet中的数据表依次为Table, Table1, Table2...
            sqliteConn.Close();
            return list.ToArray();

        }
        public  DataTable Read_DataBase(string dataBase, string tableName)
        {
            try
            {
                SQLiteConnection cnn = new SQLiteConnection();
                cnn.ConnectionString = "Data Source=" + storage_Folder[6] + @"\" + dataBase;
                cnn.Open();
                string sql = "select * from " + tableName; //用SQLite Expert管理器看表或者CMD看
                SQLiteCommand cmd = cnn.CreateCommand();
                cmd.CommandText = sql;
                SQLiteDataReader read = cmd.ExecuteReader();
                StringBuilder sb = new StringBuilder();
                DataTable dt = new DataTable();
                if (read.HasRows)
                {
                    for (int i = 0; i < read.FieldCount; i++)
                    {
                        dt.Columns.Add(read.GetName(i));
                    }
                    dt.Rows.Clear();
                }
                while (read.Read())
                {
                    DataRow row = dt.NewRow();
                    for (int i = 0; i < read.FieldCount; i++)
                    {
                        row[i] = read[i];
                    }
                    dt.Rows.Add(row);
                }
                cnn.Close();
                return dt;
            }
            catch (Exception error)
            { return null; }
        }
        /// <summary>
        /// 从datatable表格里面提取数据
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<string[]>ParseData(DataTable dt)
        {
            List<string[]> list1 = new List<string[]>();
            foreach (DataRow item in dt.Rows)
            {
                string[] ss = new string[dt.Columns.Count];
                int index1 = 0;
                foreach (var item1 in dt.Columns)
                {
                    ss[index1] = item[item1.ToString()].ToString();
                    index1++;
                }
                list1.Add(ss);
            }
            return list1;
        }
    }
}
