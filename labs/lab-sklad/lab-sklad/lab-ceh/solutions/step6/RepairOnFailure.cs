// Стратегия «ничего не трогать, чинить, когда сломается».
public class RepairOnFailure : IMaintenanceStrategy
{
    public string Name => "Ремонт по отказу";

    public bool ShouldMaintain(Machine machine, int day)
    {
        return false;
    }
}
