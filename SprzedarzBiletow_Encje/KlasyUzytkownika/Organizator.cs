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

        public Wydarzenie UtworzWydarzenie(string nazwa, string opis, DateTime data, int liczbaBiletow, decimal cenaBiletu)
        {
            if (!CzyZatwierdzony)
                throw new NiedozwolonaOperacjaException("Niezatwierdzony organizator nie może tworzyć wydarzeń.");

            var wydarzenie = new Wydarzenie(nazwa, opis, data, liczbaBiletow, cenaBiletu, Id);
            _wydarzenia.Add(wydarzenie);
            return wydarzenie;
        }

        public void EdytujWydarzenie(Guid wydarzenieId, string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
        {
            var wydarzenie = _wydarzenia.FirstOrDefault(w => w.Id == wydarzenieId)
                ?? throw new NiedozwolonaOperacjaException("Wydarzenie nie należy do tego organizatora.");

            wydarzenie.Edytuj(nowaNazwa, nowyOpis, nowaData, nowaCena);
        }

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
