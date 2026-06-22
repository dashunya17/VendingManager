using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VendingManager.Models;
using VendingManager.Services;
using VendingManager.ViewModels;
using VendingManager.Views;

namespace VendingManager
{
    public partial class MainWindow : Window
    {
        private MainViewModel ViewModel => DataContext as MainViewModel;

 
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPage("Dashboard");
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string pageName)
            {
                LoadPage(pageName);
            }
        }

        private void LoadPage(string pageName)
        {
            UserControl page = pageName switch
            {
                "Dashboard" => new DashboardPage(),
                "Monitor" => new MachinesMonitorPage(),
                "Admin" => new MachinesAdminPage(),
                _ => new DashboardPage()
            };

            if (ViewModel != null)
            {
                ViewModel.CurrentPage = page;
            }
        }

        private void UserButton_Click(object sender, RoutedEventArgs e)
        {
            UserPopup.IsOpen = !UserPopup.IsOpen;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string action)
            {
                UserPopup.IsOpen = false;

                switch (action)
                {
                    case "Profile":
                        MessageBox.Show($"Профиль:\n{ViewModel?.UserFullName}\nРоль: {ViewModel?.UserRole}");
                        break;
                    case "Logout":
                        var result = MessageBox.Show("Выйти из системы?",
                            "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (result == MessageBoxResult.Yes)
                        {
                            var app = (App)Application.Current;
                            app.NotificationService?.Stop();

                            var loginWindow = new LoginWindow();
                            var loginVM = new LoginViewModel(app.ApiService);
                            loginWindow.DataContext = loginVM;
                            loginWindow.Show();
                            Close();
                        }
                        break;
                }
            }
        }
    }
}