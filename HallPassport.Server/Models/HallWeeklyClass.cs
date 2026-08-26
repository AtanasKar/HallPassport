namespace HallPassport.Server.Models;

/// <summary>
/// Weekly timetable entry for a hall (subject occupying the room in a given period).
/// </summary>
public class HallWeeklyClass
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public string Subject { get; set; } = "";
    public string? ActivityType { get; set; }
    public string? StudentGroup { get; set; }
    public string? Teacher { get; set; }
    public bool IsHighlighted { get; set; }

    /// <summary>Set when a teacher adds the class; only that user can delete it.</summary>
    public int? CreatedByUserId { get; set; }

    public Hall Hall { get; set; } = null!;
    public AppUser? CreatedByUser { get; set; }
}
