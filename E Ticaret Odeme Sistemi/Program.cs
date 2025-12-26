namespace E_Ticaret_Odeme_Sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IOdemeYontemi> odemeYontemleri = new List<IOdemeYontemi>
            {
                new KrediKartiManager(),
                new YemekKartiManager()
            };

            List<ILoggerService> loggerServices = new List<ILoggerService>
            {
                new DatabaseLoggerService(),
              new  SmsLoggerService()
            };
            SatisManager satisManager = new SatisManager();
            satisManager.SatisYap(odemeYontemleri, loggerServices );






        }
    }
}
