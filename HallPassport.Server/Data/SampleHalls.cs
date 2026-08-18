using HallPassport.Server.Models;

namespace HallPassport.Server.Data;

public static class SampleHalls
{
    public static List<Hall> All { get; } = Build();

    static List<Hall> Build()
    {
        var halls = new List<Hall>();
        var statuses = new[] { "Free", "Occupied", "Free", "Occupied", "Free", "Maintenance" };
        var id = 1;

        for (var number = 101; number <= 120; number++)
        {
            if (number is 112 or 119)
            {
                continue;
            }

            halls.Add(Room(id++, number.ToString(), "1-ви корпус", 1, 6 + (number % 5), statuses[number % statuses.Length]));
        }

        for (var number = 201; number <= 220; number++)
        {
            if (number is 212 or 219)
            {
                continue;
            }

            halls.Add(Room(id++, number.ToString(), "1-ви корпус", 2, 8 + (number % 6), statuses[(number + 1) % statuses.Length]));
        }

        halls.Add(Room(id++, "Lab 3", "4-ти корпус", 1, 24, "Free"));
        halls.Add(Room(id++, "305", "4-ти корпус", 1, 80, "Maintenance"));
        halls.Add(Room(id++, "201", "2-ри корпус", 1, 30, "Free"));
        halls.Add(Room(id++, "202", "2-ри корпус", 1, 30, "Occupied"));

        return halls;
    }

    static Hall Room(
        int id,
        string name,
        string building,
        int floor,
        int capacity,
        string status)
    {
        return new Hall(
            Id: id,
            Name: name,
            Building: building,
            Floor: floor,
            Capacity: capacity,
            Status: status,
            Description: $"Room {name} in {building}.",
            Equipment: ["Whiteboard"]
        );
    }
}
