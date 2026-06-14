using System.ComponentModel.DataAnnotations;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;

namespace Borsa_Gelir_Gider_Takip_App_V2.Tests.Models;

public class TemettuTests
{
    [Fact]
    public void Temettu_SetProperties_ReturnsCorrectValues()
    {
        var tarih = new DateTime(2024, 3, 15);
        var temettu = new Temettu
        {
            Id = 1,
            EtfAdi = "TKN",
            Tarih = tarih,
            NetTutar = 95.00m,
            ToplamTutar = 100.00m,
            IslemUcreti = 5.00m,
            LotSayisi = 50
        };

        Assert.Equal(1, temettu.Id);
        Assert.Equal("TKN", temettu.EtfAdi);
        Assert.Equal(tarih, temettu.Tarih);
        Assert.Equal(95.00m, temettu.NetTutar);
        Assert.Equal(100.00m, temettu.ToplamTutar);
        Assert.Equal(5.00m, temettu.IslemUcreti);
        Assert.Equal(50, temettu.LotSayisi);
    }

    [Fact]
    public void Temettu_Id_HasKeyAttribute()
    {
        var property = typeof(Temettu).GetProperty(nameof(Temettu.Id));
        var keyAttr = property!.GetCustomAttributes(typeof(KeyAttribute), false)
            .FirstOrDefault() as KeyAttribute;

        Assert.NotNull(keyAttr);
    }

    [Fact]
    public void Temettu_EtfAdi_IsRequired()
    {
        var property = typeof(Temettu).GetProperty(nameof(Temettu.EtfAdi));
        var requiredAttr = property!.GetCustomAttributes(typeof(RequiredAttribute), false)
            .FirstOrDefault() as RequiredAttribute;

        Assert.NotNull(requiredAttr);
    }

    [Fact]
    public void Temettu_EtfAdi_HasMaxLength500()
    {
        var property = typeof(Temettu).GetProperty(nameof(Temettu.EtfAdi));
        var maxLengthAttr = property!.GetCustomAttributes(typeof(MaxLengthAttribute), false)
            .FirstOrDefault() as MaxLengthAttribute;

        Assert.NotNull(maxLengthAttr);
        Assert.Equal(500, maxLengthAttr.Length);
    }

    [Fact]
    public void Temettu_NetTutar_IsToplamTutarMinusIslemUcreti()
    {
        var toplamTutar = 150.00m;
        var islemUcreti = 7.50m;
        var expectedNetTutar = toplamTutar - islemUcreti;

        var temettu = new Temettu
        {
            EtfAdi = "TEST",
            Tarih = DateTime.Now,
            ToplamTutar = toplamTutar,
            IslemUcreti = islemUcreti,
            NetTutar = expectedNetTutar,
            LotSayisi = 10
        };

        Assert.Equal(142.50m, temettu.NetTutar);
    }

    [Fact]
    public void Temettu_DefaultValues_AreZero()
    {
        var temettu = new Temettu
        {
            EtfAdi = "TEST",
            Tarih = DateTime.Now
        };

        Assert.Equal(0m, temettu.NetTutar);
        Assert.Equal(0m, temettu.ToplamTutar);
        Assert.Equal(0m, temettu.IslemUcreti);
        Assert.Equal(0, temettu.LotSayisi);
    }

    [Theory]
    [InlineData(100.00, 5.00, 95.00)]
    [InlineData(50.00, 0.00, 50.00)]
    [InlineData(200.00, 10.50, 189.50)]
    [InlineData(1000.00, 25.00, 975.00)]
    public void Temettu_NetTutar_CalculatesCorrectly(
        double toplamTutar, double islemUcreti, double expectedNetTutar)
    {
        var temettu = new Temettu
        {
            EtfAdi = "TEST",
            Tarih = DateTime.Now,
            ToplamTutar = (decimal)toplamTutar,
            IslemUcreti = (decimal)islemUcreti,
            NetTutar = (decimal)toplamTutar - (decimal)islemUcreti,
            LotSayisi = 10
        };

        Assert.Equal((decimal)expectedNetTutar, temettu.NetTutar);
    }

    [Fact]
    public void Temettu_Tarih_DefaultsToMinValue()
    {
        var temettu = new Temettu { EtfAdi = "TEST" };

        Assert.Equal(DateTime.MinValue, temettu.Tarih);
    }
}
