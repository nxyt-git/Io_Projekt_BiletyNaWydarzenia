using SprzedarzBiletow_Encje.BiletyZgloszenia;
using SprzedarzBiletow_Encje.KlasySystemuPlatnosci;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyUzytkownika
{
    public class Klient : Uzytkownik
    {
        private readonly List<Zamowienie> _zamowienia = new();
        private readonly List<Bilet> _posiadaneBilety = new();
        private readonly List<Zgloszenie> _zgloszenia = new();

        public IReadOnlyCollection<Zamowienie> Zamowienia => _zamowienia.AsReadOnly();
        public IReadOnlyCollection<Bilet> PosiadaneBilety => _posiadaneBilety.AsReadOnly();
        public IReadOnlyCollection<Zgloszenie> Zgloszenia => _zgloszenia.AsReadOnly();

        public Klient(string email, string haslo) : base(email, haslo) { }

        /// <summary>
        /// Lista wydarzeń zatwierdzonych przez administratora, które klient może przeglądać.
        /// </summary>
        /// <param name="wydarzenia"></param>
        /// <param name="fraza"></param>
        /// <returns></returns>
        public IEnumerable<Wydarzenie> PrzegladajWydarzenia(IEnumerable<Wydarzenie> wydarzenia, string? fraza = null)
        {
            var dostepne = wydarzenia.Where(w => w.Status == StatusWydarzenia.Zatwierdzone);

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                dostepne = dostepne.Where(w => w.Nazwa.Contains(fraza, StringComparison.OrdinalIgnoreCase));
            }

            return dostepne.ToList();
        }
        /// <summary>
        /// Metoda kupna biletu przez klienta
        /// </summary>
        /// <param name="wydarzenie">Wydarzenie na które klient kupuje bilet</param>
        /// <param name="liczbaBiletow">Liczba biletów, które klient kupuje</param>
        /// <param name="przypisywanieBiletow">Interface przypisania biletów</param>
        /// <param name="systemPlatnosci">Interface systemu płatności</param>
        /// <returns></returns>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public Zamowienie KupBilet(
            Wydarzenie wydarzenie,
            int liczbaBiletow,
            IPrzypisywanieBiletow przypisywanieBiletow,
            ISystemPlatnosci systemPlatnosci)
        {
            if (wydarzenie.Status != StatusWydarzenia.Zatwierdzone)
                throw new NiedozwolonaOperacjaException("Nie można kupić biletu na niezatwierdzone wydarzenie.");

            var zamowienie = new Zamowienie(liczbaBiletow, wydarzenie.PulaBiletow, przypisywanieBiletow);
            _zamowienia.Add(zamowienie);

            decimal kwota = wydarzenie.CenaBiletu * liczbaBiletow;
            bool czyOplacono = systemPlatnosci.PrzetworzPlatnosc(zamowienie.Id, kwota);

            if (czyOplacono)
            {
                zamowienie.Oplac();
                if (zamowienie.Stan.Status == StatusZamowienia.Oplacone)
                {
                    for (int i = 0; i < liczbaBiletow; i++)
                    {
                        _posiadaneBilety.Add(new Bilet(wydarzenie.Id, zamowienie.Id, wydarzenie.Nazwa));
                    }
                }
            }
            else
            {
                zamowienie.OdrzucPlatnosc();
            }

            return zamowienie;
        }
        /// <summary>
        /// Metoda zgłoszenia problemów przez klienta
        /// </summary>
        /// <param name="tresc">Treść zgłoszenia</param>
        /// <param name="zamowienie">Zamówienie którego dotyczy zgłoszenie</param>
        /// <returns></returns>
        public Zgloszenie ZglosProblem(string tresc, Zamowienie? zamowienie = null)
        {
            var zgloszenie = new Zgloszenie(Id, tresc, zamowienie);
            _zgloszenia.Add(zgloszenie);
            return zgloszenie;
        }
        /// <summary>
        /// Dodanie biletu do listy biletów klienta.
        /// </summary>
        /// <param name="bilet"></param>
        internal void DodajBilet(Bilet bilet)
        {
            _posiadaneBilety.Add(bilet);
        }
    }
}