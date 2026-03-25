//Taken from https://www.youtube.com/watch?v=rylaiB2uH2A

// Encapsulation is the principle of hiding the internal details of an object and only exposing a public interface.
// In this example, the BankAccount class has a public field for the balance, which can be accessed and modified directly from outside the class. 
// This violates the principle of encapsulation, as it
/*
using OopPrinciples.Encapsulation;
BankAccount account = new BankAccount(100);
Console.WriteLine($"Initial Balance: {account.GetBalance()}");
account.Deposit(500); // Directly modifying the balance from outside the class
Console.WriteLine($"Balance after deposit: {account.GetBalance()}");
account.Withdraw(200); // Directly modifying the balance from outside the class
Console.WriteLine($"Balance after withdrawal: {account.GetBalance()}");
*/

//Abstraction is the principle of hiding the complex implementation details of an object and 
//only exposing a simplified interface to the user. 
// In this example, the EmailService class has a public method SendEmail() that provides a 
//simplified interface for sending an email. The internal details of how the email is sent 
//(connecting to the server, authenticating, etc.) are hidden from the user, allowing them to 
//focus on the high-level functionality of sending an email without worrying about the underlying 
//implementation.
/*
using OopPrinciples.Abstraction;
EmailService emailService = new EmailService();
emailService.SendEmail();
*/

// Inheritance is the principle of creating a new class that is based on an existing class, 
// inheriting its properties and behaviors.
/*
using OopPrinciples.Inheritance;
Car car = new Car
{
    Make = "Toyota",
    Model = "Camry",
    Year = 2020,
    NumberOfDoors = 4,
    NumberOfWeels = 4
};
Console.WriteLine($"Car: {car.Make} {car.Model} ({car.Year}) with {car.NumberOfDoors} doors and {car.NumberOfWeels} wheels.");
car.Start();
car.Drive();
car.Stop(); 
Bike bike = new Bike
{
    Make = "Giant",
    Model = "Escape 3",
    Year = 2021,
    HasCarrier = true
};
Console.WriteLine($"Bike: {bike.Make} {bike.Model} ({bike.Year}) with carrier: {bike.HasCarrier}");
bike.Start();
bike.Pedal();
bike.Stop();
*/
// Polymorphism is the principle of using a single interface to represent different types of objects.
//We are treating both Car and Plane as Vehicle objects, allowing us to call the Start() and Stop() methods on them without needing to know their specific types. This demonstrates polymorphism, as we can use a single interface (Vehicle) to represent different types of objects (Car and Plane) and call their respective methods without needing to know their specific implementations.
/*
using OopPrinciples.Polymorphism;
List<Vehicle> vehicles = new List<Vehicle>
{
    new Car { Make = "Toyota", Model = "Camry", Year = 2020, NumberOfDoors = 4, NumberOfWeels = 4 },
    new Plane { Make = "Boeing", Model = "737", Year = 2020, NumberOfEngines = 2, Wingspan = 117.5 },
    
};
foreach (var vehicle in vehicles)
{
    Console.WriteLine($"Vehicle: {vehicle.Make} {vehicle.Model} ({vehicle.Year})");
    vehicle.Start();
    if (vehicle is Car car)
    {
         Console.WriteLine($"Car: {vehicle.Make} {vehicle.Model} ({vehicle.Year}) with {car.NumberOfDoors} doors and {car.NumberOfWeels} wheels.");
        car.Drive();
    }
    else if (vehicle is Plane plane)
    {
        Console.WriteLine($"Plane: {vehicle.Make} {vehicle.Model} ({vehicle.Year}) with {plane.NumberOfEngines} engines and {plane.Wingspan} wingspan.");
        plane.Fly();
    }
    vehicle.Stop();
}
*/
// Coupling is the degree of interdependence between software modules.
// In this example, the Order class WAS tightly coupled to the SendEmail class because
// it directly created an instance of SendEmail within the PlaceOrder() method. This means that 
// if we wanted to change the way notifications are sent (e.g., switch to SMS or push notifications),
// we would have to modify the Order class, which violates the principle of low coupling.
// By introducing the INotificationService interface and injecting it into the Order class, 
// we have decoupled the Order class from the specific implementation of the notification service. 
// Now, we can easily switch to a different notification service (e.g., SendSMS) without modifying 
// the Order class, as long as the new service implements the INotificationService interface. 
// This promotes flexibility and maintainability in our code. 
/*
using OopPrinciples._5Coupling;

var Order = new Order(345, "Laptop", 2, 1000m, new SendEmail());
Order.PlaceOrder();
var Order2 = new Order(346, "Smartphone", 1, 500m, new SendMsm());
Order2.PlaceOrder(); 
*/

// Composition is the principle of building complex objects by combining simpler objects.
// In this example, the Car class is composed of several components: Engine, Wheels, Seats
// and Chassis. Each of these components has its own functionality, and the Car class uses them to
// provide a higher-level interface for starting and stopping the car. This demonstrates composition,
// as the Car class is built by combining simpler objects (Engine, Wheels, Seats, and Chassis) to create a 
// more complex object (Car) that provides specific functionality (starting and stopping)
/*
using OopPrinciples.Composition;
Car car = new Car();
car.StartCar();
car.StopCar();
*/
