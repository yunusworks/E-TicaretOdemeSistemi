using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Ticaret_Odeme_Sistemi
{
    internal class KrediKartiManager : IOdemeYontemi
    {
        public void OdemeYap()
        {
            Console.WriteLine("Kredi kartı ile ödendi");
        }
    }
}
