# Шаг 5. Ремонтировать или обслуживать?

[← шаг 4](step4.md) · [шаг 6 →](step6.md)

**Занятие 17 · на шаг есть 25 минут · не идёт — бери `solutions/step5`**
**Начинать с:** `solutions/step4`, если свой шаг 4 не доделал

## Задача

Тот самый спор из начала работы. Директор: «Чиним, когда сломается, — зачем платить
за ТО исправному станку?». Механик: «Плановое ТО раз в неделю обойдётся дешевле».

Цены на заводе такие:

| Что | Стоимость | Простой станка |
| --- | --- | --- |
| аварийный ремонт | 40 тыс. руб. | 8 ч — вся смена |
| плановое ТО | 8 тыс. руб. | 2 ч, остаток смены станок работает |
| час простоя | 5 тыс. руб. потерь | — |

Нужно прогнать цех на 30 дней по обоим подходам и сравнить. Причём цех должен
уметь работать с **любым** подходом к обслуживанию — и с теми, что придумают
завтра.

## Что для этого есть в C#

**Интерфейс** — это договор. Он говорит, *что* класс умеет, но не говорит *как*:

```csharp
public interface IMaintenanceStrategy
{
    string Name { get; }

    bool ShouldMaintain(Machine machine, int day);
}
```

«Стратегия обслуживания — это всё, у чего есть название и что умеет ответить:
делать ли этому станку ТО в этот день». Имена интерфейсов в C# принято начинать
с буквы `I`.

Класс подписывает договор так же, как наследуется, — через двоеточие:

```csharp
public class RepairOnFailure : IMaintenanceStrategy
{
    public string Name => "Ремонт по отказу";

    public bool ShouldMaintain(Machine machine, int day)
    {
        return false;
    }
}
```

`=> "Ремонт по отказу"` — короткая запись свойства, которое только возвращает значение.

**Внедрение зависимостей** — цех получает стратегию снаружи, через конструктор, а не
создаёт её сам:

```csharp
var workshop = new Workshop(machines, new RepairOnFailure());
```

Цех зависит от стратегии, но не знает, какая она. Ему её «внедряют» при создании.
Поэтому стратегии меняются в одной строке, а цех остаётся прежним.

## Задание

1. В `Machine` добавь метод `Maintain()` — плановое ТО, обнуляет износ.
2. Создай `IMaintenanceStrategy.cs` — интерфейс выше.
3. Создай `RepairOnFailure.cs` — класс выше.
4. Создай `ScheduledMaintenance.cs` — ТО всем станкам раз в N дней. Конструктор и
   название даны, метод `ShouldMaintain` напиши сам: ТО нужно, если номер дня делится
   на интервал без остатка.

```csharp
public class ScheduledMaintenance : IMaintenanceStrategy
{
    private readonly int everyDays;

    public ScheduledMaintenance(int everyDays)
    {
        if (everyDays <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(everyDays), "Интервал ТО должен быть больше нуля");
        }

        this.everyDays = everyDays;
    }

    public string Name => $"Плановое ТО каждые {everyDays} дн.";

    public bool ShouldMaintain(Machine machine, int day)
    {
        // твой код: одна строка
    }
}
```

Остаток от деления — оператор `%`: `14 % 7` равно 0, `15 % 7` равно 1.

5. Замени `Workshop.cs` целиком. Цех теперь получает стратегию, ведёт учёт затрат и
   больше не печатает каждый день — за месяц журнал вышел бы на тридцать строк.

```csharp
public class Workshop
{
    private const int RepairHours = 8;
    private const int MaintenanceHours = 2;
    private const int RepairCost = 40;          // тыс. руб. за аварийный ремонт
    private const int MaintenanceCost = 8;      // тыс. руб. за плановое ТО
    private const int DowntimeCostPerHour = 5;  // тыс. руб. потерь за час простоя

    private readonly List<Machine> machines;
    private readonly IMaintenanceStrategy strategy;

    private int repairs;
    private int maintenances;
    private int downtimeHours;

    public Workshop(List<Machine> machines, IMaintenanceStrategy strategy)
    {
        this.machines = machines;
        this.strategy = strategy;
    }

    public void Run(int days)
    {
        for (int day = 1; day <= days; day++)
        {
            foreach (Machine machine in machines)
            {
                if (machine.Status == MachineStatus.Broken)
                {
                    machine.Repair();
                    repairs++;
                    downtimeHours += RepairHours;
                }
                else if (strategy.ShouldMaintain(machine, day))
                {
                    machine.Maintain();
                    maintenances++;
                    downtimeHours += MaintenanceHours;
                    machine.Work();
                }
                else
                {
                    machine.Work();
                }
            }
        }
    }

    public void PrintSummary()
    {
        int repairCostTotal = repairs * RepairCost;
        int maintenanceCostTotal = maintenances * MaintenanceCost;
        int downtimeCostTotal = downtimeHours * DowntimeCostPerHour;
        int total = repairCostTotal + maintenanceCostTotal + downtimeCostTotal;

        Console.WriteLine($"=== {strategy.Name} ===");
        Console.WriteLine($"Аварийных ремонтов: {repairs}");
        Console.WriteLine($"Плановых ТО:        {maintenances}");
        Console.WriteLine($"Простой:            {downtimeHours} ч");
        Console.WriteLine($"Ремонты:            {repairCostTotal} тыс. руб.");
        Console.WriteLine($"ТО:                 {maintenanceCostTotal} тыс. руб.");
        Console.WriteLine($"Потери от простоя:  {downtimeCostTotal} тыс. руб.");
        Console.WriteLine($"ИТОГО:              {total} тыс. руб.");
    }
}
```

