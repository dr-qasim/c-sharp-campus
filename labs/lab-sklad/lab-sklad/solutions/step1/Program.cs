// Решение шага 1. Скопируй поверх своего Program.cs, если нужно начать шаг 2 с рабочего кода.
using System.Globalization;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string[] lines =
        {
            "INV-001;Подшипник 6204;12;340.50;2026-09-14",
            "INV-002;Манжета 40x60x7;3;120.00;2026-11-02",
            "INV-003;Ремень А-1180;0;890.00;2026-05-21"
        };

        var report = new StringBuilder();

        foreach (string line in lines)
        {
            string[] parts = line.Split(';');

            string inv = parts[0].Trim();
            string name = parts[1].Trim();
            int qty = int.Parse(parts[2].Trim());
            decimal price = decimal.Parse(parts[3].Trim(), Culture);
            decimal total = qty * price;

            // Формат задаём явно: иначе на русской локали вместо точки будет запятая.
            string priceText = price.ToString("F2", Culture);
            string totalText = total.ToString("F2", Culture);

            report.AppendLine($"{inv} | {name} | {qty} × {priceText} = {totalText}");
        }

        Console.Write(report.ToString());
    }
}
