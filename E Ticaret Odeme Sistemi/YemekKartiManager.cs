using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Ticaret_Odeme_Sistemi
{
    internal class YemekKartiManager : IOdemeYontemi
    {
        public void OdemeYap()
        {
            Console.WriteLine("Yemek kartı ile ödendi");
        }
    }
}