`const` — константа: значение задано раз и навсегда. Все цены собраны в начале
класса, чтобы их было видно и легко поменять.

Посмотри на `Run`: цех спрашивает стратегию `strategy.ShouldMaintain(...)` и не знает,
кто ему отвечает. Это тот же полиморфизм, что на шаге 4, только через интерфейс.

6. Замени `Program.cs` на два прогона месяца:

```csharp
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

    static void RunMonth(IMaintenanceStrategy strategy)
    {
        var workshop = new Workshop(CreateMachines(), strategy);
        workshop.Run(30);
        workshop.PrintSummary();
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
}
```

Метод `RunMonth` принимает `IMaintenanceStrategy` — любую стратегию, какую ни передай.

## Должно получиться

```
=== Ремонт по отказу ===
Аварийных ремонтов: 8
Плановых ТО:        0
Простой:            64 ч
Ремонты:            320 тыс. руб.
ТО:                 0 тыс. руб.
Потери от простоя:  320 тыс. руб.
ИТОГО:              640 тыс. руб.

=== Плановое ТО каждые 7 дн. ===
Аварийных ремонтов: 0
Плановых ТО:        16
Простой:            32 ч
Ремонты:            0 тыс. руб.
ТО:                 128 тыс. руб.
Потери от простоя:  160 тыс. руб.
ИТОГО:              288 тыс. руб.
```

Спор решён: плановое ТО обходится вдвое с лишним дешевле. И заметь, откуда берётся
разница: на самих ремонтах директор потерял бы 320 тыс., но ещё столько же — на
простое. Остановившийся станок стоит денег, даже когда его никто не чинит.

## Сломай сам — 3 минуты

Помнишь, на шаге 1 две переменные указывали на один станок? Вот где это бьёт.

Временно замени содержимое `Main` после строки с кодировкой на такой код — один
список станков на оба прогона:

```csharp
var machines = CreateMachines();

var first = new Workshop(machines, new RepairOnFailure());
first.Run(30);

var second = new Workshop(machines, new ScheduledMaintenance(7));
second.Run(30);
second.PrintSummary();
```

У второй стратегии получится `ИТОГО: 368 тыс. руб.` вместо 288. Плановое ТО будто
бы подорожало.

Причина: оба цеха получили ссылки на **одни и те же** станки. Второй цех начал месяц
не с новыми станками, а с теми, что первый цех месяц гонял до отказа. Поэтому
`CreateMachines()` и вызывается для каждого прогона заново.

Ошибка неприятна тем, что программа не падает и выдаёт правдоподобное число. Верни
`Main` как было.

## Если не сходится

| Что видишь | В чём дело |
| --- | --- |
| `CS0535: 'RepairOnFailure' does not implement interface member 'IMaintenanceStrategy.ShouldMaintain(Machine, int)'` | класс подписал договор, но не выполнил: нет метода или опечатка в его сигнатуре |
| `CS0144: Cannot create an instance of the abstract type or interface 'IMaintenanceStrategy'` | написал `new IMaintenanceStrategy()`. Создавать можно только класс, который реализует интерфейс |
| `CS0161: not all code paths return a value` | в `ShouldMaintain` нет `return` |
| `ArgumentOutOfRangeException` на запуске | создаёшь `ScheduledMaintenance(0)` или с отрицательным числом |
| у ТО каждые 7 дней итог 368, а не 288 | оба прогона работают на одном списке станков, смотри «Сломай сам» |
| плановых ТО не 16 | проверь условие в `ShouldMaintain`: нужно `day % everyDays == 0` |

## Вопрос на понимание

Механик придумал третью стратегию. Что придётся поменять в `Workshop.cs`, чтобы
цех с ней заработал?

<details>
<summary>Ответ</summary>

Ничего. Цех знает только договор `IMaintenanceStrategy`: «есть название, есть ответ
на вопрос про ТО». Новая стратегия — новый класс, который подписывает этот договор,
плюс одна строка `RunMonth(new НоваяСтратегия())` в `Program.cs`.

Ровно это ты и сделаешь в турнире в конце работы.
</details>

[шаг 6 →](step6.md)
