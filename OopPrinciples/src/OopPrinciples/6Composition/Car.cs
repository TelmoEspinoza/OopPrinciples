namespace OopPrinciples.Composition
{
    public class Car
    {

        private readonly Engine engine = new();
        private readonly Wheels wheels = new();
        private readonly Seats seats = new();
        private readonly Chassis chassis = new();
        public void StartCar()
        {
            engine.Start();
            wheels.Rotate();
            seats.Adjust();
            chassis.Support();
            Console.WriteLine("Car is starting.");
        }

        public void StopCar()
        {
            engine.Stop();
            Console.WriteLine("Car is stopping.");
        }
    }
}