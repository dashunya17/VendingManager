using System;
using System.IO;
using System.Windows;
using VendingManager.Models;

namespace VendingManager.Services
{
    public static class NotificationHelper
    {
        private static readonly object _lock = new object();

        public static void Show(string message, NotificationPriority priority, string title = "")
        {
            
            Log(message, priority, title);

            Application.Current.Dispatcher.Invoke(() =>
            {
                var toast = new ToastNotification(new Notification(message, priority, title));
                toast.Show();
            });
        }

        public static void Info(string message, string title = "Информация")
            => Show(message, NotificationPriority.Info, title);

        public static void Warning(string message, string title = "Внимание")
            => Show(message, NotificationPriority.Warning, title);

        public static void Critical(string message, string title = "Ошибка")
            => Show(message, NotificationPriority.Critical, title);

        private static void Log(string message, NotificationPriority priority, string title)
        {
            try
            {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notifications.log");
                var logEntry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [{priority}] {title}: {message}\n";
                lock (_lock)
                {
                    File.AppendAllText(logPath, logEntry);
                }
            }
            catch { }
        }
    }
}