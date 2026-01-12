// PlantVista.API/Models/ReportLayout.cs
namespace PlantVista.API.Models;

/// <summary>
/// Stores visual canvas positions for report designer (React Flow nodes)
/// </summary>
public class ReportLayout
{
    public int LayoutId { get; set; }
    public int ReportId { get; set; }
    
    /// <summary>
    /// Type of node: 'table', 'join', 'filter', 'chart', 'aggregation'
    /// </summary>
    public string NodeType { get; set; } = string.Empty;
    
    /// <summary>
    /// Unique identifier for this node (e.g., 'table-T1', 'join-1')
    /// </summary>
    public string NodeId { get; set; } = string.Empty;
    
    /// <summary>
    /// X position on canvas
    /// </summary>
    public double PositionX { get; set; }
    
    /// <summary>
    /// Y position on canvas
    /// </summary>
    public double PositionY { get; set; }
    
    /// <summary>
    /// Node width (optional)
    /// </summary>
    public double? Width { get; set; }
    
    /// <summary>
    /// Node height (optional)
    /// </summary>
    public double? Height { get; set; }
    
    /// <summary>
    /// Additional node configuration as JSON
    /// </summary>
    public string? ConfigJson { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public ReportMaster? Report { get; set; }
}
