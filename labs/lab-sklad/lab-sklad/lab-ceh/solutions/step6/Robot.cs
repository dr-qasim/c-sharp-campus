// Робот-манипулятор: долго держится, но после 80% износа начинает сбоить.
// Чтобы добавить его в цех, не пришлось менять ни Machine, ни Workshop.
public class Robot : Machine
{
    public Robot(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        if (Wear < 80)
        {
            return 4;
        }

        return 20;
    }
}
