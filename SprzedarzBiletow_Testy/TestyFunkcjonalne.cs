using SprzedarzBiletow_Encje.BiletyZgloszenia;
using SprzedarzBiletow_Encje.KlasyUzytkownika;

namespace SprzedarzBiletow_Testy
{
    /// <summary>
    /// Testy funkcjonalne sprawdzające całe scenariusze przypadków użycia.
    /// </summary>
    public class TestyFunkcjonalne
    {
        /// <summary>
        /// UC-09 "Utwórz wydarzenie": od założenia kont, przez utworzenie wydarzenia
        /// przez organizatora, aż po jego zatwierdzenie przez administratora
        /// i pojawienie się na liście wydarzeń klienta.
        /// </summary>
        [Fact]
        public void UC09_UtworzWydarzenie_ZatwierdzenieOrganizatoraIWydarzenia_WydarzenieWidoczneDlaKlienta()
        {
            // arrange
            var admin = new Administrator("admin@admin.pl", "123456");
            var organizator = new Organizator("org@gmail.com", "123456", "Organizacja");
            var klient = new Klient("klient@mail.com", "123456");

            // act + assert, krok po kroku (scenariusz UC-09)

            // 2. Admin zatwierdza konto organizatora
            admin.ZatwierdzKontoOrganizatora(organizator);
            Assert.True(organizator.CzyZatwierdzony);

            // 3. Organizator tworzy wydarzenie, status OczekujaceNaZatwierdzenie
            var wydarzenie = organizator.UtworzWydarzenie(
                "Koncert", "Koncert artystyczny", new DateTime(2027, 1, 1), 1000, 70.00m);
            Assert.Equal(StatusWydarzenia.OczekujaceNaZatwierdzenie, wydarzenie.Status);

            // 4. Klient przegląda wydarzenia, wydarzenia jeszcze nie ma na liście
            var przedZatwierdzeniem = klient.PrzegladajWydarzenia(organizator.Wydarzenia);
            Assert.DoesNotContain(wydarzenie, przedZatwierdzeniem);

            // 5. Admin zatwierdza wydarzenie
            admin.ZatwierdzWydarzenie(wydarzenie);
            Assert.Equal(StatusWydarzenia.Zatwierdzone, wydarzenie.Status);

            // 6. Klient przegląda ponownie, wydarzenie jest na liście
            var poZatwierdzeniu = klient.PrzegladajWydarzenia(organizator.Wydarzenia);
            Assert.Contains(wydarzenie, poZatwierdzeniu);
        }
    }
}
