// Решение шага 5.
// Цех получает стратегию снаружи, через конструктор, и не знает, какая она.
// Это и есть внедрение зависимостей: цех зависит от стратегии,
// но не создаёт её сам — её передают («внедряют») при создании цеха.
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
                    // Сломан с прошлого дня: аварийный ремонт на всю смену.
                    machine.Repair();
                    repairs++;
                    downtimeHours += RepairHours;
                }
                else if (strategy.ShouldMaintain(machine, day))
                {
                    // ТО занимает 2 часа, остаток смены станок работает.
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
