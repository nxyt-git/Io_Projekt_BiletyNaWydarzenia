using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    public interface IStanZamowienia
    {
        public StatusZamowienia Status { get; }
        void Oplac(Zamowienie zamowienie);
        void OdrzucPlatnosc(Zamowienie zamowienie);
        void Anuluj(Zamowienie zamowienie);
        void Wygas(Zamowienie zamowienie);
        void PrzypiszBiletRecznie(Zamowienie zamowienie);
        void ZwrocPieniadze(Zamowienie zamowienie);
    }
}
