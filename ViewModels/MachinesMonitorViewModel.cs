using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using VendingManager.Models;
using VendingManager.Services;

namespace VendingManager.ViewModels
{
    
    public class MachinesMonitorViewModel : BaseViewModel
    {
        private readonly ApiService _api;
        private System.Collections.Generic.List<VendingMachine> _allMachines;

        public MachinesMonitorViewModel(ApiService api)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            FilteredMachines = new ObservableCollection<VendingMachine>();

            ApplyFiltersCommand = new RelayCommand(ApplyFilters);
            ClearFiltersCommand = new RelayCommand(ClearFilters);

            FilterWorking = true;
            FilterNotWorking = true;
            FilterMaintenance = true;
            Filter3G = true;
            FilterWiFi = true;
            FilterEthernet = true;
            FilterNeedsService = false;
            FilterLowStock = false;

            _ = LoadDataAsync();
        }


        private bool _filterWorking;
        public bool FilterWorking
        {
            get => _filterWorking;
            set { _filterWorking = value; OnPropertyChanged(); }
        }

        private bool _filterNotWorking;
        public bool FilterNotWorking
        {
            get => _filterNotWorking;
            set { _filterNotWorking = value; OnPropertyChanged(); }
        }

        private bool _filterMaintenance;
        public bool FilterMaintenance
        {
            get => _filterMaintenance;
            set { _filterMaintenance = value; OnPropertyChanged(); }
        }

        private bool _filter3G;
        public bool Filter3G
        {
            get => _filter3G;
            set { _filter3G = value; OnPropertyChanged(); }
        }

        private bool _filterWiFi;
        public bool FilterWiFi
        {
            get => _filterWiFi;
            set { _filterWiFi = value; OnPropertyChanged(); }
        }

        private bool _filterEthernet;
        public bool FilterEthernet
        {
            get => _filterEthernet;
            set { _filterEthernet = value; OnPropertyChanged(); }
        }

        private bool _filterNeedsService;
        public bool FilterNeedsService
        {
            get => _filterNeedsService;
            set { _filterNeedsService = value; OnPropertyChanged(); }
        }

        private bool _filterLowStock;
        public bool FilterLowStock
        {
            get => _filterLowStock;
            set { _filterLowStock = value; OnPropertyChanged(); }
        }


        public ObservableCollection<VendingMachine> FilteredMachines { get; }

        private int _totalFilteredCount;
        public int TotalFilteredCount
        {
            get => _totalFilteredCount;
            private set { _totalFilteredCount = value; OnPropertyChanged(); }
        }

        private double _totalMoney;
        public double TotalMoney
        {
            get => _totalMoney;
            private set { _totalMoney = value; OnPropertyChanged(); }
        }

        private Visibility _noResultsVisibility = Visibility.Collapsed;
        public Visibility NoResultsVisibility
        {
            get => _noResultsVisibility;
            private set { _noResultsVisibility = value; OnPropertyChanged(); }
        }


        public ICommand ApplyFiltersCommand { get; }
        public ICommand ClearFiltersCommand { get; }


        private async Task LoadDataAsync()
        {
            try
            {
                var machines = await _api.GetAllMachinesAsync();
                _allMachines = machines.ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }


        private void ApplyFilters()
        {
            if (_allMachines == null) return;

            var query = _allMachines.AsEnumerable();

            var statuses = new System.Collections.Generic.List<MachineStatus>();
            if (FilterWorking) statuses.Add(MachineStatus.Working);
            if (FilterNotWorking) statuses.Add(MachineStatus.NotWorking);
            if (FilterMaintenance) statuses.Add(MachineStatus.Maintenance);

            if (statuses.Any())
                query = query.Where(m => statuses.Contains(m.StatusEnum));
            else
                query = Enumerable.Empty<VendingMachine>(); 


            var connections = new System.Collections.Generic.List<string>();
            if (Filter3G) connections.Add("3G");
            if (FilterWiFi) connections.Add("WiFi");
            if (FilterEthernet) connections.Add("Ethernet");

            if (connections.Any())
                query = query.Where(m => connections.Contains(m.ConnectionType));
            else
                query = Enumerable.Empty<VendingMachine>();

            if (FilterNeedsService)
                query = query.Where(m =>
                    !string.IsNullOrEmpty(m.AdditionalStatus) &&
                    m.AdditionalStatus.Contains("обслуживания", StringComparison.OrdinalIgnoreCase));

            if (FilterLowStock)
                query = query.Where(m => m.LoadPercent < 20);

            var result = query.ToList();

            FilteredMachines.Clear();
            foreach (var m in result)
                FilteredMachines.Add(m);

            TotalFilteredCount = result.Count;
            TotalMoney = result.Sum(m => m.MoneyAmount);
            NoResultsVisibility = result.Any() ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ClearFilters()
        {
            FilterWorking = true;
            FilterNotWorking = true;
            FilterMaintenance = true;
            Filter3G = true;
            FilterWiFi = true;
            FilterEthernet = true;
            FilterNeedsService = false;
            FilterLowStock = false;
            ApplyFilters();
        }
    }
}