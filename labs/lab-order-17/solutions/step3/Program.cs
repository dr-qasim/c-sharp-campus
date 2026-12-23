using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var order = new WorkOrder(17, "EQ-001");

        Console.WriteLine($"Старт без бригады? {order.Start()}");
        Console.WriteLine(order.Describe());
        Console.WriteLine($"Назначение без имени? {order.Assign("   ")}");
        Console.WriteLine($"Назначение бригады? {order.Assign("Бригада №1")}");
        Console.WriteLine($"Старт после назначения? {order.Start()}");
        Console.WriteLine($"Повторный старт? {order.Start()}");
        Console.WriteLine(order.Describe());
    }
}
