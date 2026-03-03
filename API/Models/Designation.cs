using System;

namespace API.Models;

public class Designation
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Sequence { get; set; } = 100;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
}
