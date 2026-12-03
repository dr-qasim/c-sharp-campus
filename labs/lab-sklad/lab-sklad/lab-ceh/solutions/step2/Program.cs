// Решение шага 2.
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var machines = new List<Machine>
        {
            new Machine("Насос Н-1", 10),
            new Machine("Конвейер К-2", 12),
            new Machine("Пресс П-3", 15)
        };

        int days = 14;
        int downtimeHours = 0;

        for (int day = 1; day <= days; day++)
        {
            var states = new List<string>();

            foreach (Machine machine in machines)
            {
                string state;

                if (machine.Status == MachineStatus.Broken)
                {
                    // Сломан с прошлого дня: сегодня весь день ремонт.
                    machine.Repair();
                    downtimeHours += 8;
                    state = "ремонт";
                }
                else
                {
                    machine.Work();

                    if (machine.Status == MachineStatus.Broken)
                    {
                        state = "ОТКАЗ";
                    }
                    else
                    {
                        state = $"{machine.Wear}%";
                    }
                }

                states.Add($"{machine.Name} {state}");
            }

            Console.WriteLine($"День {day}: {string.Join(" | ", states)}");
        }

        Console.WriteLine();
        Console.WriteLine($"Простой за {days} дн.: {downtimeHours} ч");
    }
}
