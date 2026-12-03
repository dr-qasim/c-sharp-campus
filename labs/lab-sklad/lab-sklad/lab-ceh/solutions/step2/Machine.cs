// Решение шага 2.
// Станок сам охраняет свои правила: износ и состояние снаружи только читаются,
// а меняются исключительно через методы Work() и Repair().
public class Machine
{
    public string Name { get; }
    public int WearPerShift { get; }
    public int Wear { get; private set; }
    public MachineStatus Status { get; private set; }

    public Machine(string name, int wearPerShift)
    {
        Name = name;
        WearPerShift = wearPerShift;
        Wear = 0;
        Status = MachineStatus.Working;
    }

    public void Work()
    {
        // Сломанный станок не работает.
        if (Status == MachineStatus.Broken)
        {
            return;
        }

        Wear += WearPerShift;

        // Износ не бывает больше 100%: на этой отметке станок ломается.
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
}
