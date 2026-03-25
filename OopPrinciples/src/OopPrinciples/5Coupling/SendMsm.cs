namespace OopPrinciples._5Coupling
{
 public class SendMsm: INotificationService
    {
        public void SendNotification(string message)
        {
            // Logic to send an SMS notification
            Console.WriteLine($"SMS sent with message: {message}");
        }
    }
}