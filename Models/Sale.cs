using System;
using System.Text.Json.Serialization;

namespace VendingManager.Models
{
    public class Sale
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("vending_machine_id")]
        public int Vending_machine_id { get; set; }

        [JsonPropertyName("product_id")]
        public int Product_id { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("sale_amount")]
        public string SaleAmountStr { get; set; }

        [JsonIgnore]
        public decimal Sale_amount
        {
            get => decimal.TryParse(SaleAmountStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : 0;
            set => SaleAmountStr = value.ToString("F2");
        }

        [JsonPropertyName("sale_datetime")]
        public string SaleDatetimeStr { get; set; }

        [JsonIgnore]
        public decimal Sale_datetime
        {
            get
            {
                if (DateTime.TryParse(SaleDatetimeStr, out var dt))
                {
                    return new DateTimeOffset(dt).ToUnixTimeSeconds();
                }
                return 0;
            }
            set => SaleDatetimeStr = DateTimeOffset.FromUnixTimeSeconds((long)value).LocalDateTime.ToString("R");
        }

        [JsonPropertyName("payment_method")]
        public string Payment_method { get; set; }
    }
}