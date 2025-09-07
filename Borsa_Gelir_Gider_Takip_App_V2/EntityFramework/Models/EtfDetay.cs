using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models
{
    public class EtfDetay
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string EtfAdi { get; set; }
        public DateTime AlisTarihi { get; set; }
        public decimal AdetFiyati { get; set; }
        public int AlinanAdet { get; set; }
        public decimal ToplamFiyat { get; set; }
        public decimal Komisyon { get; set; }
    }
}
