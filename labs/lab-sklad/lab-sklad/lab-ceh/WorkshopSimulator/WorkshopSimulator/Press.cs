public class Press : Machine
{
    public Press(string name) : base(name)
    {
    }

    // Чем сильнее износ, тем быстрее он растёт.
    protected override int CalculateWear()
    {
        return 8 + Wear / 10;
    }
}
