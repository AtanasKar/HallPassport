namespace HallPassport.Server.Models;

/// <summary>
/// Section 12: per-user access rules for a hall (minimal).
/// </summary>
public class HallAccessRight
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public int UserId { get; set; }

    // Example values: "full", "reserve-only", "read-only"
    public string AccessMode { get; set; } = "";

    public int ReservationPriority { get; set; }
    public bool CanReserve { get; set; } = true;
    public string? Note { get; set; }

    public Hall Hall { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}

