// Решение шага 5: добавлен метод Maintain() — плановое ТО.
public abstract class Machine
{
    public string Name { get; }
    public int Wear { get; private set; }
    public MachineStatus Status { get; private set; }

    protected Machine(string name)
    {
        Name = name;
        Wear = 0;
        Status = MachineStatus.Working;
    }

    protected abstract int CalculateWear();

    public void Work()
    {
        if (Status == MachineStatus.Broken)
        {
            return;
        }

        Wear += CalculateWear();

        if (Wear >= 100)
        {
            Wear = 100;
            Status = MachineStatus.Broken;
        }
    }

    // Аварийный ремонт: станок сломан, чиним весь день.
    public void Repair()
    {
        Wear = 0;
        Status = MachineStatus.Working;
    }

    // Плановое ТО: станок исправен, обслуживаем заранее, пока не сломался.
    public void Maintain()
    {
        Wear = 0;
    }
}
