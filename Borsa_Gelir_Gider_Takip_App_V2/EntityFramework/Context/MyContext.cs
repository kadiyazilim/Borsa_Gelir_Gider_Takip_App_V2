using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context
{
    public class MyContext:DbContext
    {
        public DbSet<EtfAdi> EtfAdis { get; set; }
        public DbSet<EtfDetay> EtfDetays { get; set; }
        public DbSet<Temettu> Temettus { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=BorsaTakipDB.db;");
            SQLitePCL.Batteries.Init();
        }
    }
}
