namespace OopPrinciples.Polymorphism
{
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }
        public int NumberOfWeels { get; set; }
       public void Drive()
        {
            Console.WriteLine($"The car is driving.");
        }

    }
}