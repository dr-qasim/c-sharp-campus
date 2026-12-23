using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var order = new WorkOrder(17, "EQ-001");
        Console.WriteLine($"№{order.Number} | {order.EquipmentCode} | {order.Status}");
    }
}
