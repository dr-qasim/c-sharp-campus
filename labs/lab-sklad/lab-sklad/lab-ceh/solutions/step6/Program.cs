// Решение шага 6 — итоговое состояние работы.
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        RunMonth(new RepairOnFailure());
        Console.WriteLine();
        RunMonth(new ScheduledMaintenance(7));
        Console.WriteLine();

        CheckProtection();
    }

    static void RunMonth(IMaintenanceStrategy strategy)
    {
        var workshop = new Workshop(CreateMachines(), strategy);
        workshop.Run(30);
        workshop.PrintSummary();

        Console.WriteLine($"Событий в журнале:  {workshop.EventCount}");

        // Отказа могло и не быть — компилятор заставляет это проверить.
        MachineEvent? lastFailure = workshop.FindLastFailure("Пресс П-3");

        if (lastFailure == null)
        {
            Console.WriteLine("Последний отказ пресса: не было");
        }
        else
        {
            Console.WriteLine($"Последний отказ пресса: день {lastFailure.Day}");
        }
    }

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

    // Доводим насос до отказа и пробуем сделать ему плановое ТО.
    static void CheckProtection()
    {
        var pump = new Pump("Насос Т-0");

        for (int i = 0; i < 10; i++)
        {
            pump.Work();
        }

        try
        {
            pump.Maintain();
        }
        catch (MachineBrokenException ex)
        {
            Console.WriteLine($"Проверка защиты: {ex.Message}");
        }
    }
}
