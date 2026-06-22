using System.Windows;
using System.Windows.Controls;
using VendingManager.Services;
using VendingManager.ViewModels;

namespace VendingManager.Views
{
    public partial class MachinesMonitorPage : UserControl
    {
        public MachinesMonitorPage()
        {
            InitializeComponent();
            var apiService = ((App)Application.Current).ApiService;
            DataContext = new MachinesMonitorViewModel(apiService);
        }
    }
}