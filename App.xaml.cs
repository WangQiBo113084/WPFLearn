using System.Configuration;
using System.Data;
using System.Windows;

namespace 练习WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static Mutex? _mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "WpfApp_Unique_Name", out bool createdNew);
            if (!createdNew)
            {
                MessageBox.Show("应用程序已经在运行。");
                Current.Shutdown();
                return;
            }
            else
            {
                base.OnStartup(e);

                if (new LoginWindow().ShowDialog() == true)
                {
                    new MainWindow().ShowDialog();
                }

                Current.Shutdown();
               //Environment.Exit(0);
            }
        }
        protected override void OnExit(ExitEventArgs e)
        {
            _mutex?.ReleaseMutex();
            _mutex?.Close();
        }
    }
}
