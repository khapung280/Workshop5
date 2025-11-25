
class Program
{
    static void Main(string[] args)
    {
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 120,
            Seats = 5
        };

        Motorcycle bike = new Motorcycle()
        {
            Brand = "Yamaha",
            Speed = 150,
            Type = "Sports"
        };

        // Car Output
        Console.WriteLine("---- Car Info ----");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Motorcycle Output
        Console.WriteLine("---- Motorcycle Info ----");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}
