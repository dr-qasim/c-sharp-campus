// Своё исключение: «с этим станком так нельзя, он сломан».
// Своё, а не общее Exception — чтобы по типу сразу было понятно, что случилось,
// и чтобы такую ошибку можно было поймать отдельно от остальных.
public class MachineBrokenException : Exception
{
    public MachineBrokenException(string machineName)
        : base($"Станок {machineName} сломан: ТО невозможно, нужен аварийный ремонт")
    {
        MachineName = machineName;
    }

    public string MachineName { get; }
}
