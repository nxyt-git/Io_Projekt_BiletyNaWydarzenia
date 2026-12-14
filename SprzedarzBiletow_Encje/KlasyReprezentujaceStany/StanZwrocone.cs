using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    /// <summary>
    /// Klasa reprezentująca zwrócone zamówienia
    /// </summary>
    internal class StanZwrocone : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
    }
}
