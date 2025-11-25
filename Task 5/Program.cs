using System.Reflection;

namespace OOPTask
{
    class Program
    {
        static void Main(string[] args)
        {
            Laptop laptop = new Laptop("Dell", 120000);
            Mobile mobile = new Mobile("Samsung", 80000);

            laptop.ShowInfo();
            mobile.ShowInfo();
        }
    }
}
