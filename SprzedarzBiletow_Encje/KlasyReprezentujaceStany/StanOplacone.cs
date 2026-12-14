using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    /// <summary>
    /// Klasa reprezentująca stan zgłoszeń opłacony
    /// </summary>
    internal class StanOplacone : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
    }
}
