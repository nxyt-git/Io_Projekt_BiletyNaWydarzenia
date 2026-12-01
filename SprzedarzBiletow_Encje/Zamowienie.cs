namespace SprzedarzBiletow_Encje
{
    public class Zamowienie
    {
        public int Id { get; set; }
        public int LiczbaBiletow { get; set; }
        public IStanZamowienia Stan { get; set; }

        private IStanZamowienia _stan;


    }
}
