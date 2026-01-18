using Library_SOLID_Challenge;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Qual tipo de notificação? (sms/email)");
        string escolha = Console.ReadLine(); // Simule o input do usuário

        try
        {
            INotificationService notificacao = NotificationFactory.Create(escolha);

            // O resto continua igual (Strategy Pattern + Injeção)
            var processador = new LoanProcessor(notificacao);
            var livro = new Book(1, "Design Patterns com C#");

            processador.ProcessLoan(livro); 
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}