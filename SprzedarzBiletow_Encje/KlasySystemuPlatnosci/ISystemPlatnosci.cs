using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasySystemuPlatnosci
{
    public interface ISystemPlatnosci
    {
        bool PrzetworzPlatnosc(Guid zamowienieId, decimal kwota);
    }
}
