// Лента конвейера: пока износ меньше 50%, держится, потом начинает тянуться.
public class Conveyor : Machine
{
    public Conveyor(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        if (Wear < 50)
        {
            return 5;
        }

        return 15;
    }
}
