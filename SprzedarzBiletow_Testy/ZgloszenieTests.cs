using SprzedarzBiletow_Encje.BiletyZgloszenia;

namespace SprzedarzBiletow_Testy
{
    public class ZgloszenieTests
    {
        [Fact]
        public void Rozpatrz_ZgloszenieJuzRozpatrzone_RzucaWyjatekIStatusBezZmian()
        {
            // arrange
            var zgloszenie = new Zgloszenie(Guid.NewGuid(), "Nie dostałem biletu po płatności.");
            zgloszenie.Rozpatrz(true, "Rozpatrzone pozytywnie.");

            // act
            var akcja = () => zgloszenie.Rozpatrz(false, "Próba ponownego rozpatrzenia.");

            // assert
            // NiedozwolonaOperacjaException jest internal, więc łapiemy typ bazowy
            Assert.ThrowsAny<InvalidOperationException>(akcja);
            Assert.Equal(StatusZgloszenia.RozpatrzonePozytywnie, zgloszenie.Status);
            Assert.Equal("Rozpatrzone pozytywnie.", zgloszenie.KomentarzAdministratora);
        }
    }
}
