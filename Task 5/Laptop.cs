namespace OOPTask
{
    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price)
            : base(brand, price)
        { }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price}");
        }
    }
}
