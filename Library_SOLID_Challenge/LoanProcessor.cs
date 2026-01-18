namespace Library_SOLID_Challenge
{
    public class LoanProcessor
    {
        private readonly INotificationService _notificationService;


        public LoanProcessor (INotificationService notificationService)
        {
            _notificationService = notificationService;
        }  

        public void ProcessLoan (IBorrowable item)
        {
            item.Borrow();

            _notificationService.Send("Empréstimo processado com sucesso!");
        }
    }
}
