using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models
{
    public class Temettu
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string EtfAdi { get; set; }
        public DateTime Tarih { get; set; } 
        public decimal NetTutar { get; set; }
        public decimal ToplamTutar { get; set; }
       
        public decimal IslemUcreti { get; set; }
        
        public int LotSayisi { get; set; }


    }
}
