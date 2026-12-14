// Базовый класс станка: общий учёт износа и состояния.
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

    // Сколько процентов износа добавляет одна смена.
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

    public void Repair()
    {
        Wear = 0;
        Status = MachineStatus.Working;
    }

    public void Maintain()
    {
        // Сломанный станок нужно ремонтировать, плановое ТО ему не поможет.
        if (Status == MachineStatus.Broken)
        {
            throw new MachineBrokenException(Name);
        }

        Wear = 0;
    }
}
