// Abstract base class for all vehicles (Abstraction + Inheritance)
public abstract class Vehicle
{
    public string Brand { get; set; }
    public int Year { get; set; }

    // Abstract method must be implemented by subclasses (Abstraction)
    public abstract void Start();

    // Concrete method shared by all vehicles (Inheritance of common behavior)
    public void Stop()
    {
        Console.WriteLine($"{Brand} is coming to a stop.");
    }
}

// Interface defining drivable behavior (Interface)
public interface IDrivable
{
    void Drive();
}

// Interface defining flyable behavior (Interface)
public interface IFlyable
{
    void Fly();
}

// Car inherits from Vehicle and implements IDrivable (Inheritance + Interface implementation)
public class Car : Vehicle, IDrivable
{
    public int NumOfDoors { get; set; }

    // Car provides its own implementation of Start (Polymorphism through override)
    public override void Start()
    {
        Console.WriteLine($"{Brand} engine starts with a smooth purr.");
    }

    // Car-specific behavior (Interface implementation)
    public void Drive()
    {
        Console.WriteLine($"{Brand} is cruising down the highway with ease.");
    }
}

// Airplane inherits from Vehicle and implements both IDrivable and IFlyable (Inheritance + Multiple Interfaces)
public class Airplane : Vehicle, IDrivable, IFlyable
{
    // Airplane provides its own implementation of Start (Polymorphism through override)
    public override void Start()
    {
        Console.WriteLine($"{Brand} engines roar to life, ready for takeoff.");
    }

    // Airplane-specific behavior (Interface implementation)
    public void Drive()
    {
        Console.WriteLine($"{Brand} is taxiing along the runway.");
    }

    // Airplane-specific behavior (Interface implementation)
    public void Fly()
    {
        Console.WriteLine($"{Brand} soars gracefully into the sky.");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Demonstrates polymorphism: different Vehicle types (Car, Airplane) share a common interface
        var vehicles = new List<Vehicle>
        {
            new Car { Brand = "Toyota", Year = 2010, NumOfDoors = 4 },
            new Airplane { Brand = "Boeing", Year = 2018 }
        };

        foreach (var vehicle in vehicles)
        {
            vehicle.Start();  // Calls the appropriate override (Polymorphism)
            vehicle.Stop();   // Shared behavior from base class
            Console.WriteLine();
        }

        // Demonstrates interface-based polymorphism (IDrivable)
        var drivables = new List<IDrivable>
        {
            new Car { Brand = "Honda", Year = 2022, NumOfDoors = 2 },
            new Airplane { Brand = "Airbus", Year = 2019 }
        };

        foreach (var drivable in drivables)
        {
            drivable.Drive();  // Each type provides its own Drive implementation
        }
        Console.WriteLine();

        // Demonstrates interface-based polymorphism (IFlyable)
        var flyables = new List<IFlyable>
        {
            new Airplane { Brand = "Cessna", Year = 2021 }
        };

        foreach (var flyable in flyables)
        {
            flyable.Fly();  // Only airplanes implement Fly
        }
    }
}
