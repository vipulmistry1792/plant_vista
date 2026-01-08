namespace PlantVista.API.Models;

public class TextListCategory
{
    public int CategoryId { get; set; }
    public string? Name { get; set; }

    public ICollection<TextListItem> Items { get; set; } = new List<TextListItem>();
}
