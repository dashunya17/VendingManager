using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingManager.Models
{
    class Vending_machine
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string Model { get; set; }
        public string Type { get; set; }
        public decimal Total_revenue { get; set; }
        public string Serial_number { get; set; }
        public string Inventory_number { get; set; }
        public string Manufacturer { get; set; }
        public DateOnly Manufacture_date { get; set; }
        public DateOnly Commissioning_date { get; set; }
        public DateOnly Last_verification_date { get; set; }
        public int Verification_interval_months { get; set; }
        public int Resource_hours { get; set; }
        public DateOnly Next_service_date { get; set; }
        public int Service_duration_hours { get; set; }
        public string Status { get; set; }
        public string Country_of_origin { get; set; }
        public DateOnly Inventory_date { get; set; }
        public string Verifier_employee { get; set; }
    }
}
