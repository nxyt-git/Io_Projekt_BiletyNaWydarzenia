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

        public Bilet(Guid wydarzenieId, Guid zamowienieId, string nazwaWydarzenia)
        {
            WydarzenieId = wydarzenieId;
            ZamowienieId = zamowienieId;
            NazwaWydarzenia = nazwaWydarzenia;
        }
    }
}
