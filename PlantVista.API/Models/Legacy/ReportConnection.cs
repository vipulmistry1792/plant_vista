namespace PlantVista.API.Models.Legacy
{
    public class ReportConnection
    {
        public int? ConNo { get; set; }
        public string? ConName { get; set; }
        public string? ConType { get; set; }
        public string? ServerName { get; set; }
        public string? DatabaseName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? StringName { get; set; }   // ✅ matches [stringName] in SQL
    }
}
