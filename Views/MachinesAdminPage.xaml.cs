using System.Windows;
using System.Windows.Controls;
using VendingManager.Models;
using VendingManager.Services;
using VendingManager.ViewModels;

namespace VendingManager.Views
{
    public partial class MachinesAdminPage : UserControl
    {
        private readonly MachinesAdminViewModel _viewModel;

        public MachinesAdminPage()
        {
            InitializeComponent();
            var apiService = ((App)Application.Current).ApiService;
            _viewModel = new MachinesAdminViewModel(apiService);
            DataContext = _viewModel;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is VendingMachine machine)
            {
                MessageBox.Show($"Редактирование ТА: {machine.Name}", "Информация");
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is VendingMachine machine)
            {
                if (MessageBox.Show($"Удалить автомат '{machine.Name}'?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    await _viewModel.DeleteMachineAsync(machine.Id);
                    MessageBox.Show($"Автомат '{machine.Name}' удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private async void DetachModem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is VendingMachine machine)
            {
                if (MessageBox.Show($"Отвязать модем от автомата '{machine.Name}'?\nПосле отвязки поле модема будет равно -1.",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    await _viewModel.DetachModemAsync(machine.Id);
                    MessageBox.Show($"Модем успешно отвязан от '{machine.Name}'", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}