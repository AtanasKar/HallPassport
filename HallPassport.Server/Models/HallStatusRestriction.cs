namespace HallPassport.Server.Models;

/// <summary>
/// Section 9 (extended): A time-bound status restriction on a hall.
/// Many-to-one with Hall.
/// </summary>
public class HallStatusRestriction
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public HallStatus Status { get; set; }
    public string? Reason { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? ExpectedRestoration { get; set; }
    public string? Note { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Hall Hall { get; set; } = null!;
}
