using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace 练习WPF
{
    public class DataPacket
    {
        public int Id { get; set; }
        public byte[] RawData { get; set; }
        public DateTime Timestamp { get; set; }
    }
    public class devices
    {
        public string Status { get; set; }
        public object Data { get; set; }
        public async Task ReadDataAsync()
        {
            // 模拟异步读取数据
            await Task.Delay(100);
            // 这里可以添加实际的设备通信代码
        }
    }
    public class TaskRunMain
    {
        public Action<string> action;

        // ===================== 核心线程安全组件 =====================
        // 线程安全队列：缓存实时数据（上位机最常用）
        private readonly ConcurrentQueue<double> _dataQueue = new ConcurrentQueue<double>();

        // 取消令牌：安全停止线程（上位机必须处理）
        private CancellationTokenSource _cts;

        // 模拟设备连接状态
        private bool _isConnected = false;

        // ===================== 1. 启动采集（按钮点击事件） =====================
        public void StartTask()
        {
            if (_isConnected)
            {
                MessageBox.Show("已启动采集！");
                return;
            }

            _isConnected = true;
            _cts = new CancellationTokenSource();

            // === 异步启动采集任务（不阻塞 UI）===
            // 任务1：异步采集数据
            StartDataCollectAsync(_cts.Token);
            // 任务2：后台处理数据
            StartDataProcessAsync(_cts.Token);
            // 任务3：异步保存日志
            StartSaveLogAsync(_cts.Token);

        }

        // ===================== 2. 异步采集数据（IO 密集型） =====================
        private void StartDataCollectAsync(CancellationToken token)
        {
            Task.Run(async () =>
             {
                 // 模拟 PLC/串口 实时采集
                 while (!token.IsCancellationRequested)
                 {
                     try
                     {
                         // 模拟异步读取设备数据（真实场景：SerialPort.ReadAsync/Modbus 异步读取）
                         double realData = await ReadDeviceDataAsync();

                         // 入队（线程安全，无需加锁）
                         _dataQueue.Enqueue(realData);
                     }
                     catch (Exception ex)
                     {
                         UpdateUI($"采集异常：{ex.Message}");
                     }
                     await Task.Delay(100, token); // 模拟采集间隔，避免过度占用 CPU
                 }
             }, token);
        }

        // 模拟设备异步读取数据
        private async Task<double> ReadDeviceDataAsync()
        {
            // 真实上位机：这里是串口/PLC/TCP 异步读取
            await Task.Delay(100); // 模拟 100ms 采集一次
            return new Random().Next(0, 1000) / 10.0; // 模拟实时数据
        }

        // ===================== 3. 后台数据处理（CPU 密集型） =====================
        private void StartDataProcessAsync(CancellationToken token)
        {
            Task.Run(async () =>
             {
                 while (!token.IsCancellationRequested)
                 {
                     try
                     {
                         // 从安全队列取数据
                         if (_dataQueue.TryDequeue(out double data))
                         {
                             // 数据解析、校验、计算（后台线程，不卡 UI）
                             double resultData = await AnalyzeData(data);

                             // 安全更新 UI
                             UpdateUI($"实时数据：{resultData:F2}");
                         }
                        
                             // 无数据时释放 CPU
                             await Task.Delay(100);
                         
                     }
                     catch (Exception ex)
                     {
                         UpdateUI($"处理异常：{ex.Message}");
                     }
                 }
             }, token);

        }

        // 数据解析算法（模拟工业数据处理）
        private async Task<double> AnalyzeData(double data)
        {
            // 真实场景：协议解析、滤波、报警判断、工程量转换
            await Task.Delay(5); // 模拟计算耗时
            return data * 1.25;
        }

        // ===================== 4. 异步日志存储 =====================
        private void StartSaveLogAsync(CancellationToken token)
        {
            Task.Run(async () =>
             {
                 while (!token.IsCancellationRequested)
                 {
                     try
                     {
                         // 每隔 1 秒异步写入日志/数据库
                         await Task.Delay(1000, token);
                         await WriteLogAsync("实时数据记录：" + DateTime.Now);
                     }
                     catch { }
                 }
             }, token);
        }

        // 异步写入日志
        private async Task WriteLogAsync(string log)
        {
            // 真实场景：File.WriteAllTextAsync / EF Core 异步保存
            await Task.CompletedTask;
        }

        // ===================== 5. 安全跨线程更新 UI =====================
        private void UpdateUI(string msg)
        {
            //// WPF 必须用 Dispatcher 跨线程更新
            //Dispatcher.Invoke(() =>
            //{
            //  //  txtLog.Text = msg;
            //    // 实时曲线、仪表盘、状态灯都在这里更新
            //});
       
                action?.Invoke( msg );
           
                
        }

        // ===================== 停止采集 =====================
        public void Stop()
        {
            if (!_isConnected) return;

            // 安全取消所有线程
            _cts.Cancel();
            _isConnected = false;
            while (!_dataQueue.IsEmpty) _dataQueue.TryDequeue(out _); // 清空队列   
            UpdateUI("已停止采集");
        }
    }
}


