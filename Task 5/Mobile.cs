namespace OOPTask
{
    public class Mobile : ElectronicDevice
    {
        public Mobile(string brand, double price)
            : base(brand, price)
        { }

        public override void ShowInfo()
        {
            Console.WriteLine($"Mobile Brand: {Brand}, Price: {Price}");
        }
    }
}
