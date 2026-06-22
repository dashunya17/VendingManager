using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using VendingManager.Models;

namespace VendingManager.Services
{
    public enum NotifyType { Critical, Warning, Info }

    public class NotificationService
    {
        private readonly ApiService _apiService;
        private readonly Queue<(NotifyType Type, string Title, string Message)> _queue = new();
        private bool _isShowing;
        private DispatcherTimer _checkTimer;

        public NotificationService(ApiService apiService)
        {
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
        }

    
        public void Start()
        {
            _checkTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _checkTimer.Tick += (s, e) => CheckMachineStatus();
            _checkTimer.Start();

           
            Show(NotifyType.Info, "Система", "Служба уведомлений запущена");
        }

        public void Stop()
        {
            _checkTimer?.Stop();
        }


        private void CheckMachineStatus()
        {
            var random = new Random();
            var rand = random.Next(100);

            string[] products = { "Чипсы", "Шоколад", "Газировка", "Сок", "Вода", "Орешки", "Батончик", "Печенье", "Кофе", "Чай" };

            if (rand < 10)
            {
                Show(NotifyType.Critical, "Критическая ошибка", "Нет сдачи. Используйте точную сумму.");
            }
            else if (rand < 30)
            {
                string product = products[random.Next(products.Length)];
                int remaining = random.Next(1, 5);
                Show(NotifyType.Warning, "Внимание", $"Заканчивается товар '{product}' (осталось {remaining} шт.)");
            }
            else if (rand < 50)
            {
               
                Show(NotifyType.Info, "Успешно", $"Товар выдан. Спасибо за покупку!");
            }
        }

        public void Show(NotifyType type, string title, string message)
        {
            
            Log(type, title, message);

            
            try
            {
               
            }
            catch { }

           
            if (type == NotifyType.Critical)
            {
                var temp = new Queue<(NotifyType, string, string)>();
                temp.Enqueue((type, title, message));
                foreach (var q in _queue) temp.Enqueue(q);
                _queue.Clear();
                foreach (var q in temp) _queue.Enqueue(q);
            }
            else
            {
                _queue.Enqueue((type, title, message));
            }

            if (!_isShowing) ProcessQueue();
        }

     
        public void Info(string message, string title = "Информация")
            => Show(NotifyType.Info, title, message);

        public void Warning(string message, string title = "Внимание")
            => Show(NotifyType.Warning, title, message);

        public void Critical(string message, string title = "Критическая ошибка")
            => Show(NotifyType.Critical, title, message);

        private async void ProcessQueue()
        {
            _isShowing = true;
            while (_queue.Count > 0)
            {
                var item = _queue.Dequeue();
                await ShowToast(item.Type, item.Title, item.Message);
            }
            _isShowing = false;
        }

        private Task ShowToast(NotifyType type, string title, string msg)
        {
            var tcs = new TaskCompletionSource<bool>();

            Application.Current.Dispatcher.Invoke(() =>
            {
                
                 var notification = new Notification(
                     $"{title}: {msg}",
                       type switch
                         {
                             NotifyType.Critical => NotificationPriority.Critical,
                             NotifyType.Warning => NotificationPriority.Warning,
                             _ => NotificationPriority.Info
                       },
                         title
                    );

                var toast = new ToastNotification(notification);
                toast.Show();

      
                int duration = type switch
                {
                    NotifyType.Critical => 10000,
                    NotifyType.Warning => 7000,
                    _ => 5000
                };

                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(duration) };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    toast.Close();
                    tcs.SetResult(true);
                };
                timer.Start();
            });

            return tcs.Task;
        }

        private void Log(NotifyType type, string title, string message)
        {
            try
            {
                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notifications.log");
                var entry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [{type}] {title}: {message}\n";
                File.AppendAllText(logPath, entry);
            }
            catch { }
        }
    }
}