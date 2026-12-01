using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SQL_Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CheckLogIn();


            Console.ReadKey();
        }
        //检查登录
        static void CheckLogIn()
        {
        home: Console.WriteLine("请输入用户名和密码");
            Console.WriteLine("请输入用户名");
            string username = Console.ReadLine();

            Console.WriteLine("请输入密码");
            string password = Console.ReadLine();

            string checksql = $"select UserName,PassWord,Gender from UserT where UserName='{username}'and PassWord='{password}'";

            DataTable table = SelectData(checksql);
            if (table.Rows.Count != 0)
            {
                Console.WriteLine("登录成功");
                if (table.Rows[0]["Gender"] == DBNull.Value)
                {
                gender_home: Console.WriteLine("请输入您的性别：1男，0女");
                    string gender = Console.ReadLine();
                    if (gender == "1")
                    {
                        //更新性别
                        string updatasql = $"update UserT set  Gender='男' where UserName= '{username}';";
                        int count = EditData(updatasql);
                        if (count != 0)
                        {
                            Console.WriteLine("性别更新成功");
                        }
                    }
                    else if (gender == "0")
                    {
                        //更新性别
                        string updatasql = $"update UserT set  Gender='女' where UserName= '{username}';";
                        int count = EditData(updatasql);
                        if (count != 0)
                        {
                            Console.WriteLine("性别更新成功");
                        }
                    }
                    else
                    {
                        Console.WriteLine("请输入正确的性别");
                        goto gender_home;
                    }
                }

            }
            else
            {
                Console.WriteLine("用户名或密码输入错误");
                goto home;
            }


        }
        static void mian_()
        {
            ////1.连接数据库
            //SqlConnection conn = new SqlConnection();
            ////确定要连接的数据 要操作的数据库文件  采用Windows，还是账号密码的方式
            ////Server=localhost 本机数据库；Database=TestDB 数据库名；Trusted_Connection=true 用Windows身份验证
            //conn.ConnectionString = "Server=localhost;Database=TestDB;Trusted_connection=true;";
            //conn.Open();

            //查询语句
            string selcetsql = "select * from UserT";
            DataTable table = SelectData(selcetsql);

            for (int i = 0; i < table.Rows.Count; i++)
            {
                Console.WriteLine($"{table.Rows[i]["UserName"]}  {table.Rows[i]["PassWord"]}  {table.Rows[i]["NickName"]}");
            }

            //新增插入语句
            string username = "555";
            string password = "222";
            string nickname = "333";
            //组合sql命令
            string insertSQL = $"insert into UserT values ('{username}','{password}','{nickname}');";
            //执行sql语句
            int count = EditData(insertSQL);
            if (count > 0)
            {
                Console.WriteLine($"新增执行成功，受影响的行数是：{count};");
            }
            else
            {
                Console.WriteLine("执行失败");
            }

            //删除语句
            username = "Buduan";

            //组合sql命令
            string deleteSQL = $"delete from UserT where UserName='{username}'";
            //执行sql语句
            count = EditData(deleteSQL);
            if (count > 0)
            {
                Console.WriteLine($"删除执行成功，受影响的行数是：{count};");
            }
            else
            {
                Console.WriteLine("执行失败");
            }
            ////执行sql命令
            //SqlCommand cmd1 = new SqlCommand(insertSQL, conn);
            ////返回影响的行数
            //int count = cmd1.ExecuteNonQuery();

            //2.确定要执行的sql命令
            //SqlCommand cmd = conn.CreateCommand();
            //cmd.Connection = conn;
            //cmd.CommandText = "select * from UserT";

            ////3.打包sql命令
            //SqlDataAdapter adapter = new SqlDataAdapter();
            //adapter.SelectCommand = cmd;

            ////4.填充数据设置（执行查询，结果装进 ds）
            //DataSet ds = new DataSet();
            //adapter.Fill(ds);

            //5.关闭数据库连接
            //conn.Close();
            //Console.WriteLine($"执行新增语句，受影响的行数是：{count}");

            ////6.获取得到的数据（ds.Tables[0] 是查询结果的第一张表）
            //DataTable table = ds.Tables[0];

            ////将数据打印出来
            //for (int i = 0; i < table.Rows.Count; i++)
            //{
            //    //table.Rows[i] 取第 i 行，["列名"] 按列名取该列的值
            //    Console.WriteLine($"{table.Rows[i]["UserName"]}  {table.Rows[i]["PassWord"]}  {table.Rows[i]["NickName"]}");
            //}
        }
        //查询数据
        public static  DataTable SelectData(string sql)
        {
            //1.连接数据库
            SqlConnection conn = new SqlConnection();
            //确定要连接的数据 要操作的数据库文件  采用Windows，还是账号密码的方式
            //Server=localhost 本机数据库；Database=TestDB 数据库名；Trusted_Connection=true 用Windows身份验证
            conn.ConnectionString = "Server=localhost;Database=TestDB;Trusted_connection=true;";
            conn.Open();

            //2.确定要执行的sql命令
            SqlCommand cmd = conn.CreateCommand();
            cmd.Connection = conn;
            cmd.CommandText =sql;

            //3.打包sql命令
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = cmd;

            //4.填充数据设置（执行查询，结果装进 ds）
            DataSet ds = new DataSet();
            adapter.Fill(ds);

            //5.关闭数据库连接
            conn.Close();
         

            //6.获取得到的数据（ds.Tables[0] 是查询结果的第一张表）
            DataTable table = ds.Tables[0];

            return table;
        }
        //编辑数据库
        public static int EditData(string sql)
        {
            //1.连接数据库
            SqlConnection conn = new SqlConnection();
            //确定要连接的数据 要操作的数据库文件  采用Windows，还是账号密码的方式
            //Server=localhost 本机数据库；Database=TestDB 数据库名；Trusted_Connection=true 用Windows身份验证
            conn.ConnectionString = "Server=localhost;Database=TestDB;Trusted_connection=true;";
            conn.Open();

            //执行sql命令
            SqlCommand cmd1 = new SqlCommand(sql, conn);
            //返回影响的行数
            int count = 0;
            try
            {
                 count = cmd1.ExecuteNonQuery();

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }

            return count;

            conn.Close();

        }
    }
}