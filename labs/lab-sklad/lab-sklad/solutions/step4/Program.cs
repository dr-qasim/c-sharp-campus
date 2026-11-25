// Решение шага 4. Скопируй поверх своего Program.cs, если нужно начать шаг 5 с рабочего кода.
using System.Globalization;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly DateTime ReportDate = new DateTime(2026, 11, 24);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string dataPath = Path.Combine(AppContext.BaseDirectory, "sklad.csv");
        string reportPath = Path.Combine(AppContext.BaseDirectory, "report.csv");

        string[] lines = File.ReadAllLines(dataPath);

        var positions = new List<(string inv, string name, int qty, decimal price, DateTime? issued)>();
        var byInv = new Dictionary<string, (string inv, string name, int qty, decimal price, DateTime? issued)>();
        var skipped = new List<string>();

        // Начинаем с 1: нулевая строка — заголовок файла.
        for (int i = 1; i < lines.Length; i++)
        {
            int lineNo = i + 1;   // в файле строки нумеруются с единицы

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

            // Пустое поле и нечитаемое значение — разные беды, и сообщения разные.
            if (priceRaw.Length == 0)
            {
                skipped.Add($"  строка {lineNo}: {inv} — нет цены");
                continue;
            }

            // AllowDecimalPoint и ничего больше. С AllowThousands строка "560,00"
            // молча прочиталась бы как 56000 — это четвёртая мина файла.
            if (!decimal.TryParse(priceRaw, NumberStyles.AllowDecimalPoint, Culture, out decimal price))
            {
                skipped.Add($"  строка {lineNo}: {inv} — цена не разобрана");
                continue;
            }

            // Пустая дата — не ошибка: деталь ни разу не выдавали.
            DateTime? issued = null;

            if (dateRaw.Length > 0)
            {
                // Exact, а не TryParse: формат известен, угадывать нечего.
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

        File.WriteAllText(reportPath, csv.ToString(), Encoding.UTF8);

        Console.WriteLine();
        Console.WriteLine("report.csv записан");
    }
}
