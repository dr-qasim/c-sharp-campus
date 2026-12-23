using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var order = new WorkOrder(17, "EQ-001");
        var crew = order;

        Console.WriteLine($"Закрыть сразу? {order.Close()}");
        order.Assign("Бригада №1");
        crew.Start();
        Console.WriteLine($"Сдать пустой отчёт? {crew.Complete("   ")}");
        Console.WriteLine(order.Describe());
        Console.WriteLine($"Сдать отчёт? {crew.Complete("Заменили ремень")}");
        Console.WriteLine(order.Describe());
        Console.WriteLine($"Мастер принял работу? {order.Close()}");
        Console.WriteLine($"Закрыть повторно? {order.Close()}");
        Console.WriteLine(order.Describe());
        Console.WriteLine($"Отчёт бригады — {order.Report}");
    }
}
