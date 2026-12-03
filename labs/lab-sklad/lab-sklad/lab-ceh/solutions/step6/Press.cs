// Пресс: чем сильнее износ, тем быстрее он растёт.
// При износе 0% смена добавляет 8, при 50% — уже 13, при 90% — 17.
public class Press : Machine
{
    public Press(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        return 8 + Wear / 10;
    }
}
