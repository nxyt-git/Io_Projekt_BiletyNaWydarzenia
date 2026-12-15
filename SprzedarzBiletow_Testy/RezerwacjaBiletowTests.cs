using SprzedarzBiletow_Encje;
using Moq;

namespace SprzedarzBiletow_Testy
{

    public class RezerwacjaBiletowTests
    {
        [Fact]
        public void UtworzZamowienie_WystarczajacaLiczbaBiletow_ZmniejszaDostepneBiletyWPuli()
        {
           
            var pula = new PulaBiletow(100);
            var przypisywanie = new Mock<IPrzypisywanieBiletow>();

           
            var zamowienie = new Zamowienie(5, pula, przypisywanie.Object);

           
            Assert.Equal(95, pula.Dostepne);
            Assert.Equal(StatusZamowienia.Zarezerwowane, zamowienie.Stan.Status);
        }

        [Fact]
        public void UtworzZamowienie_WiecejBiletowNizDostepnych_RzucaWyjatekIPulaBezZmian()
        {
        
            var pula = new PulaBiletow(3);
            var przypisywanie = new Mock<IPrzypisywanieBiletow>();

          
            var akcja = () => new Zamowienie(4, pula, przypisywanie.Object);

            
            Assert.Throws<InvalidOperationException>(akcja);
            Assert.Equal(3, pula.Dostepne);
        }
    }
}
