using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace 练习WPF
{
    public class DataInfo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string deviceName="";

        private string runStatus="";
        private string temperature="";
        public string DeviceName
        { 
            get => deviceName;
            set
            {
                if (deviceName != value)
                {
                    deviceName = value;
                    OnPropertyChanged();
                }
              
            }
        } 
        public string RunStatus 
        { 
            get => runStatus;
            set
            {
                if (runStatus != value)
                {
                    runStatus = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Temperature
        { 
            get => temperature;
            set
            {
                if (temperature != value)
                {
                    temperature = value;
                    OnPropertyChanged();
                }
            }
        }
        /// <summary>
        /// 触发属性变更通知
        /// </summary>
        /// <param name="propertyName">属性名，不传自动获取</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
