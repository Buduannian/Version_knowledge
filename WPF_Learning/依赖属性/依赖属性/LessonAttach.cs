using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace 依赖属性
{
    //添加附加属性
    public class LessonAttach
    {


        public static string GetUserPwd(DependencyObject obj)
        {
            return (string)obj.GetValue(UserPwdProperty);
        }

        public static void SetUserPwd(DependencyObject obj, string value)
        {
            obj.SetValue(UserPwdProperty, value);
        }

        // Using a DependencyProperty as the backing store for UserPwd.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UserPwdProperty =
            DependencyProperty.RegisterAttached("UserPwd", typeof(string), typeof(LessonAttach), new PropertyMetadata("", OnUserPwdChange));

        private static void OnUserPwdChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            //附加属性用来改变password
            string newpwd = (string)e.NewValue;
            PasswordBox passwordbox = d as PasswordBox;
            if (passwordbox != null)
            {
                passwordbox.Password = newpwd;
            }
        }





        public static bool GetIsOpen(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsOpenProperty);
        }

        public static void SetIsOpen(DependencyObject obj, bool value)
        {
            obj.SetValue(IsOpenProperty, value);
        }

        // Using a DependencyProperty as the backing store for IsOpen.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.RegisterAttached("IsOpen", typeof(bool), typeof(LessonAttach), new PropertyMetadata(false, OnIsOpenChanged));

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PasswordBox passBos = d as PasswordBox;
            if (passBos != null)
            {
                passBos.PasswordChanged -= OnPasswordChanged;
                passBos.PasswordChanged += OnPasswordChanged;
            }
        }

        private static void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox pd = (PasswordBox)sender;
            SetUserPwd(pd, pd.Password);
        }
    }


}
