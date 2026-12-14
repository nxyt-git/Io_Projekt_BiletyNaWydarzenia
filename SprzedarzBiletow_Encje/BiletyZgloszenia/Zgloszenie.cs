using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.BiletyZgloszenia
{
    public class Zgloszenie
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Guid KlientId { get; }
        public Zamowienie? PowiazaneZamowienie { get; }
        public string Tresc { get; }
        public StatusZgloszenia Status { get; private set; } = StatusZgloszenia.Otwarte;
        public string? KomentarzAdministratora { get; private set; }

        /// <summary>
        /// Konstruktor Zgloszenia
        /// </summary>
        /// <param name="klientId">Id klienta</param>
        /// <param name="tresc"> Treść</param>
        /// <param name="powiazaneZamowienie"> Zamówienie którego zgłoszenie dotyczy</param>
        /// <exception cref="ArgumentException"></exception>
        public Zgloszenie(Guid klientId, string tresc, Zamowienie? powiazaneZamowienie = null)
        {
            if (string.IsNullOrWhiteSpace(tresc))
                throw new ArgumentException("Treść zgłoszenia nie może być pusta.", nameof(tresc));

            KlientId = klientId;
            Tresc = tresc;
            PowiazaneZamowienie = powiazaneZamowienie;
        }

        /// <summary>
        /// Funkcja rozpatrzania zgłoszeń przez adminów
        /// </summary>
        /// <param name="czyPozytywnie">Wynik rozpatrzenia</param>
        /// <param name="komentarz"></param>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void Rozpatrz(bool czyPozytywnie, string komentarz)
        {
            if (Status != StatusZgloszenia.Otwarte)
                throw new NiedozwolonaOperacjaException("Zgłoszenie zostało już rozpatrzone.");

            Status = czyPozytywnie ? StatusZgloszenia.RozpatrzonePozytywnie : StatusZgloszenia.Odrzucone;
            KomentarzAdministratora = komentarz;
        }
    }
}
