using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.KlasyUzytkownika
{
    public abstract class Uzytkownik
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Email { get; }
        public string Haslo { get; private set; }
        public bool CzyZalogowany { get; private set; }

        protected Uzytkownik(string email, string haslo)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("Niepoprawny adres e-mail.", nameof(email));
            if (string.IsNullOrWhiteSpace(haslo) || haslo.Length < 6)
                throw new ArgumentException("Hasło musi mieć minimum 6 znaków.", nameof(haslo));

            Email = email;
            Haslo = haslo;
        }
        /// <summary>
        /// Metoda logowania użytkownika
        /// </summary>
        /// <param name="haslo"></param>
        /// <returns></returns>
        public virtual bool Zaloguj(string haslo)
        {
            if (Haslo == haslo)
            {
                CzyZalogowany = true;
                return true;
            }
            return false;
        }
        /// <summary>
        /// Metoda wylogowania użytkownika
        /// </summary>
        public void Wyloguj()
        {
            CzyZalogowany = false;
        }
    }
}

