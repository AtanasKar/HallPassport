namespace HallPassport.Server.Models;

/// <summary>
/// Section 13: Audit/history log entry for a hall.
/// Many-to-one with Hall.
/// </summary>
public class HallHistoryEntry
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public string Action { get; set; } = "";
    public string? Details { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

    public Hall Hall { get; set; } = null!;
}
