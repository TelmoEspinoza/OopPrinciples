namespace OopPrinciples.Composition
{
    public class Car
    {

        private Engine engine = new Engine();
        private Wheels wheels = new Wheels();
        private Seats seats = new Seats();
        private Chassis chassis = new Chassis();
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