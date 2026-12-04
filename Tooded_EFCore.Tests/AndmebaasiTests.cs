using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tooded_EFCore.Tests;

public class AndmebaasiTests : AndmebaasiTest
{
    private Kategooria LisaKategooria()
    {
        var kategooria = new Kategooria
        {
            Kategooria_nimetus = "Joogid",
            Kirjeldus = "Testimiseks loodud kategooria"
        };

        Db.Kategooriatabel.Add(kategooria);
        Db.SaveChanges();

        return kategooria;
    }

    [Fact]
    public void Andmebaas_UusAndmebaas_TabelidOnTyhjad()
    {
        Assert.Empty(Db.Kategooriatabel);
        Assert.Empty(Db.Toodetabel);
        Assert.Empty(Db.Kasutajad);
    }

    [Fact]
    public void Toode_IlmaPildifailita_Salvestub()
    {
        // Ettevalmistus
        var kategooria = LisaKategooria();

        var vesi = new Toode
        {
            Toodenimetus = "Vesi",
            Kogus = 10,
            Hind = 0.99f,
            KategooriaId = kategooria.Id,
            Pilt = ""
        };

        // Tegevus
        Db.Toodetabel.Add(vesi);
        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        // Kontroll
        var salvestatud = Assert.Single(Db.Toodetabel);

        Assert.Equal("Vesi", salvestatud.Toodenimetus);
        Assert.Equal("", salvestatud.Pilt);
    }

    [Fact]
    public void Toode_OlematuKategooria_AnnabVea()
    {
        var toode = new Toode
        {
            Toodenimetus = "Viga",
            Kogus = 1,
            Hind = 1f,
            KategooriaId = 99,
            Pilt = ""
        };

        Db.Toodetabel.Add(toode);

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kasutaja_SamaEmailKahesti_AnnabVea()
    {
        Db.Kasutajad.Add(new Kasutaja
        {
            Nimi = "A",
            Email = "sama@pood.ee",
            ParoolHash = "x"
        });

        Db.Kasutajad.Add(new Kasutaja
        {
            Nimi = "B",
            Email = "sama@pood.ee",
            ParoolHash = "y"
        });

        Assert.Throws<DbUpdateException>(() => Db.SaveChanges());
    }

    [Fact]
    public void Kategooria_Include_LaebKaTooted()
    {
        var kategooria = LisaKategooria();

        Db.Toodetabel.Add(new Toode
        {
            Toodenimetus = "Mahl",
            Kogus = 5,
            Hind = 1.50f,
            KategooriaId = kategooria.Id,
            Pilt = ""
        });

        Db.SaveChanges();
        Db.ChangeTracker.Clear();

        var joogid = Db.Kategooriatabel
            .Include(k => k.Tooded)
            .Single(k => k.Id == kategooria.Id);

        var toode = Assert.Single(joogid.Tooded);
        Assert.Equal("Mahl", toode.Toodenimetus);
    }
}
