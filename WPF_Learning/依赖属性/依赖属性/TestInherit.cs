using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace 依赖属性
{
    public class TestInherit:Control
    {

        //子类依赖属性去继承父类依赖属性
        public string StuName
        {
            get { return (string)GetValue(StuNameProperty); }
            set { SetValue(StuNameProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StuName.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StuNameProperty =
            LessonDp.StuNameProperty.AddOwner(typeof(TestInherit),new FrameworkPropertyMetadata("",FrameworkPropertyMetadataOptions.Inherits));


    }
}
