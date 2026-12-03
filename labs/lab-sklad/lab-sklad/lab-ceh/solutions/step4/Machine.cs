// Решение шагов 3–4: базовый класс не менялся.
// Общая основа для всего оборудования цеха. Всё, что одинаково у любого станка,
// написано здесь один раз: имя, износ, состояние, работа и ремонт.
//
// abstract — «станка вообще» не бывает, бывает только насос, конвейер, пресс.
// Поэтому new Machine(...) написать нельзя.
public abstract class Machine
{
    public string Name { get; }
    public int Wear { get; private set; }
    public MachineStatus Status { get; private set; }

    // protected — конструктор доступен только наследникам.
    protected Machine(string name)
    {
        Name = name;
        Wear = 0;
        Status = MachineStatus.Working;
    }

    // Сколько износа добавит одна смена. Общего правила нет —
    // каждый наследник обязан написать своё.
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
}
