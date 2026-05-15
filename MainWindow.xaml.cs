using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace 练习WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TaskRunMain taskRunMain ;
        public MainWindow()
        {
            InitializeComponent();
            taskRunMain = new TaskRunMain();
            taskRunMain.action = (msg) =>
            {
                // 在这里处理来自 TaskRunMain 的消息，例如更新 UI
                Dispatcher.Invoke(() =>
                {
                    tb_state.Text = $"设备状态监控:{msg}";
                });
            };
        }

        private  void Button_Click(object sender, RoutedEventArgs e)
        {
           taskRunMain.StartTask();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            taskRunMain.Stop();
        }
    
    }
}