using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    /// <summary>
    /// Klasa reprezentująca bilety zarezerowwane przed potwierdzeniem płatności
    /// </summary>
    public class StanZarezerwowane : StanZamowienia
    {
        public override StatusZamowienia Status => StatusZamowienia.Zarezerwowane;
        /// <summary>
        /// Metoda opłacenia zamówienia
        /// </summary>
        /// <param name="zamowienie"></param>
        public override void Oplac(Zamowienie zamowienie)
        {
            if(zamowienie.przypiszBilet())
            {
                zamowienie.UstawStan(new StanOplacone());
            }
            else
            {
                zamowienie.UstawStan(new StanOplaconeBezBiletu());
            }
        }
        public override void OdrzucPlatnosc(Zamowienie zamowienie)
        {
        }
        /// <summary>
        /// Metoda anulowania rezerwacji
        /// </summary>
        /// <param name="zamowienie"></param>
        public void Anuluj(Zamowienie zamowienie)
        {
            zamowienie.ZwolnijBilety();
            zamowienie.UstawStan(new StanAnulowane());
        }
        /// <summary>
        /// Metoda zwolnienia biletu, w przypadku gdy klient nie podjął działania
        /// </summary>
        /// <param name="zamowienie"></param>
        public override void Wygas(Zamowienie zamowienie)
        {
            zamowienie.ZwolnijBilety();
            zamowienie.UstawStan(new StanWygasle());
        }
    }
}
