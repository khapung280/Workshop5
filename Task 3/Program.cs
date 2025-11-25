using System.Reflection;

class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        p.Print("Hello OOP");
        p.Print(100);
        p.Print("Repeated Message", 3);
    }
}
