using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingManager.Models
{
    class Maintenance
    {
        public int Id { get; set; }
        public int Vending_machine_id { get; set; }
        public DateOnly Service_date { get; set; }
        public string Work_description { get; set; }
        public string Issues_found { get; set; }
        public string Executor {  get; set; }
    }
}
