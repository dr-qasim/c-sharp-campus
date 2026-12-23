using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var master = new WorkOrder(17, "EQ-001");
        var crew = master;

        crew.Status = "В работе";

        Console.WriteLine($"Мастер видит    {master.Describe()}");
        Console.WriteLine($"Бригада видит   {crew.Describe()}");
        Console.WriteLine($"Один объект? {ReferenceEquals(master, crew)}");
    }
}
