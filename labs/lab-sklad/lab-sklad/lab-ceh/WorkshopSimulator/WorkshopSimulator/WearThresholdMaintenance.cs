// ТО по фактическому износу, а не по календарю.
public class WearThresholdMaintenance : IMaintenanceStrategy
{
    private readonly int threshold;

    public WearThresholdMaintenance(int threshold)
    {
        if (threshold <= 0 || threshold > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "Порог должен быть от 1 до 100");
        }

        this.threshold = threshold;
    }

    public string Name => $"ТО при износе от {threshold}%";

    public bool ShouldMaintain(Machine machine, int day)
    {
        return machine.Wear >= threshold;
    }
}
