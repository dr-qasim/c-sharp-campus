// Решение шага 5 — итоговое состояние работы.
// Это же состояние служит стартом мини-проекта «Склад» на занятии 12.
using System.Diagnostics;
using System.Globalization;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly DateTime ReportDate = new DateTime(2026, 11, 24);

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string dataPath = Path.Combine(AppContext.BaseDirectory, "sklad.csv");
        string reportPath = Path.Combine(AppContext.BaseDirectory, "report.csv");
        string bigPath = Path.Combine(AppContext.BaseDirectory, "sklad-big.csv");

        await MeasureAsync(bigPath);

        string[] lines = await File.ReadAllLinesAsync(dataPath);

        var positions = new List<(string inv, string name, int qty, decimal price, DateTime? issued)>();
        var byInv = new Dictionary<string, (string inv, string name, int qty, decimal price, DateTime? issued)>();
        var skipped = new List<string>();

        for (int i = 1; i < lines.Length; i++)
        {
            int lineNo = i + 1;

            string[] parts = lines[i].Split(';');

            if (parts.Length < 5)
            {
                skipped.Add($"  строка {lineNo}: мало полей");
                continue;
            }

            string inv = parts[0].Trim();
            string name = parts[1].Trim();
            string qtyRaw = parts[2].Trim();
            string priceRaw = parts[3].Trim();
            string dateRaw = parts[4].Trim();

            if (!int.TryParse(qtyRaw, NumberStyles.Integer, Culture, out int qty))
            {
                skipped.Add($"  строка {lineNo}: {inv} — количество не разобрано");
                continue;
            }

            if (priceRaw.Length == 0)
            {
                skipped.Add($"  строка {lineNo}: {inv} — нет цены");
                continue;
            }

            if (!decimal.TryParse(priceRaw, NumberStyles.AllowDecimalPoint, Culture, out decimal price))
            {
                skipped.Add($"  строка {lineNo}: {inv} — цена не разобрана");
                continue;
            }

            DateTime? issued = null;

            if (dateRaw.Length > 0)
            {
                if (!DateTime.TryParseExact(dateRaw, "yyyy-MM-dd", Culture,
                                            DateTimeStyles.None, out DateTime parsed))
                {
                    skipped.Add($"  строка {lineNo}: {inv} — дата не разобрана");
                    continue;
                }

                issued = parsed;
            }

            if (byInv.ContainsKey(inv))
            {
                skipped.Add($"  строка {lineNo}: {inv} — дубликат инвентарного номера");
                continue;
            }

            var position = (inv, name, qty, price, issued);

            positions.Add(position);
            byInv.Add(inv, position);
        }

        var report = new StringBuilder();

        var csv = new StringBuilder();
        csv.AppendLine("inv;name;qty;price;total;idle_days");

        decimal grandTotal = 0;

        foreach (var p in positions)
        {
            decimal total = p.qty * p.price;
            grandTotal += total;

            string priceText = p.price.ToString("F2", Culture);
            string totalText = total.ToString("F2", Culture);

            string idleText = "не выдавалась";
            string idleCsv = "";
            string mark = "";

            if (p.issued != null)
            {
                int idle = (ReportDate - p.issued.Value).Days;

                idleText = $"без выдачи {idle} дн.";
                idleCsv = idle.ToString(Culture);

                if (idle > 90)
                {
                    mark = " | залежалась";
                }
            }

            report.AppendLine(
                $"{p.inv} | {p.name} | {p.qty} × {priceText} = {totalText} | {idleText}{mark}");

            csv.AppendLine($"{p.inv};{p.name};{p.qty};{priceText};{totalText};{idleCsv}");
        }

        string grandText = grandTotal.ToString("F2", Culture);

        report.AppendLine();
        report.AppendLine($"Позиций: {positions.Count}, сумма остатка: {grandText}");

        if (skipped.Count > 0)
        {
            report.AppendLine();
            report.AppendLine($"Пропущено {skipped.Count}:");

            foreach (string s in skipped)
            {
                report.AppendLine(s);
            }
        }

        Console.Write(report.ToString());

        await File.WriteAllTextAsync(reportPath, csv.ToString(), Encoding.UTF8);

        Console.WriteLine();
        Console.WriteLine("report.csv записан");
    }

    // Генерирует большой файл (один раз) и сравнивает синхронное чтение с асинхронным.
    static async Task MeasureAsync(string bigPath)
    {
        if (!File.Exists(bigPath))
        {
            var gen = new StringBuilder();
            gen.AppendLine("inv;name;qty;price;last_issued");

            for (int i = 1; i <= 200_000; i++)
            {
                gen.AppendLine($"INV-{i:D6};Деталь {i};{i % 50};{(i % 900) + 10}.00;2026-06-01");
            }

            await File.WriteAllTextAsync(bigPath, gen.ToString(), Encoding.UTF8);
            Console.WriteLine("Сгенерирован sklad-big.csv: 200000 строк");
        }

        var sw = Stopwatch.StartNew();
        string[] syncLines = File.ReadAllLines(bigPath);
        long syncMs = sw.ElapsedMilliseconds;

        sw.Restart();
        string[] asyncLines = await File.ReadAllLinesAsync(bigPath);
        long asyncMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Синхронно:   {syncLines.Length - 1} строк за {syncMs} мс");
        Console.WriteLine($"Асинхронно:  {asyncLines.Length - 1} строк за {asyncMs} мс");
        Console.WriteLine();

        // Если разница в разы — это кэш ОС, а не async.
        // Поменяй замеры местами и проверь: картина должна перевернуться.
    }
}
