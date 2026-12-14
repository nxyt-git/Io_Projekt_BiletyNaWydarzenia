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

        public Zgloszenie(Guid klientId, string tresc, Zamowienie? powiazaneZamowienie = null)
        {
            if (string.IsNullOrWhiteSpace(tresc))
                throw new ArgumentException("Treść zgłoszenia nie może być pusta.", nameof(tresc));

            KlientId = klientId;
            Tresc = tresc;
            PowiazaneZamowienie = powiazaneZamowienie;
        }

        public void Rozpatrz(bool czyPozytywnie, string komentarz)
        {
            if (Status != StatusZgloszenia.Otwarte)
                throw new NiedozwolonaOperacjaException("Zgłoszenie zostało już rozpatrzone.");

            Status = czyPozytywnie ? StatusZgloszenia.RozpatrzonePozytywnie : StatusZgloszenia.Odrzucone;
            KomentarzAdministratora = komentarz;
        }
    }
}
}
