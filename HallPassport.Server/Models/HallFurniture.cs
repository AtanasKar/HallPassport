namespace HallPassport.Server.Models;

/// <summary>
/// Section 3: Furniture / furnishing of a hall.
/// One-to-one with Hall.
/// </summary>
public class HallFurniture
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public bool HasTeacherDesk { get; set; }
    public bool HasStudentDesks { get; set; }
    public bool HasCabinets { get; set; }
    public bool HasWardrobes { get; set; }
    public bool HasBookShelves { get; set; }
    public bool HasWhiteboard { get; set; }
    public bool HasChalkboard { get; set; }
    public bool FurnitureIsMovable { get; set; }
    public string? FurnitureCondition { get; set; }

    public Hall Hall { get; set; } = null!;
}
