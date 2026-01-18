using SOLID_Practice;

public class OrderProcessor
{
    private readonly IOrderRepository _orderRepository;
    private readonly IEmailService _emailService;

    // A classe agora RECEBE as suas dependências no construtor
    public OrderProcessor(IOrderRepository orderRepository, IEmailService emailService)
    {
        _orderRepository = orderRepository;
        _emailService = emailService;
    }

     public void ProcessOrder(Order order)
    {
        if (order.IsValid())
        {
            // O OrderProcessor usa as classes que recebeu
            _orderRepository.Save(order);
            _emailService.Send(order);
        }
    }
}