using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Borsa_Gelir_Gider_Takip_App_V2.Tests.Helpers;

namespace Borsa_Gelir_Gider_Takip_App_V2.Tests.Context;

public class MyContextTests : IDisposable
{
    private readonly TestDbContext _context;

    public MyContextTests()
    {
        _context = TestDbContextFactory.Create();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region EtfAdi CRUD Tests

    [Fact]
    public void AddEtfAdi_SavesSuccessfully()
    {
        var etf = new EtfAdi { Sembol = "TKN", Isim = "Token ETF", HedefSayi = 100 };

        _context.EtfAdis.Add(etf);
        _context.SaveChanges();

        Assert.Equal(1, _context.EtfAdis.Count());
        Assert.Equal("TKN", _context.EtfAdis.First().Sembol);
    }

    [Fact]
    public void AddMultipleEtfAdi_SavesAll()
    {
        var etfs = new List<EtfAdi>
        {
            new() { Sembol = "AAA", Isim = "ETF A", HedefSayi = 50 },
            new() { Sembol = "BBB", Isim = "ETF B", HedefSayi = 75 },
            new() { Sembol = "CCC", Isim = "ETF C", HedefSayi = 100 }
        };

        _context.EtfAdis.AddRange(etfs);
        _context.SaveChanges();

        Assert.Equal(3, _context.EtfAdis.Count());
    }

    [Fact]
    public void GetEtfAdi_BySymbol_ReturnsCorrect()
    {
        _context.EtfAdis.Add(new EtfAdi { Sembol = "TKN", Isim = "Token", HedefSayi = 50 });
        _context.EtfAdis.Add(new EtfAdi { Sembol = "XYZ", Isim = "XYZ Fund", HedefSayi = 30 });
        _context.SaveChanges();

        var result = _context.EtfAdis.FirstOrDefault(p => p.Sembol == "TKN");

        Assert.NotNull(result);
        Assert.Equal("Token", result.Isim);
        Assert.Equal(50, result.HedefSayi);
    }

    [Fact]
    public void UpdateEtfAdi_ModifiesExistingRecord()
    {
        var etf = new EtfAdi { Sembol = "OLD", Isim = "Old Name", HedefSayi = 10 };
        _context.EtfAdis.Add(etf);
        _context.SaveChanges();

        etf.Isim = "New Name";
        etf.HedefSayi = 200;
        _context.SaveChanges();

        var updated = _context.EtfAdis.First(p => p.Sembol == "OLD");
        Assert.Equal("New Name", updated.Isim);
        Assert.Equal(200, updated.HedefSayi);
    }

    [Fact]
    public void DeleteEtfAdi_RemovesRecord()
    {
        var etf = new EtfAdi { Sembol = "DEL", Isim = "To Delete", HedefSayi = 5 };
        _context.EtfAdis.Add(etf);
        _context.SaveChanges();

        _context.EtfAdis.Remove(etf);
        _context.SaveChanges();

        Assert.Equal(0, _context.EtfAdis.Count());
    }

    [Fact]
    public void GetEtfAdi_OrderBySymbol_ReturnsOrdered()
    {
        _context.EtfAdis.Add(new EtfAdi { Sembol = "ZZZ", Isim = "Last", HedefSayi = 1 });
        _context.EtfAdis.Add(new EtfAdi { Sembol = "AAA", Isim = "First", HedefSayi = 2 });
        _context.EtfAdis.Add(new EtfAdi { Sembol = "MMM", Isim = "Middle", HedefSayi = 3 });
        _context.SaveChanges();

        var ordered = _context.EtfAdis.OrderBy(p => p.Sembol).ToList();

        Assert.Equal("AAA", ordered[0].Sembol);
        Assert.Equal("MMM", ordered[1].Sembol);
        Assert.Equal("ZZZ", ordered[2].Sembol);
    }

    #endregion

    #region EtfDetay CRUD Tests

    [Fact]
    public void AddEtfDetay_SavesSuccessfully()
    {
        var detay = new EtfDetay
        {
            EtfAdi = "TKN",
            AlisTarihi = new DateTime(2024, 1, 15),
            AdetFiyati = 50.00m,
            AlinanAdet = 10,
            ToplamFiyat = 500.00m,
            Komisyon = 5.00m,
            TemettuileAlınan = 0
        };

        _context.EtfDetays.Add(detay);
        _context.SaveChanges();

        Assert.Equal(1, _context.EtfDetays.Count());
    }

    [Fact]
    public void GetEtfDetay_ByEtfAdi_ReturnsFiltered()
    {
        _context.EtfDetays.Add(new EtfDetay
        {
            EtfAdi = "TKN",
            AlisTarihi = DateTime.Now,
            AdetFiyati = 10m,
            AlinanAdet = 5,
            ToplamFiyat = 50m
        });
        _context.EtfDetays.Add(new EtfDetay
        {
            EtfAdi = "XYZ",
            AlisTarihi = DateTime.Now,
            AdetFiyati = 20m,
            AlinanAdet = 3,
            ToplamFiyat = 60m
        });
        _context.EtfDetays.Add(new EtfDetay
        {
            EtfAdi = "TKN",
            AlisTarihi = DateTime.Now,
            AdetFiyati = 15m,
            AlinanAdet = 2,
            ToplamFiyat = 30m
        });
        _context.SaveChanges();

        var tknDetays = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").ToList();

        Assert.Equal(2, tknDetays.Count);
    }

    [Fact]
    public void GetEtfDetay_SumAlinanAdet_CalculatesCorrectly()
    {
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 10, ToplamFiyat = 100m, AdetFiyati = 10m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 5, ToplamFiyat = 50m, AdetFiyati = 10m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 3, ToplamFiyat = 30m, AdetFiyati = 10m });
        _context.SaveChanges();

