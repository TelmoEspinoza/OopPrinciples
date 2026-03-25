namespace OopPrinciples.Inheritance
{
    public class Bike : Vehicle
    {
        public bool HasCarrier { get; set; }
        public void Pedal()
        {
            Console.WriteLine($"The bike is pedaling.");
        }
    }
}