
public class Motorcycle : Vehicle
{
    public string Type { get; set; }   // example: "Sports", "Cruiser"

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Motorcycle Type: {Type}");
    }
}
