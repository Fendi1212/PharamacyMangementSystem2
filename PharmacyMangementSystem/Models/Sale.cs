using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PharmacyMangementSystem.Models;
using System.Linq;


namespace PharmacyMangementSystem.Models
{
    public class Sale
    {
        public string MedicineID { get; set; }
        public string MedicineName { get; set; }
        public int QuantitySold { get; set; }
        public double TotalPrice { get; set; }
        public DateTime DateSold { get; set; }
    }
}
