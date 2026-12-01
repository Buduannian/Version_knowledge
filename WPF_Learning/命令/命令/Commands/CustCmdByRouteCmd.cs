using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace 命令.Commands
{
    public class CustCmdByRouteCmd
    {
        //定义命令和方法
        private static RoutedCommand query;
        //利用构造初始化
        static CustCmdByRouteCmd()
        {
            query = new RoutedCommand("Query",typeof(RoutedCommand));
        }

        //定义一个只读的命令
        public static RoutedCommand Query { get { return query; } }
    }
}
