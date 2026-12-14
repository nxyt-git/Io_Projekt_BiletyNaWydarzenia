using SprzedarzBiletow_Encje.KlasyReprezentujaceStany;

namespace SprzedarzBiletow_Encje
{
    public class Zamowienie
    {
        public Guid Id { get; } = Guid.NewGuid();
        public int LiczbaBiletow { get; set; }
        public IStanZamowienia Stan { get; set; }

        private IStanZamowienia _stan;
        private PulaBiletow _pula;
        private IPrzypisywanieBiletow _przypisywanieBiletow;

        public Zamowienie(int liczbaBiletow, PulaBiletow pula, IPrzypisywanieBiletow przypisywanieBiletow)
        {
            pula.Zarezerwuj(liczbaBiletow);
            LiczbaBiletow = liczbaBiletow;
            _pula = pula;
            _przypisywanieBiletow = przypisywanieBiletow;
            Stan = new StanZarezerwowane();
        }

        public void Oplac()
        {
            Stan.Oplac(this);
        }
        public void OdrzucPlatnosc()
        {
            Stan.OdrzucPlatnosc(this);
        }
        public void Anuluj()
        {
            Stan.Anuluj(this);
        }
        public void Wygas()
        {
            Stan.Wygas(this);
        }
        public void PrzypiszBiletRecznie()
        {
            Stan.PrzypiszBiletRecznie(this);
        }
        public void ZwrocPieniadze()
        {
            Stan.ZwrocPieniadze(this);
        }
        internal void UstawStan(IStanZamowienia stan)
        {
            Stan = stan;
        }
        internal bool przypiszBilet()
        {
            return _przypisywanieBiletow.PrzypiszBilet(this);
        }
        internal void ZwolnijBilety()
        {
            _pula.Zwolnij(LiczbaBiletow);
        }
    }
}
