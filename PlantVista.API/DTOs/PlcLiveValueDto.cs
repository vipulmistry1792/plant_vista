public class PlcLiveValueDto
{
    public int TagId { get; set; }
    public string TagName { get; set; } = "";
    public string Value { get; set; } = "";
    public string Quality { get; set; } = "UNKNOWN";
    public DateTime Timestamp { get; set; }
}