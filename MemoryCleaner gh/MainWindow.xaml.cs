using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using Microsoft.VisualBasic.Devices;
using System.Runtime.InteropServices;

namespace MemoryCleaner_gh
{
    public partial class MainWindow : Window
    {
        [DllImport("psapi.dll")]
        public static extern int EmptyWorkingSet(IntPtr hwProc);

        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private readonly ComputerInfo _computerInfo = new ComputerInfo();

        public MainWindow()
        {
            InitializeComponent();

            _timer.Interval = TimeSpan.FromSeconds(1); 
            _timer.Tick += Timer_Tick;
            _timer.Start();

            UpdateMemoryInfo();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateMemoryInfo();
        }

        public void UpdateMemoryInfo()
        {
            ulong totalMemory = _computerInfo.TotalPhysicalMemory;
            ulong busyMemory = totalMemory - _computerInfo.AvailablePhysicalMemory;

            double totalGB = totalMemory / (1024.0 * 1024 * 1024);
            double busyGB = busyMemory / (1024.0 * 1024 * 1024);

            TotalMemoryText.Text = $"{totalGB:F2} GB";
            BusyMemoryText.Text = $"{busyGB:F2} GB";

            double memoryUsagePercent = (busyMemory / (double)totalMemory) * 100;
            MemoryProgressBar.Value = memoryUsagePercent;
        }

        private void CleanerButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (Process process in Process.GetProcesses())
                {
                    try
                    {
                        if (process != null && process.Handle != IntPtr.Zero)
                        {
                            EmptyWorkingSet(process.Handle);
                        }
                    }
                    catch {  }
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                UpdateMemoryInfo();
                MessageBox.Show("Оперативная память успешно очищена!", "Очистка памяти",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка очистки памяти: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}