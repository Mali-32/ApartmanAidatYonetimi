using System;
using System.ComponentModel.DataAnnotations;

namespace ApartmanAidatYonetimi.Models
{
    public class AidatBorc
    {
        [Key]
        public int Id { get; set; }

        
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public decimal Tutar { get; set; }
        public DateTime Ay { get; set; } 
        public bool OdendiMi { get; set; }

       
        public string KullaniciAciklamasi { get; set; }
        public string OdemeBildirimi { get; set; }
    }
}