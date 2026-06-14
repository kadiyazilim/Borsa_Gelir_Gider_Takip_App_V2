using System.ComponentModel.DataAnnotations;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;

namespace Borsa_Gelir_Gider_Takip_App_V2.Tests.Models;

public class EtfAdiTests
{
    [Fact]
    public void EtfAdi_SetProperties_ReturnsCorrectValues()
    {
        var etf = new EtfAdi
        {
            Id = 1,
            Sembol = "TKN",
            Isim = "Test ETF Adı",
            HedefSayi = 100
        };

        Assert.Equal(1, etf.Id);
        Assert.Equal("TKN", etf.Sembol);
        Assert.Equal("Test ETF Adı", etf.Isim);
        Assert.Equal(100, etf.HedefSayi);
    }

    [Fact]
    public void EtfAdi_HedefSayi_DefaultsToZero()
    {
        var etf = new EtfAdi
        {
            Sembol = "ABC",
            Isim = "Test"
        };

        Assert.Equal(0, etf.HedefSayi);
    }

    [Fact]
    public void EtfAdi_Sembol_HasMaxLength5()
    {
        var property = typeof(EtfAdi).GetProperty(nameof(EtfAdi.Sembol));
        var maxLengthAttr = property!.GetCustomAttributes(typeof(MaxLengthAttribute), false)
            .FirstOrDefault() as MaxLengthAttribute;

        Assert.NotNull(maxLengthAttr);
        Assert.Equal(5, maxLengthAttr.Length);
    }

    [Fact]
    public void EtfAdi_Isim_HasMaxLength500()
    {
        var property = typeof(EtfAdi).GetProperty(nameof(EtfAdi.Isim));
        var maxLengthAttr = property!.GetCustomAttributes(typeof(MaxLengthAttribute), false)
            .FirstOrDefault() as MaxLengthAttribute;

        Assert.NotNull(maxLengthAttr);
        Assert.Equal(500, maxLengthAttr.Length);
    }

    [Fact]
    public void EtfAdi_Sembol_IsRequired()
    {
        var property = typeof(EtfAdi).GetProperty(nameof(EtfAdi.Sembol));
        var requiredAttr = property!.GetCustomAttributes(typeof(RequiredAttribute), false)
            .FirstOrDefault() as RequiredAttribute;

        Assert.NotNull(requiredAttr);
    }

    [Fact]
    public void EtfAdi_Isim_IsRequired()
    {
        var property = typeof(EtfAdi).GetProperty(nameof(EtfAdi.Isim));
        var requiredAttr = property!.GetCustomAttributes(typeof(RequiredAttribute), false)
            .FirstOrDefault() as RequiredAttribute;

        Assert.NotNull(requiredAttr);
    }

    [Fact]
    public void EtfAdi_Id_HasKeyAttribute()
    {
        var property = typeof(EtfAdi).GetProperty(nameof(EtfAdi.Id));
        var keyAttr = property!.GetCustomAttributes(typeof(KeyAttribute), false)
            .FirstOrDefault() as KeyAttribute;

        Assert.NotNull(keyAttr);
    }

    [Theory]
    [InlineData("AB", "Valid Symbol")]
    [InlineData("ABCDE", "Maximum 5 chars")]
    [InlineData("X", "Single char")]
    public void EtfAdi_Sembol_AcceptsValidLengths(string sembol, string isim)
    {
        var etf = new EtfAdi
        {
            Sembol = sembol,
            Isim = isim
        };

        var context = new ValidationContext(etf) { MemberName = nameof(EtfAdi.Sembol) };
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateProperty(etf.Sembol, context, results);

        Assert.True(isValid);
    }

    [Fact]
    public void EtfAdi_Sembol_FailsValidationWhenTooLong()
    {
        var etf = new EtfAdi
        {
            Sembol = "ABCDEF",
            Isim = "Test"
        };

        var context = new ValidationContext(etf) { MemberName = nameof(EtfAdi.Sembol) };
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateProperty(etf.Sembol, context, results);

        Assert.False(isValid);
    }
}
