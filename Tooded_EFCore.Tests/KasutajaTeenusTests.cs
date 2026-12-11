using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Tooded_EFCore.Tests;

public class KasutajaTeenusTests : AndmebaasiTest
{
    private readonly KasutajaTeenus _teenus;

    public KasutajaTeenusTests()
    {
        // Testkasutaja luuakse ainult ajutisse SQLite andmebaasi.
        Db.Kasutajad.Add(new Kasutaja
        {
            Nimi = "Test",
            Email = "test@pood.ee",
            ParoolHash = PasswordHelper.Hash("salajane"),
            Roll = "admin"
        });

        Db.SaveChanges();

        _teenus = new KasutajaTeenus(Db);
    }

    [Fact]
    public void LogiSisse_OigedAndmed_TagastabKasutaja()
    {
        var kasutaja = _teenus.LogiSisse(
            "test@pood.ee", "salajane");

        Assert.NotNull(kasutaja);
        Assert.Equal("test@pood.ee", kasutaja.Email);
        Assert.Equal("admin", kasutaja.Roll);
    }

    [Fact]
    public void LogiSisse_ValeParool_TagastabNull()
    {
        var kasutaja = _teenus.LogiSisse(
            "test@pood.ee", "vale");

        Assert.Null(kasutaja);
    }

    [Fact]
    public void LogiSisse_TundmatuEmail_TagastabNull()
    {
        var kasutaja = _teenus.LogiSisse(
            "keegi@pood.ee", "salajane");

        Assert.Null(kasutaja);
    }

    [Fact]
    public void LogiSisse_SuuredTahedJaTuhikud_TootabKa()
    {
        var kasutaja = _teenus.LogiSisse(
            "  TEST@Pood.ee ", "salajane");

        Assert.NotNull(kasutaja);
        Assert.Equal("test@pood.ee", kasutaja.Email);
    }
    [Fact]
    public void LogiSisse_TuhiParool_TagastabNull()
    {
        // Ettevalmistus: testkasutaja on loodud konstruktoris.
        string email = "test@pood.ee";

        // Tegevus
        var kasutaja = _teenus.LogiSisse(email, "");

        // Kontroll
        Assert.Null(kasutaja);
    }
}
