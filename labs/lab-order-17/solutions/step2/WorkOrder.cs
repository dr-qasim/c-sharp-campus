public class WorkOrder
{
    public int Number { get; }
    public string EquipmentCode { get; }
    public string Status { get; set; } = "Создана";

    public WorkOrder(int number, string equipmentCode)
    {
        Number = number;
        EquipmentCode = equipmentCode;
    }

    public string Describe()
    {
        return $"№{Number} | {EquipmentCode} | {Status}";
    }
}
