using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var urgent = new EmergencyOrder(17, "EQ-001", "оборвался ремень");
        var planned = new PlannedOrder(18, "EQ-006", "TO-1");

        urgent.Assign("Бригада №1");
        urgent.Start();

        Console.WriteLine(urgent.Describe());
        Console.WriteLine(urgent.GetDetails());
        Console.WriteLine(planned.Describe());
        Console.WriteLine(planned.GetDetails());
    }
}
