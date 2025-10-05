using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models
{
    public class EtfAdi
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(5)]
        public string Sembol { get; set; }

        [Required]
        [MaxLength(500)]
        public string Isim { get; set; }

        public int HedefSayi { get; set; }

    }
}
