namespace OopPrinciples._5Coupling
{
    public class Order(int Id, string ProductName, int Quantity, decimal Price, INotificationService notificationService)
    {
        public int Id { get; set; } = Id;
        public string ProductName { get; set; } = ProductName;
        public int Quantity { get; set; } = Quantity;
        public decimal Price { get; set; } = Price;

        public decimal GetTotalPrice()
        {
            return Quantity * Price;
        }
        private readonly INotificationService _notificationService = notificationService;

        public void PlaceOrder()
        {
            // Logic to place the order
            Console.WriteLine($"Order placed for {Quantity} {ProductName}(s) at ${Price} each. Total: ${GetTotalPrice()}");
            _notificationService.SendNotification($"Order placed for {Quantity} {ProductName}(s) at ${Price} each. Total: ${GetTotalPrice()}");
        }
    }
}