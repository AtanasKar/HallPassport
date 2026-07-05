namespace HallPassport.Server.Models;

public record Hall(
    int Id,
    string Name,
    string Building,
    int Floor,
    int Capacity,
    string Status,
    string Description,
    string[] Equipment
);
