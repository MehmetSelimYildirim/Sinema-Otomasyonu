using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sınema_otomosyonu.Entity
{
public class Seans
    {
        [Key]
        public int SeansID { get; set; }

        public int FilmID { get; set; }

        public int SalonID { get; set; }

        public DateTime SeansTarihi { get; set; }

        public string SeansSaati { get; set; }
    }
}
