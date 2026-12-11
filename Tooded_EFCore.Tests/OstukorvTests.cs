using System;
using Tooded_EFCore;

namespace Tooded_EFCore.Tests
{
    [Collection("Ostukorv")]
    public class OstukorvTests : IDisposable
    {
        private readonly Toode piim = new()
        {
            Id = 1,
            Toodenimetus = "Piim",
            Hind = 1.20f,
            Kogus = 10
        };

        private readonly Toode leib = new()
        {
            Id = 2,
            Toodenimetus = "Leib",
            Hind = 2.35f,
            Kogus = 10
        };

        public OstukorvTests()
        {
            Ostukorv.Tyhjenda();
        }
        [Fact]
        public void Lisa_TapseltLaoseisuJagу_LisabToote()
        {
            // Ettevalmistus
            var toode = new Toode
            {
                Id = 101,
                Toodenimetus = "Testtoode",
                Hind = 2f,
                Kogus = 5
            };

            // Tegevus
            bool lisatud = Ostukorv.Lisa(toode, 5);

            // Kontroll
            Assert.True(lisatud);

            var rida = Assert.Single(Ostukorv.Ridad);
            Assert.Equal(5, rida.Kogus);
            Assert.Equal(10m, Ostukorv.Kokku);
        }
        [Fact]
        public void Lisa_KorduvaltUleLaoseisu_JatabKorviMuutmata()
        {
            // Ettevalmistus: laos on 5 toodet, korvis juba 3.
            var toode = new Toode
            {
                Id = 102,
                Toodenimetus = "Testtoode",
                Hind = 2f,
                Kogus = 5
            };

            Assert.True(Ostukorv.Lisa(toode, 3));

            // Tegevus: veel 3 lisamine ületaks laoseisu.
            bool lisatud = Ostukorv.Lisa(toode, 3);

            // Kontroll: lisamine ebaõnnestub, senine kogus säilib.
            Assert.False(lisatud);

            var rida = Assert.Single(Ostukorv.Ridad);
            Assert.Equal(3, rida.Kogus);
            Assert.Equal(6m, Ostukorv.Kokku);
        }
        [Fact]
        public void Lisa_LaoseisNull_EiLisaToodet()
        {
            // Ettevalmistus: toodet ei ole laos.
            var toode = new Toode
            {
                Id = 103,
                Toodenimetus = "Otsas toode",
                Hind = 3f,
                Kogus = 0
            };

            // Tegevus
            bool lisatud = Ostukorv.Lisa(toode, 1);

            // Kontroll
            Assert.False(lisatud);
            Assert.Empty(Ostukorv.Ridad);
            Assert.Equal(0m, Ostukorv.Kokku);
        }
        [Fact]
        public void Lisa_SamaNimiErinevadId_LisabEraldiRead()
        {
            // Ettevalmistus: sama nimega erinevad tooted.
            var esimene = new Toode
            {
                Id = 104,
                Toodenimetus = "Mahl",
                Hind = 2f,
                Kogus = 5
            };

            var teine = new Toode
            {
                Id = 105,
                Toodenimetus = "Mahl",
                Hind = 3f,
                Kogus = 5
            };

            // Tegevus
            bool esimeneLisatud = Ostukorv.Lisa(esimene, 2);
            bool teineLisatud = Ostukorv.Lisa(teine, 1);

            // Kontroll
            Assert.True(esimeneLisatud);
            Assert.True(teineLisatud);
            Assert.Equal(2, Ostukorv.Ridad.Count);

            Assert.Contains(Ostukorv.Ridad,
                r => r.Toode.Id == 104 && r.Kogus == 2);

            Assert.Contains(Ostukorv.Ridad,
                r => r.Toode.Id == 105 && r.Kogus == 1);

            Assert.Equal(7m, Ostukorv.Kokku);
        }
        [Fact]
        public void Lisa_TeineToodeUleLaoseisu_SailitabOlemasolevaKorvi()
        {
            // Ettevalmistus: esimene toode on juba korvis.
            var esimene = new Toode
            {
                Id = 106,
                Toodenimetus = "Piim",
                Hind = 2f,
                Kogus = 10
            };

            var teine = new Toode
            {
                Id = 107,
                Toodenimetus = "Leib",
                Hind = 3f,
                Kogus = 1
            };

            Assert.True(Ostukorv.Lisa(esimene, 2));

            // Tegevus: teist toodet soovitakse rohkem, kui laos on.
            bool lisatud = Ostukorv.Lisa(teine, 2);

            // Kontroll: esimene toode ja kogusumma säilivad.
            Assert.False(lisatud);

            var rida = Assert.Single(Ostukorv.Ridad);
            Assert.Equal(106, rida.Toode.Id);
            Assert.Equal(2, rida.Kogus);
            Assert.Equal(4m, Ostukorv.Kokku);
        }
        public void Dispose()
        {
            Ostukorv.Tyhjenda();
        }

        [Fact]
        public void Lisa_UusToode_LisabUheRea()
        {
            // Arrange
            // Ostukorv tühjendatakse konstruktoris

            // Act
            Ostukorv.Lisa(piim, 2);

            // Assert
            Assert.Single(Ostukorv.Ridad);
            Assert.Equal(2, Ostukorv.Ridad[0].Kogus);
        }

        [Fact]
        public void Lisa_SamaToodeKahesti_SuurendabKogust()
        {
            Ostukorv.Lisa(piim, 2);
            Ostukorv.Lisa(piim, 3);

            Assert.Single(Ostukorv.Ridad);
            Assert.Equal(5, Ostukorv.Ridad[0].Kogus);
        }

        [Fact]
        public void Kokku_KaksToodet_LiidabRidadeSummad()
        {
            Ostukorv.Lisa(piim, 2);
            Ostukorv.Lisa(leib, 1);

            decimal kokku = Ostukorv.Kokku;

            Assert.Equal(4.75m, kokku);
        }

        [Fact]
        public void Tyhjenda_TaisKorv_EemaldabKoikRead()
        {
            Ostukorv.Lisa(piim, 1);
            Ostukorv.Lisa(leib, 1);

            Ostukorv.Tyhjenda();

            Assert.Empty(Ostukorv.Ridad);
            Assert.Equal(0m, Ostukorv.Kokku);
        }

        [Fact]
        public void Summa_Rida_KorrutabHinnaKogusega()
        {
            var rida = new OstukorviRida
            {
                Toode = leib,
                Kogus = 3
            };

            Assert.Equal(7.05m, rida.Summa);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(11)]
        public void Lisa_LubamatuKogus_EiMuudaKorvi(int kogus)
        {
            // Ettevalmistus: laos on 10 toodet.
            var toode = new Toode
            {
                Id = 99,
                Toodenimetus = "Testtoode",
                Hind = 2f,
                Kogus = 10
            };

            // Tegevus
            bool lisatud = Ostukorv.Lisa(toode, kogus);

            // Kontroll
            Assert.False(lisatud);
            Assert.Empty(Ostukorv.Ridad);
            Assert.Equal(0m, Ostukorv.Kokku);
        }
    }
}
