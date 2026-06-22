using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VendingManager.Models;

namespace VendingManager.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private string _authToken;
        private readonly Random _random = new Random();

        public ApiService(string baseUrl = "http://localhost:8086")
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public async Task<bool> CreateMachineAsync(VendingMachine machine)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };
                var json = JsonSerializer.Serialize(machine, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/v1/Vending_machines", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] CreateMachineAsync error: {ex.Message}");
                return false;
            }
        }
    
public void SetAuthToken(string token)
        {
            _authToken = token;
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        public async Task<LoginResponse> LoginAsync(string login, string password)
        {
            try
            {
                var payload = new { Email = login, Password = password };
                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/v1/Login", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[API Login] {response.StatusCode}: {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        ErrorMessage = $"Ошибка {response.StatusCode}: {responseContent}"
                    };
                }

                var result = JsonSerializer.Deserialize<LoginResponse>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (result != null && result.User != null)
                {
                    result.Success = true;
                }
                else
                {
                    return new LoginResponse
                    {
                        Success = false,
                        ErrorMessage = "Не удалось десериализовать ответ сервера"
                    };
                }

                return result;
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    ErrorMessage = $"Ошибка подключения: {ex.Message}"
                };
            }
        }

        public async Task<List<VendingMachine>> GetAllMachinesAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[API] Запрос автоматов...");

                var response = await _httpClient.GetAsync("/api/v1/Vending_machines");
                System.Diagnostics.Debug.WriteLine($"[API] Статус: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[API] Ошибка: {error}");
                    return new List<VendingMachine>();
                }

                var json = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[API] JSON ({json.Length} символов): {json.Substring(0, Math.Min(200, json.Length))}...");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                };

                var machines = JsonSerializer.Deserialize<List<VendingMachine>>(json, options)
                    ?? new List<VendingMachine>();

                System.Diagnostics.Debug.WriteLine($"[API] Десериализовано {machines.Count} автоматов");

                foreach (var m in machines)
                {
                    EmulateDynamicData(m);
                    System.Diagnostics.Debug.WriteLine($"[API] Автомат {m.Id}: {m.Model}, Статус: {m.Status}, Location: {m.Location?.Substring(0, Math.Min(30, m.Location?.Length ?? 0))}...");
                }

                return machines;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] КРИТИЧЕСКАЯ ОШИБКА: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[API] StackTrace: {ex.StackTrace}");
                return new List<VendingMachine>();
            }
        }

        private void EmulateDynamicData(VendingMachine m)
        {
            var connections = new[] { "3G", "WiFi", "Ethernet" };
            m.ConnectionType = connections[_random.Next(connections.Length)];
            m.LoadPercent = _random.Next(20, 100);
            m.MoneyAmount = Math.Round(_random.NextDouble() * 50000, 2);
            m.AdditionalStatus = _random.Next(10) > 7 ? "Требует обслуживания" : "";
            m.Info = $"Инфо-{m.Id}";
            m.Extra = _random.Next(10) > 5 ? "Доп. инфо" : "";
            m.ModemId = _random.Next(1000, 9999);
        }

        public async Task<bool> DeleteMachineAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/v1/Vending_machines/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DetachModemAsync(int id)
        {
            await Task.Delay(100);
            return true;
        }

        public async Task<List<Sale>> GetAllSalesAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[API] Запрос продаж...");
                var response = await _httpClient.GetAsync("/api/v1/Sales");

                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[API] Ошибка продаж: {response.StatusCode}");
                    return new List<Sale>();
                }

                var json = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[API] Продажи JSON ({json.Length} символов)");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString
                };

                var sales = JsonSerializer.Deserialize<List<Sale>>(json, options)
                    ?? new List<Sale>();

                System.Diagnostics.Debug.WriteLine($"[API] Получено {sales.Count} продаж");
                return sales;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] Ошибка продаж: {ex.Message}");
                return new List<Sale>();
            }
        }

        public async Task<List<DailySales>> GetLast10DaysSalesAsync()
        {
            try
            {
                var allSales = await GetAllSalesAsync();

                if (allSales == null || allSales.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("[API] Продаж нет, генерируем тестовые");
                    return GenerateMockDailySales();
                }

                var result = new List<DailySales>();

                for (int i = 9; i >= 0; i--)
                {
                    var date = DateTime.Now.AddDays(-i).Date;
                    var daySales = allSales.Where(s =>
                    {
                        try
                        {
                            var saleDate = DateTime.Parse(s.SaleDatetimeStr);
                            return saleDate.Date == date;
                        }
                        catch
                        {
                            return false;
                        }
                    }).ToList();

                    result.Add(new DailySales
                    {
                        Date = date,
                        TotalAmount = daySales.Sum(s => s.Sale_amount),
                        TotalCount = daySales.Sum(s => s.Quantity)
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] Ошибка статистики: {ex.Message}");
                return GenerateMockDailySales();
            }
        }

        private List<DailySales> GenerateMockDailySales()
        {
            var list = new List<DailySales>();
            var rnd = new Random();

            for (int i = 9; i >= 0; i--)
            {
                list.Add(new DailySales
                {
                    Date = DateTime.Now.AddDays(-i),
                    TotalAmount = rnd.Next(50000, 150000),
                    TotalCount = rnd.Next(100, 300)
                });
            }
            return list;
        }

        public async Task<(int total, int working, int notWorking, int maintenance)> GetNetworkStatsAsync()
        {
            try
            {
                var machines = await GetAllMachinesAsync();
                var stats = (
                    total: machines.Count,
                    working: machines.Count(m => m.StatusEnum == MachineStatus.Working),
                    notWorking: machines.Count(m => m.StatusEnum == MachineStatus.NotWorking),
                    maintenance: machines.Count(m => m.StatusEnum == MachineStatus.Maintenance)
                );

                System.Diagnostics.Debug.WriteLine($"[API] Статистика: Всего={stats.total}, Работает={stats.working}");
                return stats;
            }
            catch
            {
                return (0, 0, 0, 0);
            }
        }

        public async Task<double> GetEfficiencyPercentAsync()
        {
            var stats = await GetNetworkStatsAsync();
            if (stats.total == 0) return 0;
            return Math.Round((double)stats.working / stats.total * 100, 1);
        }

        public Task<List<NewsItem>> GetNewsAsync()
        {
            var news = new List<NewsItem>
            {
                new NewsItem { Id = 1, Title = "Новое обновление системы", Content = "Выпущено обновление v2.0", Date = DateTime.Now.AddDays(-2) },
                new NewsItem { Id = 2, Title = "Добавлено 5 новых автоматов", Content = "Расширение сети", Date = DateTime.Now.AddDays(-5) },
                new NewsItem { Id = 3, Title = "ТО завершено", Content = "Все автоматы прошли плановое ТО", Date = DateTime.Now.AddDays(-9) }
            };
            return Task.FromResult(news);
        }
    }

    public class LoginResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        [JsonPropertyName("user")]
        public User User { get; set; }
        [JsonPropertyName("token")]
        public string Token { get; set; }
        [JsonPropertyName("error")]
        public string ErrorMessage { get; set; }
    }

    public class DailySales
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalCount { get; set; }
    }

}