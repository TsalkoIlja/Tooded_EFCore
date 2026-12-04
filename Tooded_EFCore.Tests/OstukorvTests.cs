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
