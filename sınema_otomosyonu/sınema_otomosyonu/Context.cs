using sınema_otomosyonu.Entity;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace sınema_otomosyonu
{
    public class Context : DbContext
    {
       
        public Context()
            : base("name=Context")
        {
        }

        public DbSet<SinemaModulleri> sinema  { get; set; }


        
        public DbSet<Film> filmsinema { get; set; }
        public DbSet<Salon> salonsinema { get; set; }
        public DbSet<Seans> seanssinema { get; set; }
    }

  
}