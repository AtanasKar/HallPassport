namespace HallPassport.Server.Models;

/// <summary>
/// The main hall passport entity — covers sections 1, 2, 6, 9 from the spec.
/// </summary>
public class Hall
{
    public int Id { get; set; }

    // --- Section 1: Basic info ---
    public string RoomNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Building { get; set; } = "";
    public int Floor { get; set; }
    public string RoomType { get; set; } = "";
    public string? FacultyOrDepartment { get; set; }
    public string? ResponsiblePerson { get; set; }
    public string? Description { get; set; }

    // --- Section 2: Capacity & purpose ---
    public int MaxCapacity { get; set; }
    public int? RecommendedCapacity { get; set; }
    public int? SeatingPlaces { get; set; }
    public int? WorkStations { get; set; }
    public int? ComputerStations { get; set; }
    public string? Purpose { get; set; }
    public string? AllowedActivityTypes { get; set; }
    public bool SuitableForLectures { get; set; }
    public bool SuitableForExercises { get; set; }
    public bool SuitableForExams { get; set; }
    public bool SuitableForLabWork { get; set; }
    public bool SuitableForMeetingsAndEvents { get; set; }

    // --- Section 6: Network connectivity ---
    public bool HasInternet { get; set; }
    public bool HasWiredNetwork { get; set; }
    public bool HasWifi { get; set; }
    public string? WifiNetworkName { get; set; }

    // --- Section 9: Current status ---
    public HallStatus Status { get; set; } = HallStatus.Active;
    public string? UnavailabilityReason { get; set; }
    public DateTime? RestrictionStart { get; set; }
    public DateTime? RestrictionEnd { get; set; }
    public DateTime? ExpectedRestorationDate { get; set; }
    public string? StatusNote { get; set; }

    // --- Section 12: Admin info ---
    public string? OwnerUnit { get; set; }
    public string? MateriallyResponsiblePerson { get; set; }
    public string? InventoryNumbers { get; set; }
    public string? UsageRules { get; set; }
    public string? WorkingHours { get; set; }
    public string? AccessMode { get; set; }
    public bool RequiresKeyOrCard { get; set; }
    public string? AuthorizedPersons { get; set; }
    public int ReservationPriority { get; set; }
    public string? AllowedUserGroups { get; set; }
    public string? InternalNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? LastModifiedBy { get; set; }

    // --- Navigation properties ---
    public HallFurniture? Furniture { get; set; }
    public List<HallEquipment> Equipment { get; set; } = [];
    public List<HallScheduleEntry> Schedule { get; set; } = [];
    public List<HallStatusRestriction> StatusRestrictions { get; set; } = [];
    public List<HallWeeklyScheduleSlot> WeeklyAvailability { get; set; } = [];
    public List<HallWeeklyClass> WeeklyClasses { get; set; } = [];
    public List<HallAccessRight> AccessRights { get; set; } = [];
    public List<HallAuthorizedUserGroup> AuthorizedUserGroups { get; set; } = [];
    public List<HallHistoryEntry> History { get; set; } = [];
}

public enum HallStatus
{
    Active,
    Free,
    Occupied,
    Reserved,
    TemporarilyUnavailable,
    UnderRepair,
    UnderMaintenance,
    BlockedForAdminEvent,
    TechnicalMalfunction
}
