using SOLID_Practice;

class Program
{
    static void Main(string[] args)
    {
        // 1. Criar as instâncias das classes de baixo nível
        IOrderRepository repository = new ConsoleOrderRepository();
        IEmailService email = new ConsoleEmailService();

        // 2. Criar a instância da classe de alto nível
        // e INJETAR as dependências pelo construtor
        var orderProcessor = new OrderProcessor(repository, email);

        // 3. Criar um pedido para testar
        var newOrder = new Order { OrderId = 12345 };

        // 4. Executar o processamento
        orderProcessor.ProcessOrder(newOrder);
    }
}