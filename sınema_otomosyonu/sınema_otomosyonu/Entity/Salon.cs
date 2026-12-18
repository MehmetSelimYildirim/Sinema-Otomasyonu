using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sınema_otomosyonu.Entity
{
    public class Salon
    {
        
        public int SalonId { get; set; }
        public string SalonAdi { get; set; }
        public int KoltukSayisi { get; set; }
    }
}
