namespace HallPassport.Server.Models;

/// <summary>
/// Section 5: A single piece of technical equipment in a hall.
/// Many-to-one with Hall.
/// </summary>
public class HallEquipment
{
    public int Id { get; set; }
    public int HallId { get; set; }

    public string EquipmentType { get; set; } = "";
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int Quantity { get; set; } = 1;
    public string? Condition { get; set; }
    public string? Notes { get; set; }

    public Hall Hall { get; set; } = null!;
}
