// Решение шага 5.
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        RunMonth(new RepairOnFailure());
        Console.WriteLine();
        RunMonth(new ScheduledMaintenance(7));
    }

    // Один и тот же цех, одни и те же станки — меняется только стратегия.
    static void RunMonth(IMaintenanceStrategy strategy)
    {
        var workshop = new Workshop(CreateMachines(), strategy);
        workshop.Run(30);
        workshop.PrintSummary();
    }

    // Каждый прогон получает НОВЫЕ станки. Если отдать обоим прогонам один и тот же
    // список, вторая стратегия начнёт месяц на станках, изношенных первой.
    static List<Machine> CreateMachines()
    {
        return new List<Machine>
        {
            new Pump("Насос Н-1"),
            new Conveyor("Конвейер К-2"),
            new Press("Пресс П-3"),
            new Robot("Робот Р-4")
        };
    }
}
