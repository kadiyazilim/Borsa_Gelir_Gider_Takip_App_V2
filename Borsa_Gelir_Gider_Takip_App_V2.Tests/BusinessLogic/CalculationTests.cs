using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Borsa_Gelir_Gider_Takip_App_V2.Tests.Helpers;

namespace Borsa_Gelir_Gider_Takip_App_V2.Tests.BusinessLogic;

/// <summary>
/// Tests for business logic calculations used across the application
/// (average cost, dividend calculations, target tracking, etc.)
/// </summary>
public class CalculationTests : IDisposable
{
    private readonly TestDbContext _context;

    public CalculationTests()
    {
        _context = TestDbContextFactory.Create();
        SeedData();
    }

    private void SeedData()
    {
        _context.EtfAdis.AddRange(
            new EtfAdi { Sembol = "SPY", Isim = "SPDR S&P 500", HedefSayi = 100 },
            new EtfAdi { Sembol = "QQQ", Isim = "Invesco QQQ", HedefSayi = 50 },
            new EtfAdi { Sembol = "VTI", Isim = "Vanguard Total", HedefSayi = 200 }
        );

        _context.EtfDetays.AddRange(
            new EtfDetay { EtfAdi = "SPY", AlisTarihi = new DateTime(2024, 1, 15), AdetFiyati = 450m, AlinanAdet = 20, ToplamFiyat = 9000m, Komisyon = 10m, TemettuileAlınan = 2 },
            new EtfDetay { EtfAdi = "SPY", AlisTarihi = new DateTime(2024, 3, 15), AdetFiyati = 470m, AlinanAdet = 15, ToplamFiyat = 7050m, Komisyon = 8m, TemettuileAlınan = 1 },
            new EtfDetay { EtfAdi = "QQQ", AlisTarihi = new DateTime(2024, 2, 1), AdetFiyati = 380m, AlinanAdet = 30, ToplamFiyat = 11400m, Komisyon = 15m, TemettuileAlınan = 5 },
            new EtfDetay { EtfAdi = "VTI", AlisTarihi = new DateTime(2024, 4, 1), AdetFiyati = 220m, AlinanAdet = 10, ToplamFiyat = 2200m, Komisyon = 5m, TemettuileAlınan = 0 }
        );

        _context.Temettus.AddRange(
            new Temettu { EtfAdi = "SPY", Tarih = new DateTime(2024, 3, 20), NetTutar = 45m, ToplamTutar = 50m, IslemUcreti = 5m, LotSayisi = 20 },
            new Temettu { EtfAdi = "SPY", Tarih = new DateTime(2024, 6, 20), NetTutar = 55m, ToplamTutar = 60m, IslemUcreti = 5m, LotSayisi = 35 },
            new Temettu { EtfAdi = "QQQ", Tarih = new DateTime(2024, 4, 15), NetTutar = 25m, ToplamTutar = 30m, IslemUcreti = 5m, LotSayisi = 30 }
        );

        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region Average Cost (Ortalama Maliyet) Tests

    [Theory]
    [InlineData("SPY", 458.57)] // (9000 + 7050) / (20 + 15) = 16050 / 35 ≈ 458.57
    [InlineData("QQQ", 380.00)] // 11400 / 30 = 380
    [InlineData("VTI", 220.00)] // 2200 / 10 = 220
    public void AverageCost_PerEtf_CalculatesCorrectly(string symbol, double expectedAvg)
    {
        var detays = _context.EtfDetays.Where(p => p.EtfAdi == symbol).ToList();
        var totalPaid = detays.Sum(x => x.ToplamFiyat);
        var totalLots = detays.Sum(x => x.AlinanAdet);

        var averageCost = totalLots > 0 ? totalPaid / totalLots : 0m;

        Assert.Equal((decimal)expectedAvg, Math.Round(averageCost, 2));
    }

    [Fact]
    public void AverageCost_WhenNoLots_ReturnsZero()
    {
        var detays = _context.EtfDetays.Where(p => p.EtfAdi == "NONEXIST").ToList();
        var totalPaid = detays.Sum(x => x.ToplamFiyat);
        var totalLots = detays.Sum(x => x.AlinanAdet);

        var averageCost = totalLots > 0 ? totalPaid / totalLots : 0m;

        Assert.Equal(0m, averageCost);
    }

    #endregion

    #region Total Lots (Lot Adedi) Tests

    [Theory]
    [InlineData("SPY", 35)] // 20 + 15
    [InlineData("QQQ", 30)]
    [InlineData("VTI", 10)]
    public void TotalLots_PerEtf_CalculatesCorrectly(string symbol, int expectedLots)
    {
        var totalLots = _context.EtfDetays
            .Where(p => p.EtfAdi == symbol)
            .Sum(x => x.AlinanAdet);

        Assert.Equal(expectedLots, totalLots);
    }

    #endregion

    #region Total Amount Paid (Toplam Ödenen) Tests

    [Theory]
    [InlineData("SPY", 16050.00)] // 9000 + 7050
    [InlineData("QQQ", 11400.00)]
    [InlineData("VTI", 2200.00)]
    public void TotalAmountPaid_PerEtf_CalculatesCorrectly(string symbol, double expectedTotal)
    {
        var totalPaid = _context.EtfDetays
            .Where(p => p.EtfAdi == symbol)
            .Sum(x => x.ToplamFiyat);

        Assert.Equal((decimal)expectedTotal, totalPaid);
    }

    #endregion

    #region Total Dividend Income (Toplam Temettü Geliri) Tests

    [Theory]
    [InlineData("SPY", 110.00)] // 50 + 60
    [InlineData("QQQ", 30.00)]
    [InlineData("VTI", 0.00)]
    public void TotalDividendIncome_PerEtf_CalculatesCorrectly(string symbol, double expectedDividend)
    {
        var totalDividend = _context.Temettus
            .Where(p => p.EtfAdi == symbol)
            .Sum(x => x.ToplamTutar);

        Assert.Equal((decimal)expectedDividend, totalDividend);
    }

    #endregion

    #region Temettu ile Alınan Tests

    [Theory]
    [InlineData("SPY", 3)] // 2 + 1
    [InlineData("QQQ", 5)]
    [InlineData("VTI", 0)]
    public void TemettuileAlinan_PerEtf_CalculatesCorrectly(string symbol, int expectedCount)
    {
        var temettuileAlinan = _context.EtfDetays
            .Where(p => p.EtfAdi == symbol)
            .Sum(x => x.TemettuileAlınan);

        Assert.Equal(expectedCount, temettuileAlinan);
    }

    #endregion

    #region Target Tracking (Hedef Takibi) Tests

    [Theory]
    [InlineData("SPY", 100, 38, -62)] // (20+15+2+1) - 100 = 38 - 100 = -62
    [InlineData("QQQ", 50, 35, -15)]  // (30+5) - 50 = 35 - 50 = -15
    [InlineData("VTI", 200, 10, -190)] // (10+0) - 200 = 10 - 200 = -190
    public void HedefKalan_PerEtf_CalculatesCorrectly(string symbol, int hedef, int totalOwned, int expectedKalan)
    {
        var etfHedef = _context.EtfAdis.Where(p => p.Sembol == symbol).Sum(p => p.HedefSayi);
        var detays = _context.EtfDetays.Where(p => p.EtfAdi == symbol).ToList();
        var totalAlinan = detays.Sum(p => p.AlinanAdet) + detays.Sum(p => p.TemettuileAlınan);
        var kalan = totalAlinan - etfHedef;

        Assert.Equal(hedef, etfHedef);
        Assert.Equal(totalOwned, totalAlinan);
        Assert.Equal(expectedKalan, kalan);
    }

    [Fact]
    public void HedefKalan_WhenExactlyMet_ReturnsZero()
    {
        using var context = TestDbContextFactory.Create();
        context.EtfAdis.Add(new EtfAdi { Sembol = "EXC", Isim = "Exact", HedefSayi = 50 });
        context.EtfDetays.Add(new EtfDetay { EtfAdi = "EXC", AlisTarihi = DateTime.Now, AdetFiyati = 10m, AlinanAdet = 45, ToplamFiyat = 450m, TemettuileAlınan = 5 });
        context.SaveChanges();

        var hedef = context.EtfAdis.Where(p => p.Sembol == "EXC").Sum(p => p.HedefSayi);
        var detays = context.EtfDetays.Where(p => p.EtfAdi == "EXC").ToList();
        var totalAlinan = detays.Sum(p => p.AlinanAdet) + detays.Sum(p => p.TemettuileAlınan);
        var kalan = totalAlinan - hedef;

        Assert.Equal(0, kalan);
    }

    #endregion

    #region Net Tutar Calculation Tests

    [Theory]
    [InlineData(100.00, 5.00, 95.00)]
    [InlineData(200.00, 0.00, 200.00)]
    [InlineData(50.00, 10.00, 40.00)]
    [InlineData(1000.00, 25.50, 974.50)]
    public void NetTutar_BrutTutarMinusIslemUcreti(double brutTutar, double islemUcreti, double expectedNet)
    {
        var netTutar = (decimal)brutTutar - (decimal)islemUcreti;

        Assert.Equal((decimal)expectedNet, netTutar);
    }

    #endregion

    #region ToplamFiyat Calculation Tests

    [Theory]
    [InlineData(50.00, 10, 0, 500.00)]   // Normal purchase: adetFiyat * alinanAdet
    [InlineData(30.00, 0, 5, 150.00)]    // Dividend purchase: adetFiyat * temettuileAlinan
    [InlineData(100.00, 3, 0, 300.00)]
    public void ToplamFiyat_CalculatesBasedOnQuantity(double adetFiyat, int alinanAdet, int temettuileAlinan, double expectedToplam)
    {
        decimal toplamFiyat = 0;
        var adetFiyatDecimal = (decimal)adetFiyat;

        if (alinanAdet > 0)
        {
            toplamFiyat = adetFiyatDecimal * alinanAdet;
        }
        if (temettuileAlinan > 0)
        {
            toplamFiyat = adetFiyatDecimal * temettuileAlinan;
        }

        Assert.Equal((decimal)expectedToplam, toplamFiyat);
    }

    #endregion

    #region Commission Total Tests

    [Fact]
    public void TotalCommission_PerEtf_CalculatesCorrectly()
    {
        var spyCommission = _context.EtfDetays
            .Where(p => p.EtfAdi == "SPY")
            .Sum(x => x.Komisyon);

        Assert.Equal(18m, spyCommission); // 10 + 8
    }

    [Fact]
    public void TotalIslemUcreti_ForTemettu_CalculatesCorrectly()
    {
        var spyIslemUcreti = _context.Temettus
            .Where(p => p.EtfAdi == "SPY")
            .Sum(x => x.IslemUcreti);

        Assert.Equal(10m, spyIslemUcreti); // 5 + 5
    }

    #endregion
}
