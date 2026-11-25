// Решение шага 3. Скопируй поверх своего Program.cs, если нужно начать шаг 4 с рабочего кода.
using System.Globalization;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly DateTime ReportDate = new DateTime(2026, 11, 24);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string[] lines =
        {
            "INV-001;Подшипник 6204;12;340.50;2026-09-14",
            "INV-002;Манжета 40x60x7;3;120.00;2026-11-02",
            "INV-003;Ремень А-1180;0;890.00;2026-05-21"
        };

        // Длинный тип приходится писать дважды — классов у нас пока нет.
        // В модуле 3 всё это станет одним словом Position.
        var positions = new List<(string inv, string name, int qty, decimal price, int idle)>();
        var byInv = new Dictionary<string, (string inv, string name, int qty, decimal price, int idle)>();

        // Первый проход: разбираем строки и складываем позиции.
        foreach (string line in lines)
        {
            string[] parts = line.Split(';');

            string inv = parts[0].Trim();
            string name = parts[1].Trim();
            int qty = int.Parse(parts[2].Trim());
            decimal price = decimal.Parse(parts[3].Trim(), Culture);
            DateTime issued = DateTime.Parse(parts[4].Trim(), Culture);
            int idle = (ReportDate - issued).Days;

            // Имена полей кортежа C# возьмёт из имён переменных.
            var position = (inv, name, qty, price, idle);

            positions.Add(position);
            byInv.Add(inv, position);
        }

        // Второй проход: собираем отчёт и копим итог.
        var report = new StringBuilder();
        decimal grandTotal = 0;

        foreach (var p in positions)
        {
            decimal total = p.qty * p.price;
            grandTotal += total;

            string priceText = p.price.ToString("F2", Culture);
            string totalText = total.ToString("F2", Culture);

            string mark = "";

            if (p.idle > 90)
            {
                mark = " | залежалась";
            }

            report.AppendLine(
                $"{p.inv} | {p.name} | {p.qty} × {priceText} = {totalText} | без выдачи {p.idle} дн.{mark}");
        }

        string grandText = grandTotal.ToString("F2", Culture);

        report.AppendLine();
        report.AppendLine($"Позиций: {positions.Count}, сумма остатка: {grandText}");

        // Поиск по ключу — без цикла, сразу.
        var found = byInv["INV-002"];
        report.AppendLine($"Поиск INV-002: {found.name}, {found.qty} шт");

        Console.Write(report.ToString());
    }
}
