namespace Library_SOLID_Challenge
{
    public class SmsNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"[SMS] Enviando: {message}");
        }
    }
}
