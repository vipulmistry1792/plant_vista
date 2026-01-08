namespace PlantVista.API.Models;

public class TextListItem
{
    public int ItemId { get; set; }
    public int CategoryId { get; set; }
    public string? IfValue { get; set; }
    public string? ThenText { get; set; }

    public TextListCategory? Category { get; set; }
}
