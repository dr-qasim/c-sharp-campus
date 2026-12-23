public class PlannedOrder : WorkOrder
{
    public string ServiceType { get; }

    public PlannedOrder(int number, string equipmentCode, string serviceType)
        : base(number, equipmentCode)
    {
        ServiceType = serviceType;
    }

    public override string GetDetails()
    {
        return $"Плановое ТО. Вид — {ServiceType}";
    }
}
