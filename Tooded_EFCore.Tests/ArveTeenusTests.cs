using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.IO;
using System.Net.Mail;
using Moq;
using Xunit;

namespace Tooded_EFCore.Tests;

[Collection("Ostukorv")]
public class ArveTeenusTests : IDisposable
{
    private readonly Mock<IEmailSaatja> _saatja = new();
    private readonly ArveTeenus _teenus;
    private readonly string _pdf = Path.GetTempFileName();

    public ArveTeenusTests()
    {
        _teenus = new ArveTeenus(_saatja.Object);

        Ostukorv.Tyhjenda();

        Ostukorv.Lisa(new Toode
        {
            Id = 1,
            Toodenimetus = "Piim",
            Hind = 1.20f,
            Kogus = 10
        }, 2);
    }

    public void Dispose()
    {
        File.Delete(_pdf);
        Ostukorv.Tyhjenda();
    }

    [Fact]
    public void SaadaArve_KorrektneAadress_SaadabKirjaUheKorra()
    {
        string? viga = _teenus.SaadaArve(
            "ostja@pood.ee", _pdf);

        Assert.Null(viga);

        string oodatudTeema =
    $"Tooded App - {Path.GetFileNameWithoutExtension(_pdf)}";

        string oodatudSisu =
            "Tere!\n\n" +
            "Täname Teid, et kasutate Tooded Appi!\n\n" +
            "Saadame Teile arve PDF-failina. " +
            "Arve leiate selle kirja manusest.\n\n" +
            "Lugupidamisega\n" +
            "Tooded App meeskond";

        _saatja.Verify(s => s.Saada(
            "ostja@pood.ee",
            oodatudTeema,
            oodatudSisu,
            _pdf), Times.Once);

        _saatja.VerifyNoOtherCalls();
    }

    [Fact]
    public void SaadaArve_EdukasSaatmine_TyhjendabKorvi()
    {
        _teenus.SaadaArve("ostja@pood.ee", _pdf);

        Assert.Empty(Ostukorv.Ridad);
        Assert.Equal(0m, Ostukorv.Kokku);
    }

    [Theory]
    [InlineData("")]
    [InlineData("pole-aadress")]
    [InlineData("ostja@")]
    public void SaadaArve_ValeAadress_EiSaadaKirja(
        string aadress)
    {
        string? viga = _teenus.SaadaArve(aadress, _pdf);

        Assert.Equal("Vale e-posti aadress.", viga);
        _saatja.VerifyNoOtherCalls();

        var rida = Assert.Single(Ostukorv.Ridad);
        Assert.Equal(2, rida.Kogus);
    }

    [Fact]
    public void SaadaArve_PdfPuudub_EiSaadaKirja()
    {
        File.Delete(_pdf);

        string? viga = _teenus.SaadaArve(
            "ostja@pood.ee", _pdf);

        Assert.Equal("PDF-faili ei leitud.", viga);
        _saatja.VerifyNoOtherCalls();

        var rida = Assert.Single(Ostukorv.Ridad);
        Assert.Equal(2, rida.Kogus);
    }

    [Fact]
    public void SaadaArve_ServeriViga_KorvJaabAlles()
    {
        _saatja.Setup(s => s.Saada(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Throws(new SmtpException("Server ei vasta"));

        Assert.Throws<SmtpException>(() =>
            _teenus.SaadaArve("ostja@pood.ee", _pdf));

        var rida = Assert.Single(Ostukorv.Ridad);
        Assert.Equal(2, rida.Kogus);
        Assert.Equal(2.40m, Ostukorv.Kokku);
    }
}