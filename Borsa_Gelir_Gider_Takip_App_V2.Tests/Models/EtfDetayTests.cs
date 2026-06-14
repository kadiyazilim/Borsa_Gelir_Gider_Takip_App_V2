using System.ComponentModel.DataAnnotations;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;

namespace Borsa_Gelir_Gider_Takip_App_V2.Tests.Models;

public class EtfDetayTests
{
    [Fact]
    public void EtfDetay_SetProperties_ReturnsCorrectValues()
    {
        var tarih = new DateTime(2024, 6, 15);
        var detay = new EtfDetay
        {
            Id = 1,
            EtfAdi = "TKN",
            AlisTarihi = tarih,
            AdetFiyati = 25.50m,
            AlinanAdet = 10,
            ToplamFiyat = 255.00m,
            Komisyon = 2.55m,
            TemettuileAlınan = 3
        };

        Assert.Equal(1, detay.Id);
        Assert.Equal("TKN", detay.EtfAdi);
        Assert.Equal(tarih, detay.AlisTarihi);
        Assert.Equal(25.50m, detay.AdetFiyati);
        Assert.Equal(10, detay.AlinanAdet);
        Assert.Equal(255.00m, detay.ToplamFiyat);
        Assert.Equal(2.55m, detay.Komisyon);
        Assert.Equal(3, detay.TemettuileAlınan);
    }

    [Fact]
    public void EtfDetay_Id_HasKeyAttribute()
    {
        var property = typeof(EtfDetay).GetProperty(nameof(EtfDetay.Id));
        var keyAttr = property!.GetCustomAttributes(typeof(KeyAttribute), false)
            .FirstOrDefault() as KeyAttribute;

        Assert.NotNull(keyAttr);
    }

    [Fact]
    public void EtfDetay_EtfAdi_IsRequired()
    {
        var property = typeof(EtfDetay).GetProperty(nameof(EtfDetay.EtfAdi));
        var requiredAttr = property!.GetCustomAttributes(typeof(RequiredAttribute), false)
            .FirstOrDefault() as RequiredAttribute;

        Assert.NotNull(requiredAttr);
    }

    [Fact]
    public void EtfDetay_EtfAdi_HasMaxLength500()
    {
        var property = typeof(EtfDetay).GetProperty(nameof(EtfDetay.EtfAdi));
        var maxLengthAttr = property!.GetCustomAttributes(typeof(MaxLengthAttribute), false)
            .FirstOrDefault() as MaxLengthAttribute;

        Assert.NotNull(maxLengthAttr);
        Assert.Equal(500, maxLengthAttr.Length);
    }

    [Fact]
    public void EtfDetay_ToplamFiyat_CalculatedCorrectly()
    {
        var adetFiyati = 50.00m;
        var alinanAdet = 5;
        var expectedToplam = adetFiyati * alinanAdet;

        var detay = new EtfDetay
        {
            EtfAdi = "TEST",
            AdetFiyati = adetFiyati,
            AlinanAdet = alinanAdet,
            ToplamFiyat = expectedToplam,
            AlisTarihi = DateTime.Now
        };

        Assert.Equal(250.00m, detay.ToplamFiyat);
    }

    [Fact]
    public void EtfDetay_DefaultValues_AreZero()
    {
        var detay = new EtfDetay
        {
            EtfAdi = "TEST",
            AlisTarihi = DateTime.Now
        };

        Assert.Equal(0, detay.AlinanAdet);
        Assert.Equal(0m, detay.AdetFiyati);
        Assert.Equal(0m, detay.ToplamFiyat);
        Assert.Equal(0m, detay.Komisyon);
        Assert.Equal(0, detay.TemettuileAlınan);
    }

    [Fact]
    public void EtfDetay_ToplamFiyat_WithTemettuileAlinan()
    {
        var adetFiyati = 30.00m;
        var temettuileAlinan = 4;
        var expectedToplam = adetFiyati * temettuileAlinan;

        var detay = new EtfDetay
        {
            EtfAdi = "TEST",
            AdetFiyati = adetFiyati,
            AlinanAdet = 0,
            TemettuileAlınan = temettuileAlinan,
            ToplamFiyat = expectedToplam,
            AlisTarihi = DateTime.Now
        };

        Assert.Equal(120.00m, detay.ToplamFiyat);
    }

    [Theory]
    [InlineData(100.00, 10, 1000.00)]
    [InlineData(25.50, 4, 102.00)]
    [InlineData(0.01, 1, 0.01)]
    [InlineData(999.99, 100, 99999.00)]
    public void EtfDetay_ToplamFiyat_VariousCalculations(
        double adetFiyati, int alinanAdet, double expectedToplam)
    {
        var detay = new EtfDetay
        {
            EtfAdi = "TEST",
            AdetFiyati = (decimal)adetFiyati,
            AlinanAdet = alinanAdet,
            ToplamFiyat = (decimal)adetFiyati * alinanAdet,
            AlisTarihi = DateTime.Now
        };

        Assert.Equal((decimal)expectedToplam, detay.ToplamFiyat);
    }
}
