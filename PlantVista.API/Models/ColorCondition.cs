namespace PlantVista.API.Models;

public class ColorCondition
{
    public int ConditionId { get; set; }
    public string? Name { get; set; }
    public string? Operator { get; set; }
    public double? ThresholdValue { get; set; }
    public string? ColorHex { get; set; }
    public string? ApplyOn { get; set; }
}
