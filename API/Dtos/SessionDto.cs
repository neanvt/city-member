namespace API.DTOs;

public class SessionDto
{
    public int Id { get; set; }
    public string SessionYears { get; set; } = string.Empty;
    public string ShortSession { get; set; } = string.Empty;
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}