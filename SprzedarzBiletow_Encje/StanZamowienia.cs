using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    public abstract class StanZamowienia : IStanZamowienia
    {
        public abstract StatusZamowienia Status { get; }

        public virtual void Anuluj(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja anuluj jest niedozwolona w tym stanie");
        }

        public virtual void OdrzucPlatnosc(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja odrzuć płatność jest niedozwolona w tym stanie");
        }

        public virtual void Oplac(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja opłac jest niedozwolona w tym stanie");
        }

        public virtual void PrzypiszBiletRecznie(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja przypisz bilet ręcznie jest niedozwolona w tym stanie");
        }

        public virtual void Wygas(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja wygas jest niedozwolona w tym stanie");
        }

        public virtual void ZwrocPieniadze(Zamowienie zamowienie)
        {
            throw new NiedozwolonaOperacjaException("Operacja zwróć pieniądze jest niedozwolona w tym stanie");
        }
    }
}
