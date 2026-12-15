using SprzedarzBiletow_Encje.BiletyZgloszenia;

namespace SprzedarzBiletow_Testy
{
    public class WydarzenieTests
    {
        [Theory]
        [InlineData(-10.00, 100)] // ujemna cena biletu
        [InlineData(50.00, 0)]    // zerowa liczba biletów
        public void Konstruktor_NiepoprawnaCenaLubLiczbaBiletow_RzucaArgumentException(double cena, int liczbaBiletow)
        {
            // arrange
            var data = new DateTime(2027, 1, 1);
            var organizatorId = Guid.NewGuid();

            // act
            var akcja = () => new Wydarzenie("Koncert", "Opis", data, liczbaBiletow, (decimal)cena, organizatorId);

            // assert
            Assert.Throws<ArgumentException>(akcja);
        }
    }
}
