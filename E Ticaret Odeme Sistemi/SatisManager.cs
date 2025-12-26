using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Ticaret_Odeme_Sistemi
{
    internal class SatisManager
    {
        public void SatisYap(List<IOdemeYontemi> odemeYontemi, List<ILoggerService> loggerService)
        {
            foreach (var odeme in odemeYontemi)
            {
                odeme.OdemeYap();
                loggerService.ForEach(logger => logger.Log());
            }

        }
    }
}
