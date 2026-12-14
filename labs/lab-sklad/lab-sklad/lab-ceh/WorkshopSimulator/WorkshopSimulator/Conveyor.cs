public class Conveyor : Machine
{
    public Conveyor(string name) : base(name)
    {
    }

    // После 50% лента начинает тянуться и изнашивается втрое быстрее.
    protected override int CalculateWear()
    {
        return Wear < 50 ? 5 : 15;
    }
}
