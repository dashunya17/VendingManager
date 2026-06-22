using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using VendingManager.Models;
using VendingManager.Services;
using VendingManager.Views;

namespace VendingManager.ViewModels
{
    public class MachinesAdminViewModel : BaseViewModel
    {
        private readonly ApiService _api;
        private System.Collections.Generic.List<VendingMachine> _allMachines;
        private string _searchText;
        private int _pageSize = 10;
        private int _currentPage = 1;

        public MachinesAdminViewModel(ApiService api)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            CurrentPageItems = new ObservableCollection<VendingMachine>();
            PageSizes = new ObservableCollection<int> { 10, 20, 50 };

            RefreshCommand = new RelayCommand(async () => await RefreshDataAsync());
            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteWithParameter);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteWithParameter);
            DetachModemCommand = new RelayCommand(ExecuteDetachModem, CanExecuteWithParameter);
            PrevCommand = new RelayCommand(ExecutePrev, CanPrev);
            NextCommand = new RelayCommand(ExecuteNext, CanNext);

            _ = LoadDataAsync();
        }

        public ObservableCollection<VendingMachine> CurrentPageItems { get; }
        public ObservableCollection<int> PageSizes { get; }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ApplyFiltersAndPaging();
                }
            }
        }

        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (_pageSize != value)
                {
                    _pageSize = value;
                    OnPropertyChanged();
                    ApplyFiltersAndPaging();
                }
            }
        }

        public int CurrentPage
        {
            get => _currentPage;
            private set
            {
                if (_currentPage != value)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalPages { get; private set; }
        public int TotalCount { get; private set; }
        public int CurrentPageCount => CurrentPageItems.Count;


        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand DetachModemCommand { get; }
        public ICommand PrevCommand { get; }
        public ICommand NextCommand { get; }


        private async Task LoadDataAsync()
        {
            try
            {
                var machines = await _api.GetAllMachinesAsync();
                _allMachines = machines.ToList();
                ApplyFiltersAndPaging();
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        public async Task RefreshDataAsync()
        {
            try
            {
                var machines = await _api.GetAllMachinesAsync();
                _allMachines = machines.ToList();
                ApplyFiltersAndPaging();
                NotificationHelper.Info("Данные обновлены", "Успешно");
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Не удалось обновить данные: {ex.Message}", "Ошибка");
            }
        }

        private void ApplyFiltersAndPaging()
        {
            if (_allMachines == null) return;

            var filtered = _allMachines.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var text = SearchText.Trim();
                filtered = filtered.Where(m =>
                    (m.Name?.Contains(text, StringComparison.OrdinalIgnoreCase) == true) ||
                    (m.Model?.Contains(text, StringComparison.OrdinalIgnoreCase) == true) ||
                    (m.Location?.Contains(text, StringComparison.OrdinalIgnoreCase) == true));
            }

            var list = filtered.ToList();
            TotalCount = list.Count;
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));

            if (CurrentPage > TotalPages) CurrentPage = TotalPages;
            if (CurrentPage < 1) CurrentPage = 1;

            var paged = list.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();

            CurrentPageItems.Clear();
            foreach (var item in paged)
                CurrentPageItems.Add(item);

            OnPropertyChanged(nameof(TotalPages));
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(CurrentPageCount));
            OnPropertyChanged(nameof(CurrentPage));
        }

        private void UpdatePage() => ApplyFiltersAndPaging();


        private void ExecutePrev() => CurrentPage--;
        private bool CanPrev() => CurrentPage > 1;

        private void ExecuteNext() => CurrentPage++;
        private bool CanNext() => CurrentPage < TotalPages;

        public async Task DeleteMachineAsync(int id)
        {
            try
            {
                var success = await _api.DeleteMachineAsync(id);
                if (success)
                {
                    NotificationHelper.Info($"Автомат #{id} удалён", "Успешно");
                    await RefreshDataAsync();
                }
                else
                {
                    NotificationHelper.Critical("Не удалось удалить автомат", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Ошибка при удалении: {ex.Message}", "Ошибка");
            }
        }

        public async Task DetachModemAsync(int id)
        {
            try
            {
                var success = await _api.DetachModemAsync(id);
                if (success)
                {
                    NotificationHelper.Info($"Модем отвязан от автомата #{id}", "Успешно");
                    await RefreshDataAsync();
                }
                else
                {
                    NotificationHelper.Critical("Не удалось отвязать модем", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Ошибка при отвязке: {ex.Message}", "Ошибка");
            }
        }

        private void ExecuteAdd()
        {
            var addWindow = new AddMachineWindow(_api);
            addWindow.Owner = Application.Current.MainWindow;
            if (addWindow.ShowDialog() == true)
            {
                _ = RefreshDataAsync();
            }
        }

        private void ExecuteEdit(object parameter)
        {
            if (parameter is VendingMachine machine)
            {
                MessageBox.Show($"Редактирование автомата #{machine.Id}", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void ExecuteDelete(object parameter)
        {
            if (!(parameter is VendingMachine machine)) return;

            var result = MessageBox.Show($"Удалить автомат \"{machine.Name}\" (ID: {machine.Id})?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
                await DeleteMachineAsync(machine.Id);
        }

        private async void ExecuteDetachModem(object parameter)
        {
            if (!(parameter is VendingMachine machine)) return;

            var result = MessageBox.Show($"Отвязать модем от автомата \"{machine.Name}\" (ID: {machine.Id})?",
                                         "Подтверждение отвязки",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                await DetachModemAsync(machine.Id);
        }

        private bool CanExecuteWithParameter(object parameter) => parameter is VendingMachine;
    }
}