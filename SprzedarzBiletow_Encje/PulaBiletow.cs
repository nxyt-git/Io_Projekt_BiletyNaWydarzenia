using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    public class PulaBiletow
    {
        public int LacznaLiczba;
        public int Dostepne;
        public PulaBiletow(int lacznaLibcza)
        {
            LacznaLiczba = lacznaLibcza;
            Dostepne = lacznaLibcza;
        }

        public void Zarezerwuj(int liczbaBiletow)
        {
            if(liczbaBiletow <= 0)
            {
                throw new ArgumentException("Liczba biletów do zarezerwowania musi być dodatnia.");
            }
            if (Dostepne < liczbaBiletow)
            {
                throw new InvalidOperationException("Nie ma wystarczającej liczby dostępnych biletów.");
            }
            Dostepne -= liczbaBiletow;
        }
        public void Zwolnij(int liczbaBiletow)
        {
            if(liczbaBiletow <= 0)
            {
                throw new ArgumentException("Liczba biletów do zwolnienia musi być dodatnia.");
            }
            if(liczbaBiletow > LacznaLiczba)
            {
                throw new InvalidOperationException("Nie można zwolnić więcej biletów niż wynosi całkowita liczba biletów.");
            }
            Dostepne += liczbaBiletow;
        }
    }
}
