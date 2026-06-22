using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using VendingManager.Models;

namespace VendingManager.Services
{
    public partial class ToastNotification : Window
    {
        private DispatcherTimer _autoCloseTimer;

        public ToastNotification(Notification notif)
        {
            InitializeComponent();

            MessageText.Text = notif.Message;

            switch (notif.Priority)
            {
                case NotificationPriority.Critical:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)); 
                    IconText.Text = "❌";
                    _autoCloseTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
                    break;
                case NotificationPriority.Warning:
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(255, 152, 0));
                    IconText.Text = "⚠️";
                    _autoCloseTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(7) };
                    break;
                default: 
                    MainBorder.Background = new SolidColorBrush(Color.FromRgb(67, 160, 71)); 
                    IconText.Text = "ℹ️";
                    _autoCloseTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
                    break;
            }

            CloseButton.Click += (s, e) => Close();
            _autoCloseTimer.Tick += (s, e) => { _autoCloseTimer.Stop(); Close(); };
            _autoCloseTimer.Start();

     
            Loaded += (s, e) =>
            {
                var desktopWorkingArea = SystemParameters.WorkArea;
                Left = desktopWorkingArea.Right - Width - 15;
                Top = desktopWorkingArea.Bottom - Height - 15;
            };
        }
    }
}