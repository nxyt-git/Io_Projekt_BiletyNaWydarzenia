using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    public enum StatusZamowienia
    {
        Zarezerwowane,
        Oplacone,
        OplaconeBezBiletu,
        Anulowane,
        Wygasle,
        Zwrocone
    }
}
