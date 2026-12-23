using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var urgent = new EmergencyOrder(17, "EQ-001", "оборвался ремень");
        var planned = new PlannedOrder(18, "EQ-006", "TO-1");

        var orders = new List<WorkOrder> { urgent, planned };

        urgent.Assign("Бригада №1");
        urgent.Start();
        planned.Assign("Бригада №2");

        Console.WriteLine("08:10");
        PrintBoard(orders);

        urgent.Complete("Заменили ремень");
        urgent.Close();

        Console.WriteLine("09:15");
        PrintBoard(orders);
    }

    static void PrintBoard(List<WorkOrder> orders)
    {
        foreach (WorkOrder order in orders)
        {
            Console.WriteLine($"{order.Describe()} | {order.GetDetails()}");
        }
    }
}
