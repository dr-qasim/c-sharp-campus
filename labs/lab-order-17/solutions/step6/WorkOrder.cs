public abstract class WorkOrder
{
    public int Number { get; }
    public string EquipmentCode { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;
    public string Team { get; private set; } = "";
    public string Report { get; private set; } = "";

    protected WorkOrder(int number, string equipmentCode)
    {
        Number = number;
        EquipmentCode = equipmentCode;
    }

    public string Describe()
    {
        return $"№{Number} | {EquipmentCode} | {Status}";
    }

    public bool Assign(string team)
    {
        if (Status != OrderStatus.Created || string.IsNullOrWhiteSpace(team))
        {
            return false;
        }

        Team = team;
        Status = OrderStatus.Assigned;
        return true;
    }

    public bool Start()
    {
        if (Status != OrderStatus.Assigned)
        {
            return false;
        }

        Status = OrderStatus.InProgress;
        return true;
    }

    public bool Complete(string report)
    {
        if (Status != OrderStatus.InProgress || string.IsNullOrWhiteSpace(report))
        {
            return false;
        }

        Report = report;
        Status = OrderStatus.Completed;
        return true;
    }

    public bool Close()
    {
        if (Status != OrderStatus.Completed)
        {
            return false;
        }

        Status = OrderStatus.Closed;
        return true;
    }

    public abstract string GetDetails();
}
