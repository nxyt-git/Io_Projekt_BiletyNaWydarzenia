using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    internal class StanOplaconeBezBiletu : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
    }
}
