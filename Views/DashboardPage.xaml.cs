using System.Windows;
using System.Windows.Controls;
using VendingManager.Services;
using VendingManager.ViewModels;

namespace VendingManager.Views
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
            var apiService = ((App)Application.Current).ApiService;
            DataContext = new DashboardViewModel(apiService);
        }
    }
}