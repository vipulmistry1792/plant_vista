namespace PlantVista.API.Models;

public class EmailSetting
{
    public int Id { get; set; }
    public string? ProfileName { get; set; }
    public string? EmailId { get; set; }
    public string? PasswordHash { get; set; }
    public string? SmtpServer { get; set; }
    public int? SmtpPort { get; set; }
    public bool EnableSsl { get; set; }
}
