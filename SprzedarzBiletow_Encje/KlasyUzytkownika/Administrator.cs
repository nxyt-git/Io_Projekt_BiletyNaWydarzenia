using SprzedarzBiletow_Encje.BiletyZgloszenia;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyUzytkownika
{
    public class Administrator : Uzytkownik
    {
        public Administrator(string email, string haslo) : base(email, haslo) { }

        public void ZatwierdzKontoOrganizatora(Organizator organizator)
        {
            if (organizator.CzyZatwierdzony)
                throw new NiedozwolonaOperacjaException("Konto organizatora jest już zatwierdzone.");

            organizator.Zatwierdz();
        }

        public void ZatwierdzWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Zatwierdz();

        public void OdrzucWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Odrzuc();

        public void EdytujWydarzenie(Wydarzenie wydarzenie, string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
            => wydarzenie.Edytuj(nowaNazwa, nowyOpis, nowaData, nowaCena);

        public void UsunWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Usun();

        public void RozpatrzZgloszenie(
            Zgloszenie zgloszenie,
            bool czyPozytywnie,
            string komentarz,
            bool przypiszBiletRecznie = false,
            Klient? klient = null,
            Wydarzenie? wydarzenie = null)
        {
            zgloszenie.Rozpatrz(czyPozytywnie, komentarz);

            if (czyPozytywnie && przypiszBiletRecznie && zgloszenie.PowiazaneZamowienie != null)
            {
                zgloszenie.PowiazaneZamowienie.PrzypiszBiletRecznie();

                if (zgloszenie.PowiazaneZamowienie.Stan.Status == StatusZamowienia.Oplacone
                    && klient != null
                    && wydarzenie != null)
                {
                    for (int i = 0; i < zgloszenie.PowiazaneZamowienie.LiczbaBiletow; i++)
                    {
                        klient.DodajBilet(new Bilet(wydarzenie.Id, zgloszenie.PowiazaneZamowienie.Id, wydarzenie.Nazwa));
                    }
                }
            }
        }
    }
}

