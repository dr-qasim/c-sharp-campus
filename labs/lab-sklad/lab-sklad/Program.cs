using System.Globalization;
using System.Text;

class Program
{
    // Правила разбора чисел и дат, одни и те же на любой машине.
    // Зачем это нужно — узнаешь на шаге 1, когда сломаешь нарочно.
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    static void Main()
    {
        // Чтобы русские буквы в консоли не превратились в кракозябры.
        Console.OutputEncoding = Encoding.UTF8;

        // Данные склада. На шаге 4 ты заменишь этот массив чтением sklad.csv.
        // Порядок полей: номер; наименование; количество; цена; дата последней выдачи
        string[] lines =
        {
            "INV-001;Подшипник 6204;12;340.50;2026-09-14",
            "INV-002;Манжета 40x60x7;3;120.00;2026-11-02",
            "INV-003;Ремень А-1180;0;890.00;2026-05-21"
        };

        var report = new StringBuilder();

        foreach (string line in lines)
        {
            // ШАГ 1: твой код здесь.
            // Разбери line на части, посчитай сумму и добавь строку в report.
        }

        Console.Write(report.ToString());
    }
}
