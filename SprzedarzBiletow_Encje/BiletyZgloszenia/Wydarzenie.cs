using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.BiletyZgloszenia
{
    public class Wydarzenie
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Nazwa { get; private set; }
        public string Opis { get; private set; }
        public DateTime DataWydarzenia { get; private set; }
        public decimal CenaBiletu { get; private set; }
        public StatusWydarzenia Status { get; private set; }
        public Guid OrganizatorId { get; }
        public PulaBiletow PulaBiletow { get; }

        public Wydarzenie(string nazwa, string opis, DateTime dataWydarzenia, int liczbaBiletow, decimal cenaBiletu, Guid organizatorId)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa wydarzenia nie może być pusta.", nameof(nazwa));
            if (liczbaBiletow <= 0)
                throw new ArgumentException("Liczba biletów musi być większa od 0.", nameof(liczbaBiletow));
            if (cenaBiletu < 0)
                throw new ArgumentException("Cena biletu nie może być ujemna.", nameof(cenaBiletu));

            Nazwa = nazwa;
            Opis = opis;
            DataWydarzenia = dataWydarzenia;
            CenaBiletu = cenaBiletu;
            OrganizatorId = organizatorId;
            Status = StatusWydarzenia.OczekujaceNaZatwierdzenie;
            PulaBiletow = new PulaBiletow(liczbaBiletow);
        }

        public void Edytuj(string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
        {
            if (Status == StatusWydarzenia.Usuniete)
                throw new NiedozwolonaOperacjaException("Nie można edytować usuniętego wydarzenia.");

            if (!string.IsNullOrWhiteSpace(nowaNazwa)) Nazwa = nowaNazwa;
            Opis = nowyOpis;
            DataWydarzenia = nowaData;
            if (nowaCena >= 0) CenaBiletu = nowaCena;
        }

        public void Zatwierdz()
        {
            if (Status != StatusWydarzenia.OczekujaceNaZatwierdzenie)
                throw new NiedozwolonaOperacjaException("Można zatwierdzić tylko oczekujące wydarzenie.");
            Status = StatusWydarzenia.Zatwierdzone;
        }

        public void Odrzuc()
        {
            if (Status != StatusWydarzenia.OczekujaceNaZatwierdzenie)
                throw new NiedozwolonaOperacjaException("Można odrzucić tylko oczekujące wydarzenie.");
            Status = StatusWydarzenia.Odrzucone;
        }

        public void Usun()
        {
            Status = StatusWydarzenia.Usuniete;
        }
    }
}
