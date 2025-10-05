using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Borsa_Gelir_Gider_Takip_App_V2.Migrations
{
    /// <inheritdoc />
    public partial class mig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EtfAdis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sembol = table.Column<string>(type: "TEXT", maxLength: 5, nullable: false),
                    Isim = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    HedefSayi = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtfAdis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EtfDetays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EtfAdi = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    AlisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AdetFiyati = table.Column<decimal>(type: "TEXT", nullable: false),
                    AlinanAdet = table.Column<int>(type: "INTEGER", nullable: false),
                    ToplamFiyat = table.Column<decimal>(type: "TEXT", nullable: false),
                    Komisyon = table.Column<decimal>(type: "TEXT", nullable: false),
                    TemettuileAlınan = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtfDetays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Temettus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EtfAdi = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NetTutar = table.Column<decimal>(type: "TEXT", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "TEXT", nullable: false),
                    IslemUcreti = table.Column<decimal>(type: "TEXT", nullable: false),
                    LotSayisi = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temettus", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EtfAdis");

            migrationBuilder.DropTable(
                name: "EtfDetays");

            migrationBuilder.DropTable(
                name: "Temettus");
        }
    }
}
