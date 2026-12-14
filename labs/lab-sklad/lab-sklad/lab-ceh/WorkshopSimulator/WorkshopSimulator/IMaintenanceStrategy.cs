// Решает, нужно ли станку плановое ТО в этот день.
public interface IMaintenanceStrategy
{
    string Name { get; }

    bool ShouldMaintain(Machine machine, int day);
}
