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
        public DataInfo Device { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Device = new DataInfo
            {
                DeviceName = "设备A",
                RunStatus = "运行中",
                Temperature = "75°C"
            };
            // 绑定上下文
            this.DataContext = Device;
            taskRunMain = new TaskRunMain();
            taskRunMain.action = (msg) =>
            {
                //// 在这里处理来自 TaskRunMain 的消息，例如更新 UI
                //Dispatcher.Invoke(() =>
                //{
                //    tb_state.Text = $"设备状态监控:{msg}";
                //});

                if (msg.Contains("实时数据"))
                {
                    string[] split = msg.Split(["：", ":"], StringSplitOptions.RemoveEmptyEntries);
                    if (split.Length == 2)
                    {
                        Device.RunStatus = "运行中";
                        Device.Temperature = split[1] + "°C";
                    }
                }
                else if (msg.Contains("处理异常"))
                {
                    Device.RunStatus = "处理异常";
                    Device.Temperature = "None°C";
                }
                else if (msg.Contains("已停止采集"))
                {
                    Device.RunStatus = "已停止采集";
                    Device.Temperature = " 000°C";
                }
                else if (msg.Contains("采集异常"))
                {
                    Device.RunStatus = "采集异常";
                    Device.Temperature = " None°C";
                }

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