using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var first = new WorkOrder(17, "EQ-001");
        var second = new WorkOrder(18, "EQ-006");

        Console.WriteLine(first.Describe());
        Console.WriteLine(second.Describe());
    }
}
