namespace HallPassport.Server.Models;

/// <summary>
/// Section 10: A schedule/reservation entry for a hall.
/// Many-to-one with Hall.
/// </summary>
public class HallScheduleEntry
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsRecurring { get; set; }
    public string? RecurrencePattern { get; set; }

    public string? Teacher { get; set; }
    public string? Subject { get; set; }
    public string? StudentGroup { get; set; }
    public string? ActivityType { get; set; }
    public string? ReservationPurpose { get; set; }

    public ReservationStatus ReservationStatus { get; set; } = ReservationStatus.Pending;
    public string? CreatedBy { get; set; }
    public bool RequiresAdminApproval { get; set; }
    public string? ChangeOrCancelReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Hall Hall { get; set; } = null!;
}

public enum ReservationStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}
