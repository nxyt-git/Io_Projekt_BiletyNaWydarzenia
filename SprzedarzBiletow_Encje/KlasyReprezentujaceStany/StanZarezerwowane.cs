using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    public class StanZarezerwowane : StanZamowienia
    {
        public override StatusZamowienia Status => StatusZamowienia.Zarezerwowane;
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
        public void Anuluj(Zamowienie zamowienie)
        {
            zamowienie.ZwolnijBilety();
            zamowienie.UstawStan(new StanAnulowane());
        }
        public override void Wygas(Zamowienie zamowienie)
        {
            zamowienie.ZwolnijBilety();
            zamowienie.UstawStan(new StanWygasle());
        }
    }
}
