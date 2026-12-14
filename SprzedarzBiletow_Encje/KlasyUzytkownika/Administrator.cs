using SprzedarzBiletow_Encje.BiletyZgloszenia;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyUzytkownika
{
    public class Administrator : Uzytkownik
    {
        public Administrator(string email, string haslo) : base(email, haslo) { }

        /// <summary>
        /// Metoda zatwierdzania kont organizatorskich, po ich weryfikacji.
        /// </summary>
        /// <param name="organizator"></param>
        /// <exception cref="NiedozwolonaOperacjaException"></exception>
        public void ZatwierdzKontoOrganizatora(Organizator organizator)
        {
            if (organizator.CzyZatwierdzony)
                throw new NiedozwolonaOperacjaException("Konto organizatora jest już zatwierdzone.");

            organizator.Zatwierdz();
        }
        /// <summary>
        /// Metoda zatwierdzania wydarzeń
        /// </summary>
        /// <param name="wydarzenie"></param>
        public void ZatwierdzWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Zatwierdz();
        /// <summary>
        /// Metoda odrzucania wydarzeń
        /// </summary>
        /// <param name="wydarzenie"></param>
        public void OdrzucWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Odrzuc();
        /// <summary>
        /// Metoda edycji wydarzeń przez administratora
        /// </summary>
        /// <param name="wydarzenie">Wydarzenie edytowane</param>
        /// <param name="nowaNazwa">Nowa nazwa wydarzenia</param>
        /// <param name="nowyOpis">Nowy opis wydarzenia</param>
        /// <param name="nowaData">Nowa data wydarzenia</param>
        /// <param name="nowaCena">Nowa cena wydarzenia</param>
        public void EdytujWydarzenie(Wydarzenie wydarzenie, string nowaNazwa, string nowyOpis, DateTime nowaData, decimal nowaCena)
            => wydarzenie.Edytuj(nowaNazwa, nowyOpis, nowaData, nowaCena);
        /// <summary>
        /// Metoda usuwania wydarzeń
        /// </summary>
        /// <param name="wydarzenie"></param>
        public void UsunWydarzenie(Wydarzenie wydarzenie) => wydarzenie.Usun();
        /// <summary>
        /// Metoda rozpatrująca zgłoszenia przez administratora
        /// </summary>
        /// <param name="zgloszenie">Zgłoszenie wysłane przez użytkowników</param>
        /// <param name="czyPozytywnie">Werdykt administratora</param>
        /// <param name="komentarz">Komentarz administratora</param>
        /// <param name="przypiszBiletRecznie">Przypisanie ręczne biletów w razie awarii systemu płatności, gdy została ona dokonana.</param>
        /// <param name="klient">Klient przesyłający zgłoszenie</param>
        /// <param name="wydarzenie">Wydarzenie którego dotyczy zgłoszenie</param>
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

