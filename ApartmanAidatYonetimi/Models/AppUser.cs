using System.ComponentModel.DataAnnotations;

namespace ApartmanAidatYonetimi.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }
        [Required] public string Ad { get; set; }
        [Required] public string Soyad { get; set; }
        [Required] public string DaireNo { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Sifre { get; set; }
        public string Rol { get; set; } 
        public string Telefon { get; set; }
    }
}