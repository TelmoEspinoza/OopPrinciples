namespace OopPrinciples._5Coupling
{
    public class SendEmail: INotificationService
    {
        public void SendNotification(string message)
        {
            // Logic to send an email notification
            Console.WriteLine($"Email sent with message: {message}");
        }
    }
}