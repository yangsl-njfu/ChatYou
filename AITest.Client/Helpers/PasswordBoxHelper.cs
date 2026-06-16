using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace AITest.Client.Helpers
{
    public static class PasswordBoxHelper
    {
        //定义附加属性
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.RegisterAttached(
                "Password", //属性名
                typeof(string), //属性类型
                typeof(PasswordBoxHelper), //拥有者类型
                new PropertyMetadata(string.Empty, OnPasswordPropertyChanged)); // 默认值和回调

        //Get方法
        public static string GetPassword(DependencyObject obj)
        {
            return (string)obj.GetValue(PasswordProperty);
        }

        //Set方法
        public static void SetPassword(DependencyObject obj,string value)
        {
            obj.SetValue(PasswordProperty,value);
        }


        private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PasswordBox passwordBox)
            {
                // 先订阅事件（确保只订阅一次）
                passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;
                passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
                
                // 只有值真的变化时才更新，避免光标跳动
                var newValue = e.NewValue?.ToString() ?? string.Empty;
                if (passwordBox.Password != newValue)
                {
                    passwordBox.Password = newValue;
                }
            }
        }

        private static void PasswordBox_PasswordChanged(object sender,RoutedEventArgs e)
        {
            if (sender is PasswordBox PasswordBox)
            {
                //密码变化时,更新附加属性的值
                SetPassword(PasswordBox, PasswordBox.Password);
            }
        }
    }
}
