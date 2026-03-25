namespace OopPrinciples.Abstraction
{
    public class EmailService
    {
        public void SendEmail()
        {
            Connect();
            Authenticate();
            // Simulate sending an email
            Console.WriteLine($"Sending email ...");
            Disconnect();

        }
        private void Connect()
        {
            // Simulate connecting to an email server
            Console.WriteLine($"Connecting to email server ...");
        }

        private void Authenticate()
        {
            //` Simulate authenticating to an email server
            Console.WriteLine($"Authenticating to email server ...");
        }
        private void Disconnect()
        {
            // Simulate disconnecting from an email server
            Console.WriteLine($"Disconnecting from email server ...");
        }
    }
}