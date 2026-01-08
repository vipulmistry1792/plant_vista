using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlantVista.API.Models
{
    [Table("PlcTags")]
    public class PlcTag
    {
        [Key]
        public int TagId { get; set; }

        [Required]
        public int PlcId { get; set; }

        [Required, MaxLength(100)]
        public string TagName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Address { get; set; } = null!;

        [Required, MaxLength(50)]
        public string DataType { get; set; } = null!;

        [Required]
        public int PollingIntervalMs { get; set; }

        public bool IsLoggingEnabled { get; set; }

        // ✅ EXPLICIT FK MAPPING (CRITICAL)
        [ForeignKey(nameof(PlcId))]
        [JsonIgnore]
        public PlcConnection? PlcConnection { get; set; }
    }
}
