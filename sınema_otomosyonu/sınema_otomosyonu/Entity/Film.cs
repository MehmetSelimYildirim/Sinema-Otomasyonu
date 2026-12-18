using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace sınema_otomosyonu.Entity
{
    [Table("Films")]
    public class Film
    {

        [Key] 
        public int FilmID { get; set; }
            public string FilmAdi { get; set; }
            public string FilmTur { get; set; }
            public string Yonetmen { get; set; }
            public int SureDakika { get; set; }
           
        
    }
}
