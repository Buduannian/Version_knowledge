using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace 命令.Commands
{
    public class ActionCommad : ICommand
    {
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
            MessageBox.Show($"执行业务OK,参数：{parameter}");
        }
    }
}
