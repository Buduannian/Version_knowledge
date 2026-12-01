using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace 命令.Commands
{
    public class CustCmdNotBusin:ICommand
    {
        //将处理业务方法分离出来，将具体的业务方法传递给命令 利用委托将发放传递过来

        //1.没有返回值，没有参数 Action
        //public Action CmdAction {  get; set; }

        //2.没有返回值，但是有参数,利用泛型来实现
        //public Action<string> CmdAction { get; set; }

        //3.有返回值，没参数，用系统委托Func
        public Func<string,int> custFunc {  get; set; }
        //完全自定义的事件
        //实现接口
        //事件的定义
        public event EventHandler? CanExecuteChanged;//命令的状态发生改变的事件

        //能否执行
        public bool CanExecute(object? parameter)
        {
            return true;
        }
        //如何执行
        public void Execute(object? parameter)
        {
            if (custFunc != null)
            {
                custFunc.Invoke(parameter.ToString());
            }
        }
    }
}
