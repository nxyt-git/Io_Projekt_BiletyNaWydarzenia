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

        /// <summary>
        /// Konstruktor wydarzenia
        /// </summary>
        /// <param name="nazwa">Nazwa wydarzenia</param>
        /// <param name="opis">Opis wydarzenia</param>
        /// <param name="dataWydarzenia">Data wydarzenia</param>
        /// <param name="liczbaBiletow">Liczba dostepnych biletow na wydarzenie</param>
        /// <param name="cenaBiletu">Cena biletu w PLN</param>
        /// <param name="organizatorId">Id organizatora wydarzenia</param>
        /// <exception cref="ArgumentException"></exception>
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

        /// <summary>
        /// Opcja edycji szczegolow wydarzenia
        ///
        /// </summary>
        /// <param name="nowaNazwa">Nowa nazwa</param>
        /// <param name="nowyOpis">Nowy opis</param>
        /// <param name="nowaData">Nowa data</param>
        /// <param name="nowaCena">Nowa cena</param>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void Edytuj(string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
        {
            if (Status == StatusWydarzenia.Usuniete)
                throw new NiedozwolonaOperacjaException("Nie można edytować usuniętego wydarzenia.");

            if (!string.IsNullOrWhiteSpace(nowaNazwa)) Nazwa = nowaNazwa;
            Opis = nowyOpis;
            DataWydarzenia = nowaData;
            if (nowaCena >= 0) CenaBiletu = nowaCena;
        }

        /// <summary>
        /// Metoda potwierdzania wydarzeń, dostepna dla administracji
        /// </summary>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void Zatwierdz()
        {
            if (Status != StatusWydarzenia.OczekujaceNaZatwierdzenie)
                throw new NiedozwolonaOperacjaException("Można zatwierdzić tylko oczekujące wydarzenie.");
            Status = StatusWydarzenia.Zatwierdzone;
        }

        /// <summary>
        /// Metoda odrzucania nieprawidłowych wydarzeń
        /// </summary>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void Odrzuc()
        {
            if (Status != StatusWydarzenia.OczekujaceNaZatwierdzenie)
                throw new NiedozwolonaOperacjaException("Można odrzucić tylko oczekujące wydarzenie.");
            Status = StatusWydarzenia.Odrzucone;
        }
        /// <summary>
        /// Metoda zaznaczania statusu wydarzeń jako usunięte,
        /// Odrzucenie po zatwierdzeniu
        /// </summary>
        public void Usun()
        {
            Status = StatusWydarzenia.Usuniete;
        }
    }
}
