using SprzedarzBiletow_Encje;
using SprzedarzBiletow_Encje.BiletyZgloszenia;
using SprzedarzBiletow_Encje.KlasySystemuPlatnosci;
using SprzedarzBiletow_Encje.KlasyUzytkownika;
using Moq;
namespace SprzedarzBiletow_Testy
{
    public class UnitTest1
    {
        [Fact]
        public void StworzAdminaOrganizatoraWydarzenie_ZatwierdzWydarzenieIOrganizatora_ZwrocZatwierdzono()
        {
            //arrange
            Administrator Admin = new Administrator("admin@admin.pl","123456");
            Organizator organizator = new Organizator("org@gmail.com", "123456", "Organizacja");
            Wydarzenie wydarzenie = new Wydarzenie("Koncert", "Koncert artystyczny opis", new DateTime(2027,01,01), 1000, 70.00m, organizator.Id);

            //act
            Admin.ZatwierdzKontoOrganizatora(organizator);
            Admin.ZatwierdzWydarzenie(wydarzenie);
            //assert
            Assert.Equal(organizator.CzyZatwierdzony, true);
            Assert.Equal(wydarzenie.Status, StatusWydarzenia.Zatwierdzone);
        }
        [Fact]
        public void KlientKupBilet_PrzetworzPlatnosc_DodajBiletyDoListyPosiadanychBiletow()
        {
            //arrange
            Administrator Admin = new Administrator("admin@admin.pl", "123456");
            Organizator organizator = new Organizator("org@gmail.com", "123456", "Organizacja");
            Wydarzenie wydarzenie = new Wydarzenie("Koncert", "Koncert artystyczny opis", new DateTime(2027, 01, 01), 1000, 70.00m, organizator.Id);

            var mockPrzypisywanie = new Mock<IPrzypisywanieBiletow>();
            var mockPlatnosci = new Mock<ISystemPlatnosci>();

                    mockPlatnosci
          .Setup(p => p.PrzetworzPlatnosc(It.IsAny<Guid>(), It.IsAny<decimal>()))
          .Returns(true);
                mockPrzypisywanie
        .Setup(p => p.PrzypiszBilet(It.IsAny<Zamowienie>()))
        .Returns(true);


        
            Klient klient = new Klient("klinet@mail.com", "aaabbbccc");
            //act
            Admin.ZatwierdzKontoOrganizatora(organizator);
            Admin.ZatwierdzWydarzenie(wydarzenie);
            var wynik = klient.KupBilet(wydarzenie, 5, mockPrzypisywanie.Object, mockPlatnosci.Object);
                      
            //assert
            mockPlatnosci.Verify(
               p => p.PrzetworzPlatnosc(wynik.Id, 350.00m),
               Times.Once
            );
            Assert.Equal(StatusZamowienia.Oplacone, wynik.Stan.Status);
            Assert.Single(klient.Zamowienia);
            Assert.Equal(5, klient.PosiadaneBilety.Count);
        }

    }
}
