namespace HallPassport.Server.Models;

/// <summary>
/// Section 10/11 (simplified): weekly availability / free intervals for a hall.
/// </summary>
public class HallWeeklyScheduleSlot
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    // In most cases this means "free". If later we need restricted slots, set IsAvailable=false.
    public bool IsAvailable { get; set; } = true;
    public string? Note { get; set; }

    public Hall Hall { get; set; } = null!;
}

