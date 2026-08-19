namespace HallPassport.Server.Models;

/// <summary>
/// Section 12: per-hall authorized user groups (minimal).
/// </summary>
public class HallAuthorizedUserGroup
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public int UserGroupId { get; set; }

    // Optional: group-level priority for reservations
    public int Priority { get; set; }
    public bool CanReserve { get; set; } = true;

    public Hall Hall { get; set; } = null!;
    public UserGroup UserGroup { get; set; } = null!;
}

