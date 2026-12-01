using System;
using System.Collections.Generic;
using System.Text;

namespace SprzedarzBiletow_Encje
{
    internal class NiedozwolonaOperacjaException :InvalidOperationException
    {
       
        public NiedozwolonaOperacjaException(string message) : base(message)
        {
        }
    }
}
