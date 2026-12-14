using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyReprezentujaceStany
{
    /// <summary>
    /// Klasa reprezentująca bilety po terminie.
    /// </summary>
    internal class StanWygasle : StanZamowienia
    {
        public override StatusZamowienia Status => throw new NotImplementedException();
    }
}
