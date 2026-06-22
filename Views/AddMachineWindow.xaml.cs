using System.Windows;
using VendingManager.Services;
using VendingManager.ViewModels;

namespace VendingManager.Views
{
    public partial class AddMachineWindow : Window
    {
        public AddMachineWindow(ApiService api)
        {
            InitializeComponent();
            var vm = new AddMachineViewModel(api);
            vm.Close += (saved) =>
            {
                DialogResult = saved;
                Close();
            };
            DataContext = vm;
        }
    }
}