namespace Library_SOLID_Challenge
{
    public static class NotificationFactory
    {

        public static INotificationService Create(string type)
        {
            switch(type.ToLower())
            {
                case "email":
                    return new EmailNotification();

                case "sms":
                    return new SmsNotification();

                default:
                    throw new ArgumentException("Tipo de notificação inválido.");
            }
        }
    }
}
