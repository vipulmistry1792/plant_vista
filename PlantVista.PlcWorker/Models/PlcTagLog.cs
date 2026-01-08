using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlantVista.PlcWorker.Models
{
    [Table("PlcTagLogs")]
    public class PlcTagLog
    {
        [Key]
        public long LogId { get; set; }

        [Required]
        public int TagId { get; set; }

        [Required]
        public string TagValue { get; set; } = null!;

        public DateTime LoggedAt { get; set; }
        public string Quality { get; set; } = "GOOD"; // GOOD | BAD | UNCERTAIN
        // Navigation (server-side only)
        [ForeignKey(nameof(TagId))]
        [JsonIgnore]
        public PlcTag? PlcTag { get; set; }
    }
}
