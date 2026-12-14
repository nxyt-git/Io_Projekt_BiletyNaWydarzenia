using SprzedarzBiletow_Encje.KlasyReprezentujaceStany;

namespace SprzedarzBiletow_Encje
{

    public class Zamowienie
    {
        
        public Guid Id { get; } = Guid.NewGuid();

       
        public int LiczbaBiletow { get; private set; }

      
        public IStanZamowienia Stan { get; set; }

        private readonly PulaBiletow _pula;
        private readonly IPrzypisywanieBiletow _przypisywanieBiletow;


        public Zamowienie(int liczbaBiletow, PulaBiletow pula, IPrzypisywanieBiletow przypisywanieBiletow)
        {
            ArgumentNullException.ThrowIfNull(pula);
            ArgumentNullException.ThrowIfNull(przypisywanieBiletow);

            _pula = pula;
            _przypisywanieBiletow = przypisywanieBiletow;

            ZarezerwujBilety(liczbaBiletow);
            Stan = new StanZarezerwowane();
        }

        private void ZarezerwujBilety(int liczbaBiletow)
        {
            _pula.Zarezerwuj(liczbaBiletow);
            LiczbaBiletow = liczbaBiletow;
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
