using HallPassport.Server.Models;

namespace HallPassport.Server.Data;

public static class SampleHalls
{
    public static List<Hall> All { get; } =
    [
        new Hall(
            Id: 1,
            Name: "101",
            Building: "Building A",
            Floor: 1,
            Capacity: 120,
            Status: "Free",
            Description: "Large lecture hall with tiered seating and a projector screen.",
            Equipment: ["Projector", "Microphone", "Whiteboard"]
        ),
        new Hall(
            Id: 2,
            Name: "204",
            Building: "Building A",
            Floor: 2,
            Capacity: 40,
            Status: "Occupied",
            Description: "Seminar room used for smaller classes and group work.",
            Equipment: ["TV screen", "Whiteboard"]
        ),
        new Hall(
            Id: 3,
            Name: "Lab 3",
            Building: "Building B",
            Floor: 1,
            Capacity: 24,
            Status: "Free",
            Description: "Computer lab with workstations for programming courses.",
            Equipment: ["24 PCs", "Projector", "Air conditioning"]
        ),
        new Hall(
            Id: 4,
            Name: "305",
            Building: "Building B",
            Floor: 3,
            Capacity: 80,
            Status: "Maintenance",
            Description: "Mid-size hall currently closed for equipment upgrades.",
            Equipment: ["Projector", "Sound system"]
        ),
        new Hall(
            Id: 5,
            Name: "Auditorium",
            Building: "Main Building",
            Floor: 0,
            Capacity: 300,
            Status: "Occupied",
            Description: "Main auditorium for exams, ceremonies, and large events.",
            Equipment: ["Stage", "Projector", "Microphone", "Recording equipment"]
        ),
        new Hall(
            Id: 6,
            Name: "112",
            Building: "Building A",
            Floor: 1,
            Capacity: 30,
            Status: "Free",
            Description: "Standard classroom with rows of desks.",
            Equipment: ["Whiteboard", "Projector"]
        ),
    ];
}
