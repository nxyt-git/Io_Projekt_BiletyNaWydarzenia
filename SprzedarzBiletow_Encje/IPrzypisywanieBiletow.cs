using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    public interface IPrzypisywanieBiletow
    {
        public bool PrzypiszBilet(Zamowienie zamowienie);
    }
}
