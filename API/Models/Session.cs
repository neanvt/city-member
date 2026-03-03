using System;

namespace API.Models;

public class Session
{
    public int Id { get; set; }
    public required string SessionYears { get; set; }
    public required string ShortSession { get; set; }
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
}
