using System;
using System.Text.Json.Serialization;

namespace VendingManager.Models
{
    public class VendingMachine
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonIgnore]
        public string MachineName { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("total_revenue")]
        public string TotalRevenueStr { get; set; }

        [JsonIgnore]
        public double TotalRevenue
        {
            get => double.TryParse(TotalRevenueStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : 0;
            set => TotalRevenueStr = value.ToString("F2");
        }

        [JsonPropertyName("serial_number")]
        public string SerialNumber { get; set; }

        [JsonPropertyName("inventory_number")]
        public string InventoryNumber { get; set; }

        [JsonPropertyName("manufacturer")]
        public string Manufacturer { get; set; }

        [JsonPropertyName("manufacture_date")]
        public string ManufactureDateStr { get; set; }

        [JsonIgnore]
        public DateTime? ManufactureDate
        {
            get => DateTime.TryParse(ManufactureDateStr, out var dt) ? dt : null;
            set => ManufactureDateStr = value?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [JsonPropertyName("commissioning_date")]
        public string CommissioningDateStr { get; set; }

        [JsonIgnore]
        public DateTime? CommissioningDate
        {
            get => DateTime.TryParse(CommissioningDateStr, out var dt) ? dt : null;
            set => ManufactureDateStr = value?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [JsonPropertyName("last_verification_date")]
        public string LastVerificationDateStr { get; set; }

        [JsonIgnore]
        public DateTime? LastVerificationDate
        {
            get => DateTime.TryParse(LastVerificationDateStr, out var dt) ? dt : null;
            set => ManufactureDateStr = value?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [JsonPropertyName("verification_interval_months")]
        public int VerificationIntervalMonths { get; set; }

        [JsonPropertyName("resource_hours")]
        public int ResourceHours { get; set; }

        [JsonPropertyName("next_service_date")]
        public string NextServiceDateStr { get; set; }

        [JsonIgnore]
        public DateTime? NextServiceDate
        {
            get => DateTime.TryParse(NextServiceDateStr, out var dt) ? dt : null;
            set => ManufactureDateStr = value?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [JsonPropertyName("service_duration_hours")]
        public int ServiceDurationHours { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("country_of_origin")]
        public string CountryOfOrigin { get; set; }

        [JsonPropertyName("inventory_date")]
        public string InventoryDateStr { get; set; }

        [JsonIgnore]
        public DateTime? InventoryDate
        {
            get => DateTime.TryParse(InventoryDateStr, out var dt) ? dt : null;
            set => ManufactureDateStr = value?.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [JsonPropertyName("verifier_employee")]
        public string VerifierEmployee { get; set; }
        [JsonIgnore]
        public string ConnectionType { get; set; } = "WiFi";

        [JsonIgnore]
        public int LoadPercent { get; set; } = 50;

        [JsonIgnore]
        public string AdditionalStatus { get; set; } = "";

        [JsonIgnore]
        public string Info { get; set; } = "";

        [JsonIgnore]
        public string Extra { get; set; } = "";

        [JsonIgnore]
        public int ModemId { get; set; } = -1;

        [JsonIgnore]
        public double MoneyAmount { get; set; } = 0;

        [JsonIgnore]
        public string Name => $"ТА-{Id:D3}";

        [JsonIgnore]
        public string FranchiseName => "ООО Торговые Автоматы";

        [JsonIgnore]
        public string Address => Location;

        [JsonIgnore]
        public DateTime WorkStartDate => CommissioningDate ?? DateTime.Now;

        [JsonIgnore]
        public MachineStatus StatusEnum
        {
            get
            {
                if (string.IsNullOrEmpty(Status)) return MachineStatus.Working;

                var statusLower = Status.ToLower();

                if (statusLower.Contains("работает"))
                    return MachineStatus.Working;

                if (statusLower.Contains("вышел из строя") || statusLower.Contains("не работает"))
                    return MachineStatus.NotWorking;

                if (statusLower.Contains("ремонт") || statusLower.Contains("обслужив"))
                    return MachineStatus.Maintenance;

                return MachineStatus.Working;
            }
        }
    }

    public enum MachineStatus
    {
        Working,
        NotWorking,
        Maintenance
    }
}