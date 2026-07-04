using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyMangementSystem.Models
{
    public static class DataStore
    {
        public static List<Medicine> Medicines = new List<Medicine>();
        public static List<Sale> SalesLog = new List<Sale>();
    }
}
