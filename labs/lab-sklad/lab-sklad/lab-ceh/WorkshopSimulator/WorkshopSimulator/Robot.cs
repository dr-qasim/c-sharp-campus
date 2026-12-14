public class Robot : Machine
{
    public Robot(string name) : base(name)
    {
    }

    // Долго держится, но после 80% резко сдаёт.
    protected override int CalculateWear()
    {
        return Wear < 80 ? 4 : 20;
    }
}
