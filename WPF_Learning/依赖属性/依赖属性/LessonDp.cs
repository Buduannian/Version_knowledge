using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace 依赖属性
{
    public class LessonDp:Panel
    {
        //定义，注册，包装
        //ctor快速创建构造函数

        //包装
        public int Age
        {
            get { return (int)GetValue(AgeProperty); }
            set { SetValue(AgeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Age.  This enables animation, styling, binding, etc...
        //定义的同时，包装了 
        public static readonly DependencyProperty AgeProperty =
            DependencyProperty.Register(nameof(Age),//属性
                                        typeof(int), //类型
                                        typeof(LessonDp), //所属
                                        new PropertyMetadata(0, OnAgeChange, OnCoerceBack),//检测值改变委托,强制回调
                                        new ValidateValueCallback(OnValidAge));//验证检测值是非有限
        //验证-》强制-》改变
        private static object OnCoerceBack(DependencyObject d, object baseValue)
        {
             int age = (int)baseValue;
            
            if(age >=200)
            {
                return 200;
            }else
            {
                return age;
            }
        }

        private static bool OnValidAge(object value)
        {
            //int age = (int)value;
            //if(age < 200)
            //{
            //    return true;
            //}
            return true;
        }

        private static void OnAgeChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
         {
            //e.NewValue;//新值
            //e.OldValue;//旧值
        }

        public LessonDp()
        {
            Age = 20;
            Age = 21;
            Age = 201;
        }

        //依赖属性的继承



        //被继承的依赖属性
        public string StuName
        {
            get { return (string)GetValue(StuNameProperty); }
            set { SetValue(StuNameProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StuName.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StuNameProperty =
            DependencyProperty.Register(nameof(StuName), typeof(string), typeof(LessonDp), new FrameworkPropertyMetadata("",FrameworkPropertyMetadataOptions.Inherits));




    }
}
