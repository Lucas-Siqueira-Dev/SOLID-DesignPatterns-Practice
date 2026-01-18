namespace SOLID_Practice
{
    public class ConsoleEmailService : IEmailService
    {
        public void Send(Order order)
        {
            // Lógica para enviar e-mail
            Console.WriteLine($"E-mail de confirmação enviado para o cliente.");
        }
    }
}
