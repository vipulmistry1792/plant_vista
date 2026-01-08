namespace PlantVista.API.Models;

public class ShiftMaster
{
    public int ShiftId { get; set; }
    public string? ShiftName { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool CrossMidnight { get; set; }
    public bool IsActive { get; set; } = true;
}
