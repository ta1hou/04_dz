using System;

public interface IVehicle
{
    void Drive();
    void Refuel();
}

public class Car : IVehicle
{
    public string Brand { get; }
    public string Model { get; }
    public string FuelType { get; }

    public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public void Drive()
    {
        Console.WriteLine($"Автомобиль {Brand} {Model} едет...");
    }

    public void Refuel()
    {
        Console.WriteLine($"Автомобиль {Brand} заправлен топливом: {FuelType}");
    }
}

public class Motorcycle : IVehicle
{
    public string Type { get; }
    public int EngineVolume { get; }

    public Motorcycle(string type, int engineVolume)
    {
        Type = type;
        EngineVolume = engineVolume;
    }

    public void Drive()
    {
        Console.WriteLine($"Мотоцикл ({Type}, {EngineVolume}cc) мчится...");
    }

    public void Refuel()
    {
        Console.WriteLine($"Мотоцикл заправлен бензином.");
    }
}

public class Truck : IVehicle
{
    public int Capacity { get; }
    public int Axles { get; }

    public Truck(int capacity, int axles)
    {
        Capacity = capacity;
        Axles = axles;
    }

    public void Drive()
    {
        Console.WriteLine($"Грузовик с грузоподъемностью {Capacity} кг и {Axles} осями движется...");
    }

    public void Refuel()
    {
        Console.WriteLine($"Грузовик заправлен дизельным топливом.");
    }
}

public class Bus : IVehicle
{
    public int Seats { get; }
    public string Route { get; }

    public Bus(int seats, string route)
    {
        Seats = seats;
        Route = route;
    }

    public void Drive()
    {
        Console.WriteLine($"Автобус на маршруте {Route} с {Seats} местами едет...");
    }

    public void Refuel()
    {
        Console.WriteLine("Автобус заправлен газом.");
    }
}

public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

public class CarFactory : VehicleFactory
{
    private string brand;
    private string model;
    private string fuelType;

    public CarFactory(string brand, string model, string fuelType)
    {
        this.brand = brand;
        this.model = model;
        this.fuelType = fuelType;
    }

    public override IVehicle CreateVehicle()
    {
        return new Car(brand, model, fuelType);
    }
}

public class MotorcycleFactory : VehicleFactory
{
    private string type;
    private int engineVolume;

    public MotorcycleFactory(string type, int engineVolume)
    {
        this.type = type;
        this.engineVolume = engineVolume;
    }

    public override IVehicle CreateVehicle()
    {
        return new Motorcycle(type, engineVolume);
    }
}

public class TruckFactory : VehicleFactory
{
    private int capacity;
    private int axles;

    public TruckFactory(int capacity, int axles)
    {
        this.capacity = capacity;
        this.axles = axles;
    }

    public override IVehicle CreateVehicle()
    {
        return new Truck(capacity, axles);
    }
}

public class BusFactory : VehicleFactory
{
    private int seats;
    private string route;

    public BusFactory(int seats, string route)
    {
        this.seats = seats;
        this.route = route;
    }

    public override IVehicle CreateVehicle()
    {
        return new Bus(seats, route);
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Выберите транспорт: 1 - Авто, 2 - Мото, 3 - Грузовик, 4 - Автобус");
        string choice = Console.ReadLine();

        VehicleFactory factory = null;

        switch (choice)
        {
            case "1":
                Console.Write("Введите марку: ");
                string brand = Console.ReadLine();
                Console.Write("Введите модель: ");
                string model = Console.ReadLine();
                Console.Write("Введите тип топлива: ");
                string fuel = Console.ReadLine();
                factory = new CarFactory(brand, model, fuel);
                break;

            case "2":
                Console.Write("Введите тип мотоцикла (спортивный/туристический): ");
                string type = Console.ReadLine();
                Console.Write("Введите объем двигателя (cc): ");
                int engine = int.Parse(Console.ReadLine());
                factory = new MotorcycleFactory(type, engine);
                break;

            case "3":
                Console.Write("Введите грузоподъемность (кг): ");
                int capacity = int.Parse(Console.ReadLine());
                Console.Write("Введите количество осей: ");
                int axles = int.Parse(Console.ReadLine());
                factory = new TruckFactory(capacity, axles);
                break;

            case "4":
                Console.Write("Введите количество мест: ");
                int seats = int.Parse(Console.ReadLine());
                Console.Write("Введите маршрут: ");
                string route = Console.ReadLine();
                factory = new BusFactory(seats, route);
                break;

            default:
                Console.WriteLine("Неверный выбор!");
                return;
        }

        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
}
