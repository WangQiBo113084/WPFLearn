using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 练习WPF
{
    /// <summary>
    /// LoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoginWindow : Window
    {
        // 这里设置你的正确密码（可改成从配置/数据库读取）
       // private const string CorrectPassword = "123456";
       
        public LoginWindow()
        {
            InitializeComponent();
        }
        // 登录按钮点击事件
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string inputPwd = txtPassword.Password.Trim();
            string? correctPwd = ConfigurationManager.AppSettings["LoginPassword"];
            // 验证密码
            if (!string.IsNullOrEmpty(correctPwd)&& inputPwd == correctPwd)
            {
                // 验证通过 → 设置DialogResult为true，关闭登录窗口
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("密码错误，请重新输入！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                // 清空密码框
                txtPassword.Password = string.Empty;
                // 聚焦密码框
                txtPassword.Focus();
            }
        }
    }
}
