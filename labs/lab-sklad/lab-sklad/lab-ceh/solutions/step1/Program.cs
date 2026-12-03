// Решение шага 1.
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Три объекта по одному бланку — три заполненные карточки.
        var machines = new List<Machine>
        {
            new Machine("Насос Н-1", 10),
            new Machine("Конвейер К-2", 12),
            new Machine("Пресс П-3", 15)
        };

        for (int day = 1; day <= 7; day++)
        {
            var states = new List<string>();

            foreach (Machine machine in machines)
            {
                machine.Work();
                states.Add($"{machine.Name} {machine.Wear}%");
            }

            Console.WriteLine($"День {day}: {string.Join(" | ", states)}");
        }
    }
}
