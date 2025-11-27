using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace Focus_Timer
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private TimeSpan _remainigTime;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            GetTime();
        }

        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += _timer_Tick;
        }
        private void UpdateTime()
        {
            TimeDisplay.Text = $"{_remainigTime.Minutes:D2}:{_remainigTime.Seconds:D2}";
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            if(_remainigTime.TotalSeconds > 0)
            {
                _remainigTime = _remainigTime.Subtract(TimeSpan.FromSeconds(.1));
                UpdateTime();
            }
            else
            {
                _timer.Stop();
                MessageBox.Show("Таймер закончил отсчёт!");
            }

        }

        private void Startbutton_Click(object sender, RoutedEventArgs e)
        {
            GetTime();
            _timer.Start();
        }

        private void Resetbutton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            GetTime();
        }
        private void GetTime()
        {
            if (DurationBox.SelectedItem is ComboBoxItem item)
            {
                string tim = item.Content.ToString();
                if (int.TryParse(tim, out int minutes))
                {
                    _remainigTime = TimeSpan.FromMinutes(minutes);
                    UpdateTime();
                }
            }
        }

        private void DurationBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_timer.IsEnabled)
            {
                GetTime();
            }
        }
    }
}
