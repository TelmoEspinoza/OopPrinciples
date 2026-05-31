namespace OopPrinciples.Inheritance
{
    public class Vehicle
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }

        public void Start()
        {
            Console.WriteLine("Vehicle is starting...");
        }

        public void Stop()
        {
            Console.WriteLine("Vehicle is stopping...\r\n");
        }
    }
}