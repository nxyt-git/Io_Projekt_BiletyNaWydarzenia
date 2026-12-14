using SprzedarzBiletow_Encje.BiletyZgloszenia;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyUzytkownika
{
    public class Organizator : Uzytkownik
    {
        private readonly List<Wydarzenie> _wydarzenia = new();

        public string NazwaOrganizacji { get; }
        public bool CzyZatwierdzony { get; private set; }
        public IReadOnlyCollection<Wydarzenie> Wydarzenia => _wydarzenia.AsReadOnly();

        public Organizator(string email, string haslo, string nazwaOrganizacji) : base(email, haslo)
        {
            if (string.IsNullOrWhiteSpace(nazwaOrganizacji))
                throw new ArgumentException("Nazwa organizacji nie może być pusta.", nameof(nazwaOrganizacji));

            NazwaOrganizacji = nazwaOrganizacji;
            CzyZatwierdzony = false;
        }
        /// <summary>
        /// Metoda pozwalająca na logowanie organizatorom do serwisu, dopiero po weryfikacji konta przez administratora.
        /// </summary>
        /// <param name="haslo"></param>
        /// <returns></returns>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public override bool Zaloguj(string haslo)
        {
            if (!CzyZatwierdzony)
                throw new NiedozwolonaOperacjaException("Konto organizatora nie zostało jeszcze zatwierdzone.");

            return base.Zaloguj(haslo);
        }

        internal void Zatwierdz()
        {
            CzyZatwierdzony = true;
        }
        /// <summary>
        /// Metoda tworzenia wydarzeń poprzez organizatora
        /// </summary>
        /// <param name="nazwa">Nazwa wydarzenia</param>
        /// <param name="opis">Opis wydarzenia</param>
        /// <param name="data">Data wydarzenia</param>
        /// <param name="liczbaBiletow">Pula biletow</param>
        /// <param name="cenaBiletu">Cena biletu</param>
        /// <returns></returns>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public Wydarzenie UtworzWydarzenie(string nazwa, string opis, DateTime data, int liczbaBiletow, decimal cenaBiletu)
        {
            if (!CzyZatwierdzony)
                throw new NiedozwolonaOperacjaException("Niezatwierdzony organizator nie może tworzyć wydarzeń.");

            var wydarzenie = new Wydarzenie(nazwa, opis, data, liczbaBiletow, cenaBiletu, Id);
            _wydarzenia.Add(wydarzenie);
            return wydarzenie;
        }
        /// <summary>
        /// Metoda edycji wydarzeń
        /// </summary>
        /// <param name="wydarzenieId"></param>
        /// <param name="nowaNazwa"></param>
        /// <param name="nowyOpis"></param>
        /// <param name="nowaData"></param>
        /// <param name="nowaCena"></param>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void EdytujWydarzenie(Guid wydarzenieId, string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
        {
            var wydarzenie = _wydarzenia.FirstOrDefault(w => w.Id == wydarzenieId)
                ?? throw new NiedozwolonaOperacjaException("Wydarzenie nie należy do tego organizatora.");

            wydarzenie.Edytuj(nowaNazwa, nowyOpis, nowaData, nowaCena);
        }
        /// <summary>
        /// Metoda wyliczajaca statystki sprzedaży danego wydarzenia.
        /// </summary>
        /// <param name="wydarzenieId"></param>
        /// <returns></returns>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public (int Sprzedane, int Dostepne, decimal Przychod) PobierzStatystykiSprzedazy(Guid wydarzenieId)
        {
            var wydarzenie = _wydarzenia.FirstOrDefault(w => w.Id == wydarzenieId)
                ?? throw new NiedozwolonaOperacjaException("Wydarzenie nie należy do tego organizatora.");

            int sprzedane = wydarzenie.PulaBiletow.LacznaLiczba - wydarzenie.PulaBiletow.Dostepne;
            decimal przychod = sprzedane * wydarzenie.CenaBiletu;

            return (sprzedane, wydarzenie.PulaBiletow.Dostepne, przychod);
        }
    }
}
