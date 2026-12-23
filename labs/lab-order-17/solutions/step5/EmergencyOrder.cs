public class EmergencyOrder : WorkOrder
{
    public string Cause { get; }

    public EmergencyOrder(int number, string equipmentCode, string cause)
        : base(number, equipmentCode)
    {
        Cause = cause;
    }

    public override string GetDetails()
    {
        return $"Авария. Причина — {Cause}";
    }
}
