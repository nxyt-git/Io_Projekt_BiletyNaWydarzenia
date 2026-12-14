using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje.BiletyZgloszenia
{
    public class Bilet
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Guid WydarzenieId { get; }
        public Guid ZamowienieId { get; }
        public string NazwaWydarzenia { get; }

        /// <summary>
        /// Konstruktor biletu
        /// </summary>
        /// <param name="wydarzenieId">Id wydarzenia</param>
        /// <param name="zamowienieId">Id Zamówienia</param>
        /// <param name="nazwaWydarzenia">Nazwa wydarzenia</param>
        public Bilet(Guid wydarzenieId, Guid zamowienieId, string nazwaWydarzenia)
        {
            WydarzenieId = wydarzenieId;
            ZamowienieId = zamowienieId;
            NazwaWydarzenia = nazwaWydarzenia;
        }
    }
}
