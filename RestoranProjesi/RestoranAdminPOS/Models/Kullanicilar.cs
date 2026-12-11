using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace RestoranAdminPOS.Models
{
    public class Kullanicilar
    {
        [Key]
        public int Id { get; set; }
        public string Kadi { get; set; }
        public string Sifre { get; set; }
    }
}