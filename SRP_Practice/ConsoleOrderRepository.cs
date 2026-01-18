public class ConsoleOrderRepository : IOrderRepository // Aqui você diz que a classe segue o contrato
{
    public void Save(Order order)
    {
        Console.WriteLine($"Pedido {order.OrderId} salvo no banco.");
    }
}