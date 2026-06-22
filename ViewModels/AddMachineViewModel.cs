using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;
using VendingManager.Models;
using VendingManager.Services;

namespace VendingManager.ViewModels
{
    public class AddMachineViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;
        private bool _isSaving;

        public AddMachineViewModel(ApiService api)
        {
            _api = api;
            SaveCommand = new RelayCommand(async () => await SaveAsync(), () => !_isSaving && IsValid());
            CancelCommand = new RelayCommand(() => Close?.Invoke(false));
            LoadPriorities();
            LoadModes();
            LoadModemModels();
        }

        private string _machineName;
        public string MachineName 
        {
            get => _machineName;
            set { _machineName = value; OnPropertyChanged(); }
        }

        private string _manufacturer;
        public string Manufacturer
        {
            get => _manufacturer;
            set { _manufacturer = value; OnPropertyChanged(); }
        }

        private string _model;
        public string Model
        {
            get => _model;
            set { _model = value; OnPropertyChanged(); }
        }

    
        private string _selectedMode;
        public string SelectedMode
        {
            get => _selectedMode;
            set { _selectedMode = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Modes { get; } = new ObservableCollection<string>();

        private void LoadModes()
        {
            Modes.Clear();
            Modes.Add("Круглосуточно");
            Modes.Add("По графику");
            Modes.Add("Сезонный");
            SelectedMode = "Круглосуточно";
        }
       
        private string _slaveManufacturer;
        public string SlaveManufacturer
        {
            get => _slaveManufacturer;
            set { _slaveManufacturer = value; OnPropertyChanged(); }
        }

        private string _slaveModel;
        public string SlaveModel
        {
            get => _slaveModel;
            set { _slaveModel = value; OnPropertyChanged(); }
        }

       
        private string _address;
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        private string _place;
        public string Place
        {
            get => _place;
            set { _place = value; OnPropertyChanged(); }
        }

        private string _coordinates;
        public string Coordinates
        {
            get => _coordinates;
            set { _coordinates = value; OnPropertyChanged(); }
        }

        private string _machineNumber;
        public string MachineNumber
        {
            get => _machineNumber;
            set { _machineNumber = value; OnPropertyChanged(); }
        }

        private string _workTime;
        public string WorkTime
        {
            get => _workTime;
            set { _workTime = value; OnPropertyChanged(); }
        }

        private string _rfidService;
        public string RfidService
        {
            get => _rfidService;
            set { _rfidService = value; OnPropertyChanged(); }
        }

        private string _cashRegisterId;
        public string CashRegisterId
        {
            get => _cashRegisterId;
            set { _cashRegisterId = value; OnPropertyChanged(); }
        }

        private string _rfidCollection;
        public string RfidCollection
        {
            get => _rfidCollection;
            set { _rfidCollection = value; OnPropertyChanged(); }
        }

        private string _rfidLoading;
        public string RfidLoading
        {
            get => _rfidLoading;
            set { _rfidLoading = value; OnPropertyChanged(); }
        }

        private string _selectedPriority;
        public string SelectedPriority
        {
            get => _selectedPriority;
            set { _selectedPriority = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Priorities { get; } = new ObservableCollection<string>();

        private void LoadPriorities()
        {
            Priorities.Clear();
            Priorities.Add("Низкий");
            Priorities.Add("Средний");
            Priorities.Add("Высокий");
            SelectedPriority = "Средний";
        }

        private bool _isBillAcceptor;
        public bool IsBillAcceptor
        {
            get => _isBillAcceptor;
            set { _isBillAcceptor = value; OnPropertyChanged(); }
        }

        private bool _isCashless;
        public bool IsCashless
        {
            get => _isCashless;
            set { _isCashless = value; OnPropertyChanged(); }
        }

        private bool _isQr;
        public bool IsQr
        {
            get => _isQr;
            set { _isQr = value; OnPropertyChanged(); }
        }

        private string _modemModel;
        public string ModemModel
        {
            get => _modemModel;
            set { _modemModel = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> ModemModels { get; } = new ObservableCollection<string>();

        private void LoadModemModels()
        {
            ModemModels.Clear();
            ModemModels.Add("Встроенный 4G");
            ModemModels.Add("Внешний 3G");
            ModemModels.Add("WiFi-адаптер");
            ModemModels.Add("Ethernet-модуль");
            ModemModel = "Встроенный 4G";
        }

        private string _notes;
        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool> Close;

        private bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(MachineName) &&
                   !string.IsNullOrWhiteSpace(Manufacturer) &&
                   !string.IsNullOrWhiteSpace(Model) &&
                   !string.IsNullOrWhiteSpace(SelectedMode) &&
                   !string.IsNullOrWhiteSpace(Address) &&
                   !string.IsNullOrWhiteSpace(Place) &&
                   !string.IsNullOrWhiteSpace(MachineNumber) &&
                   !string.IsNullOrWhiteSpace(SelectedPriority) &&
                   (IsBillAcceptor || IsCashless || IsQr);
        }

        private async Task SaveAsync()
        {
            if (_isSaving) return;
            _isSaving = true;
            try
            {
                var machine = new VendingMachine
                {
                    MachineName = MachineName,
                    Manufacturer = Manufacturer,
                    Model = Model,
                    Location = Address,

                    Type = "два вида оплаты",
                    SerialNumber = MachineNumber ?? "N/A",
                    InventoryNumber = MachineNumber ?? "N/A",
                    Status = "Работает",
                    CountryOfOrigin = "Россия",
                    VerifierEmployee = "1",
                    TotalRevenue = 0,
                    VerificationIntervalMonths = 6,
                    ResourceHours = 10,
                    ServiceDurationHours = 1,

                    ManufactureDate = DateTime.Now,
                    CommissioningDate = DateTime.Now,
                    LastVerificationDate = DateTime.Now,
                    NextServiceDate = DateTime.Now.AddMonths(6),
                    InventoryDate = DateTime.Now
                };

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                var json = JsonSerializer.Serialize(machine, options);
                System.Diagnostics.Debug.WriteLine($"[AddMachine] Отправляем JSON: {json}");

                var success = await _api.CreateMachineAsync(machine);
                if (success)
                    Close?.Invoke(true);
                else
                    NotificationHelper.Critical("Не удалось создать автомат", "Ошибка");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AddMachine] Исключение: {ex.Message}\n{ex.StackTrace}");
                NotificationHelper.Critical($"Ошибка: {ex.Message}", "Ошибка");
            }
            finally
            {
                _isSaving = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}