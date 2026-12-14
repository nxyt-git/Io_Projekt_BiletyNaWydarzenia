using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    /// <summary>
    /// Klasa reprezentująca stan zgłoszeń anulowany
    /// </summary>
    internal class StanAnulowane : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
    }
}
