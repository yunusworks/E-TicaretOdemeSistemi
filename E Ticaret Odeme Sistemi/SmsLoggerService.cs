namespace E_Ticaret_Odeme_Sistemi
{
    internal class SmsLoggerService : ILoggerService
    {
        public void Log()
        {
            Console.WriteLine("Sms'e Loglandı");
        }
    }
}
