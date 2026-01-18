namespace Library_SOLID_Challenge
{
    public class EmailNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"[EMAIL] Enviando: {message}");
        }
    }
}
