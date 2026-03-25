namespace OopPrinciples.Polymorphism
{
    public class Plane : Vehicle
    {
        public int NumberOfEngines { get; set; }
        public double Wingspan { get; set; }
       public void Fly()
        {
            Console.WriteLine($"The plane is flying.");
        }
    }
}