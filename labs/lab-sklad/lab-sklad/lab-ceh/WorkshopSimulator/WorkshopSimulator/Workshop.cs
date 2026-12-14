public class Workshop
{
    private const int RepairHours = 8;
    private const int MaintenanceHours = 2;
    private const int RepairCost = 40;          // тыс. руб.
    private const int MaintenanceCost = 8;      // тыс. руб.
    private const int DowntimeCostPerHour = 5;  // тыс. руб.

    private readonly List<Machine> machines;
    private readonly IMaintenanceStrategy strategy;
    private readonly List<MachineEvent> events = new List<MachineEvent>();

    private int repairs;
    private int maintenances;
    private int downtimeHours;

    public Workshop(List<Machine> machines, IMaintenanceStrategy strategy)
    {
        this.machines = machines;
        this.strategy = strategy;
    }

    public int EventCount => events.Count;

    public void Run(int days)
    {
        for (int day = 1; day <= days; day++)
        {
            foreach (Machine machine in machines)
            {
                if (machine.Status == MachineStatus.Broken)
                {
                    // Аварийный ремонт занимает весь день.
                    machine.Repair();
                    repairs++;
                    downtimeHours += RepairHours;
                    events.Add(new MachineEvent(day, machine.Name, "аварийный ремонт"));
                }
                else if (strategy.ShouldMaintain(machine, day))
                {
                    // После ТО станок успевает отработать смену.
                    machine.Maintain();
                    maintenances++;
                    downtimeHours += MaintenanceHours;
                    events.Add(new MachineEvent(day, machine.Name, "плановое ТО"));
                    machine.Work();
                }
                else
                {
                    machine.Work();
                }

                if (machine.Status == MachineStatus.Broken)
                {
                    events.Add(new MachineEvent(day, machine.Name, "отказ"));
                }
            }
        }
    }

    public MachineEvent? FindLastFailure(string machineName)
    {
        for (int i = events.Count - 1; i >= 0; i--)
        {
            MachineEvent e = events[i];

            if (e.MachineName == machineName && e.Description == "отказ")
            {
                return e;
            }
        }

        return null;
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
