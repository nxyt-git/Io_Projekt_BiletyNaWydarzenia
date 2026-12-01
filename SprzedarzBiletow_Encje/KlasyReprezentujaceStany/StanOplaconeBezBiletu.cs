using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    internal class StanOplaconeBezBiletu : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
        public override void PrzypiszBiletRecznie(Zamowienie zamowienie)
        {
            zamowienie.PrzypiszBiletRecznie();
        }
        public override void ZwrocPieniadze(Zamowienie zamowienie)
        {
             zamowienie.ZwrocPieniadze();
        }
    }
}
