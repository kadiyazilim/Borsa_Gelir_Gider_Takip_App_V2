using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context
{
    public class MyContext:DbContext
    {
        public DbSet<EtfAdi> EtfAdis { get; set; }
        public DbSet<EtfDetay> EtfDetays { get; set; }
        public DbSet<Temettu> Temettus { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["BorsaTakipDB"]?.ConnectionString
                ?? "Data Source=BorsaTakipDB.db;";
            optionsBuilder.UseSqlite(connectionString);
            SQLitePCL.Batteries.Init();
        }
    }
}