        var totalLots = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").Sum(x => x.AlinanAdet);

        Assert.Equal(18, totalLots);
    }

    [Fact]
    public void GetEtfDetay_SumToplamFiyat_CalculatesCorrectly()
    {
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 10, ToplamFiyat = 500.00m, AdetFiyati = 50m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 5, ToplamFiyat = 250.00m, AdetFiyati = 50m });
        _context.SaveChanges();

        var totalPaid = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").Sum(x => x.ToplamFiyat);

        Assert.Equal(750.00m, totalPaid);
    }

    [Fact]
    public void GetEtfDetay_OrderByAlisTarihi_ReturnsOrdered()
    {
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = new DateTime(2024, 3, 1), AlinanAdet = 1, ToplamFiyat = 10m, AdetFiyati = 10m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = new DateTime(2024, 1, 1), AlinanAdet = 2, ToplamFiyat = 20m, AdetFiyati = 10m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = new DateTime(2024, 6, 1), AlinanAdet = 3, ToplamFiyat = 30m, AdetFiyati = 10m });
        _context.SaveChanges();

        var ordered = _context.EtfDetays.OrderByDescending(p => p.AlisTarihi).ToList();

        Assert.Equal(new DateTime(2024, 6, 1), ordered[0].AlisTarihi);
        Assert.Equal(new DateTime(2024, 3, 1), ordered[1].AlisTarihi);
        Assert.Equal(new DateTime(2024, 1, 1), ordered[2].AlisTarihi);
    }

    [Fact]
    public void UpdateEtfDetay_ModifiesRecord()
    {
        var detay = new EtfDetay
        {
            EtfAdi = "TKN",
            AlisTarihi = DateTime.Now,
            AdetFiyati = 10m,
            AlinanAdet = 5,
            ToplamFiyat = 50m
        };
        _context.EtfDetays.Add(detay);
        _context.SaveChanges();

        detay.AlinanAdet = 15;
        detay.ToplamFiyat = 150m;
        _context.SaveChanges();

        var updated = _context.EtfDetays.First();
        Assert.Equal(15, updated.AlinanAdet);
        Assert.Equal(150m, updated.ToplamFiyat);
    }

    [Fact]
    public void DeleteEtfDetay_RemovesRecord()
    {
        var detay = new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AlinanAdet = 1, ToplamFiyat = 10m, AdetFiyati = 10m };
        _context.EtfDetays.Add(detay);
        _context.SaveChanges();

        _context.EtfDetays.Remove(detay);
        _context.SaveChanges();

        Assert.Equal(0, _context.EtfDetays.Count());
    }

    #endregion

    #region Temettu CRUD Tests

    [Fact]
    public void AddTemettu_SavesSuccessfully()
    {
        var temettu = new Temettu
        {
            EtfAdi = "TKN",
            Tarih = new DateTime(2024, 6, 1),
            NetTutar = 95.00m,
            ToplamTutar = 100.00m,
            IslemUcreti = 5.00m,
            LotSayisi = 50
        };

        _context.Temettus.Add(temettu);
        _context.SaveChanges();

        Assert.Equal(1, _context.Temettus.Count());
    }

    [Fact]
    public void GetTemettu_ByEtfAdi_ReturnsFiltered()
    {
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 10m, ToplamTutar = 12m, IslemUcreti = 2m, LotSayisi = 5 });
        _context.Temettus.Add(new Temettu { EtfAdi = "XYZ", Tarih = DateTime.Now, NetTutar = 20m, ToplamTutar = 22m, IslemUcreti = 2m, LotSayisi = 10 });
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 15m, ToplamTutar = 17m, IslemUcreti = 2m, LotSayisi = 8 });
        _context.SaveChanges();

        var tknTemettus = _context.Temettus.Where(p => p.EtfAdi == "TKN").ToList();

        Assert.Equal(2, tknTemettus.Count);
    }

    [Fact]
    public void GetTemettu_SumToplamTutar_CalculatesCorrectly()
    {
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 90m, ToplamTutar = 100m, IslemUcreti = 10m, LotSayisi = 10 });
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 45m, ToplamTutar = 50m, IslemUcreti = 5m, LotSayisi = 5 });
        _context.SaveChanges();

        var totalDividend = _context.Temettus.Where(p => p.EtfAdi == "TKN").Sum(x => x.ToplamTutar);

        Assert.Equal(150m, totalDividend);
    }

    [Fact]
    public void GetTemettu_OrderByTarih_ReturnsOrdered()
    {
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = new DateTime(2024, 6, 1), NetTutar = 10m, ToplamTutar = 12m, IslemUcreti = 2m, LotSayisi = 5 });
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = new DateTime(2024, 1, 1), NetTutar = 20m, ToplamTutar = 22m, IslemUcreti = 2m, LotSayisi = 10 });
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = new DateTime(2024, 9, 1), NetTutar = 30m, ToplamTutar = 35m, IslemUcreti = 5m, LotSayisi = 15 });
        _context.SaveChanges();

        var ordered = _context.Temettus.OrderByDescending(p => p.Tarih).ToList();

        Assert.Equal(new DateTime(2024, 9, 1), ordered[0].Tarih);
        Assert.Equal(new DateTime(2024, 6, 1), ordered[1].Tarih);
        Assert.Equal(new DateTime(2024, 1, 1), ordered[2].Tarih);
    }

    [Fact]
    public void UpdateTemettu_ModifiesRecord()
    {
        var temettu = new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 50m, ToplamTutar = 55m, IslemUcreti = 5m, LotSayisi = 10 };
        _context.Temettus.Add(temettu);
        _context.SaveChanges();

        temettu.NetTutar = 90m;
        temettu.ToplamTutar = 100m;
        temettu.IslemUcreti = 10m;
        _context.SaveChanges();

        var updated = _context.Temettus.First();
        Assert.Equal(90m, updated.NetTutar);
        Assert.Equal(100m, updated.ToplamTutar);
        Assert.Equal(10m, updated.IslemUcreti);
    }

    [Fact]
    public void DeleteTemettu_RemovesRecord()
    {
        var temettu = new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 10m, ToplamTutar = 12m, IslemUcreti = 2m, LotSayisi = 5 };
        _context.Temettus.Add(temettu);
        _context.SaveChanges();

        _context.Temettus.Remove(temettu);
        _context.SaveChanges();

        Assert.Equal(0, _context.Temettus.Count());
    }

    #endregion

    #region Cross-Entity Query Tests

    [Fact]
    public void AverageCost_Calculation_ReturnsCorrectValue()
    {
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AdetFiyati = 50m, AlinanAdet = 10, ToplamFiyat = 500m });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AdetFiyati = 60m, AlinanAdet = 10, ToplamFiyat = 600m });
        _context.SaveChanges();

        var totalPaid = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").Sum(x => x.ToplamFiyat);
        var totalLots = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").Sum(x => x.AlinanAdet);
        var averageCost = totalLots > 0 ? totalPaid / totalLots : 0;

        Assert.Equal(55m, averageCost);
    }

    [Fact]
    public void HedefKalan_Calculation_ReturnsCorrectValue()
    {
        _context.EtfAdis.Add(new EtfAdi { Sembol = "TKN", Isim = "Token", HedefSayi = 100 });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AdetFiyati = 10m, AlinanAdet = 30, ToplamFiyat = 300m, TemettuileAlınan = 5 });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AdetFiyati = 10m, AlinanAdet = 20, ToplamFiyat = 200m, TemettuileAlınan = 3 });
        _context.SaveChanges();

        var hedef = _context.EtfAdis.Where(p => p.Sembol == "TKN").Sum(p => p.HedefSayi);
        var detays = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").ToList();
        var totalAlinan = detays.Sum(p => p.AlinanAdet) + detays.Sum(p => p.TemettuileAlınan);
        var kalan = totalAlinan - hedef;

        Assert.Equal(100, hedef);
        Assert.Equal(58, totalAlinan);
        Assert.Equal(-42, kalan);
    }

    [Fact]
    public void HedefKalan_WhenReached_ReturnsZeroOrPositive()
    {
        _context.EtfAdis.Add(new EtfAdi { Sembol = "TKN", Isim = "Token", HedefSayi = 50 });
        _context.EtfDetays.Add(new EtfDetay { EtfAdi = "TKN", AlisTarihi = DateTime.Now, AdetFiyati = 10m, AlinanAdet = 50, ToplamFiyat = 500m, TemettuileAlınan = 10 });
        _context.SaveChanges();

        var hedef = _context.EtfAdis.Where(p => p.Sembol == "TKN").Sum(p => p.HedefSayi);
        var detays = _context.EtfDetays.Where(p => p.EtfAdi == "TKN").ToList();
        var totalAlinan = detays.Sum(p => p.AlinanAdet) + detays.Sum(p => p.TemettuileAlınan);
        var kalan = totalAlinan - hedef;

        Assert.True(kalan >= 0);
        Assert.Equal(10, kalan);
    }

    [Fact]
    public void TotalDividendIncome_PerEtf_CalculatesCorrectly()
    {
        _context.EtfAdis.Add(new EtfAdi { Sembol = "TKN", Isim = "Token", HedefSayi = 100 });
        _context.EtfAdis.Add(new EtfAdi { Sembol = "XYZ", Isim = "XYZ Fund", HedefSayi = 50 });

        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 80m, ToplamTutar = 100m, IslemUcreti = 20m, LotSayisi = 10 });
        _context.Temettus.Add(new Temettu { EtfAdi = "TKN", Tarih = DateTime.Now, NetTutar = 40m, ToplamTutar = 50m, IslemUcreti = 10m, LotSayisi = 5 });
        _context.Temettus.Add(new Temettu { EtfAdi = "XYZ", Tarih = DateTime.Now, NetTutar = 30m, ToplamTutar = 35m, IslemUcreti = 5m, LotSayisi = 8 });
        _context.SaveChanges();

        var tknDividend = _context.Temettus.Where(p => p.EtfAdi == "TKN").Sum(x => x.ToplamTutar);
        var xyzDividend = _context.Temettus.Where(p => p.EtfAdi == "XYZ").Sum(x => x.ToplamTutar);

        Assert.Equal(150m, tknDividend);
        Assert.Equal(35m, xyzDividend);
    }

    #endregion
}
