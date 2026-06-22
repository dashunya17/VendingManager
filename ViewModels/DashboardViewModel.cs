using System;
using System.Collections.ObjectModel;
using System.Windows;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;
using VendingManager.Models;
using VendingManager.Services;

namespace VendingManager.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly ApiService _api;

        public DashboardViewModel(ApiService api)
        {
            _api = api;

            EfficiencySeries = new SeriesCollection();
            NetworkStatusSeries = new SeriesCollection();
            SalesSeries = new SeriesCollection();
            DatesLabels = new ObservableCollection<string>();
            NewsItems = new ObservableCollection<NewsItem>();

            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var stats = await _api.GetNetworkStatsAsync();
                var sales = await _api.GetLast10DaysSalesAsync();
                var news = await _api.GetNewsAsync();

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    double efficiency = stats.total > 0 ? Math.Round((double)stats.working / stats.total * 100, 1) : 0;

                    EfficiencySeries = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Работает",
                    Values = new ChartValues<double> { efficiency },
                    Fill = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                new PieSeries
                {
                    Title = "Не работает",
                    Values = new ChartValues<double> { 100 - efficiency },
                    Fill = new SolidColorBrush(Color.FromRgb(224, 224, 224))
                }
            };
                    EfficiencyValue = efficiency;

                    NetworkStatusSeries = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Работает",
                    Values = new ChartValues<int> { stats.working },
                    Fill = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                new PieSeries
                {
                    Title = "Не работает",
                    Values = new ChartValues<int> { stats.notWorking },
                    Fill = new SolidColorBrush(Color.FromRgb(244, 67, 54))
                },
                new PieSeries
                {
                    Title = "Обслуживание",
                    Values = new ChartValues<int> { stats.maintenance },
                    Fill = new SolidColorBrush(Color.FromRgb(33, 150, 243))
                }
            };
                    SalesSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Продажи",
                    Values = new ChartValues<double>(sales.Select(s => (double)s.TotalAmount)),
                    Fill = new SolidColorBrush(Color.FromRgb(25, 118, 210))
                }
            };

                    TotalMachines = stats.total;
                    WorkingMachines = stats.working;
                    OfflineMachines = stats.notWorking;
                    MaintenanceMachines = stats.maintenance;

                    DatesLabels.Clear();
                    foreach (var s in sales)
                        DatesLabels.Add(s.Date.ToString("dd.MM"));

                    NewsItems.Clear();
                    foreach (var n in news)
                        NewsItems.Add(n);

                    OnPropertyChanged(nameof(EfficiencySeries));
                    OnPropertyChanged(nameof(NetworkStatusSeries));
                    OnPropertyChanged(nameof(SalesSeries));
                });
            }
            catch (Exception ex)
            {
                NotificationHelper.Critical($"Ошибка загрузки дашборда: {ex.Message}");
            }
        }

        private SeriesCollection _efficiencySeries;
        public SeriesCollection EfficiencySeries
        {
            get => _efficiencySeries;
            set { _efficiencySeries = value; OnPropertyChanged(); }
        }

        private double _efficiencyValue;
        public double EfficiencyValue
        {
            get => _efficiencyValue;
            set { _efficiencyValue = value; OnPropertyChanged(); }
        }

        private SeriesCollection _networkStatusSeries;
        public SeriesCollection NetworkStatusSeries
        {
            get => _networkStatusSeries;
            set { _networkStatusSeries = value; OnPropertyChanged(); }
        }

        private SeriesCollection _salesSeries;
        public SeriesCollection SalesSeries
        {
            get => _salesSeries;
            set { _salesSeries = value; OnPropertyChanged(); }
        }

        private ObservableCollection<string> _datesLabels;
        public ObservableCollection<string> DatesLabels
        {
            get => _datesLabels;
            set { _datesLabels = value; OnPropertyChanged(); }
        }

        private ObservableCollection<NewsItem> _newsItems;
        public ObservableCollection<NewsItem> NewsItems
        {
            get => _newsItems;
            set { _newsItems = value; OnPropertyChanged(); }
        }

        private int _totalMachines;
        public int TotalMachines
        {
            get => _totalMachines;
            set { _totalMachines = value; OnPropertyChanged(); }
        }

        private int _workingMachines;
        public int WorkingMachines
        {
            get => _workingMachines;
            set { _workingMachines = value; OnPropertyChanged(); }
        }

        private int _offlineMachines;
        public int OfflineMachines
        {
            get => _offlineMachines;
            set { _offlineMachines = value; OnPropertyChanged(); }
        }

        private int _maintenanceMachines;
        public int MaintenanceMachines
        {
            get => _maintenanceMachines;
            set { _maintenanceMachines = value; OnPropertyChanged(); }
        }
    }
}