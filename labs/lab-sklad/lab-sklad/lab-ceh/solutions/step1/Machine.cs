// Решение шага 1.
// Класс — это бланк карточки станка: какие у станка есть данные и что он умеет.
public class Machine
{
    public string Name { get; set; }
    public int Wear { get; set; }
    public int WearPerShift { get; set; }

    // Конструктор: что нужно знать, чтобы завести карточку нового станка.
    public Machine(string name, int wearPerShift)
    {
        Name = name;
        WearPerShift = wearPerShift;
    }

    // Станок отработал смену — износ вырос.
    public void Work()
    {
        Wear += WearPerShift;
    }
}
