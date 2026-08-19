using HallPassport.Server.Models;
using HallPassport.Server.Services;

namespace HallPassport.Server.Data;

public static class SampleHalls
{
    public static void Seed(HallPassportDbContext db, AuthService authService)
    {
        var hasHalls = db.Halls.Any();
        var hasWeeklyAvailability = db.HallWeeklyScheduleSlots.Any();
        var hasAccessRights = db.HallAccessRights.Any();
        var hasAuthorizedGroups = db.HallAuthorizedUserGroups.Any();

        SeedAuthUsers(db, authService);

        var adminUser = db.AppUsers.FirstOrDefault(u => u.Username == "admin");
        if (adminUser is null)
            return;
        var staffGroup = db.UserGroups.FirstOrDefault(g => g.Name == "Преподаватели")
            ?? new UserGroup { Name = "Преподаватели" };

        if (!db.UserGroups.Any())
            db.UserGroups.Add(staffGroup);

        db.SaveChanges();

        var statuses = new[] { HallStatus.Free, HallStatus.Occupied, HallStatus.Free, HallStatus.Occupied, HallStatus.Free, HallStatus.UnderMaintenance };
        var id = 1;

        if (!hasHalls)
        {
            // 1-ви корпус, floor 1: rooms 101-120 (skip 112, 119 — corridor cells)
            for (var number = 101; number <= 120; number++)
            {
                if (number is 112 or 119)
                    continue;

                db.Halls.Add(MakeHall(
                    id++,
                    number.ToString(),
                    "1-ви корпус",
                    1,
                    6 + (number % 5),
                    statuses[number % statuses.Length],
                    adminUser: adminUser,
                    staffGroup: staffGroup));
            }

            // 1-ви корпус, floor 2: rooms 201-220 (skip 212, 219)
            for (var number = 201; number <= 220; number++)
            {
                if (number is 212 or 219)
                    continue;

                db.Halls.Add(MakeHall(
                    id++,
                    number.ToString(),
                    "1-ви корпус",
                    2,
                    8 + (number % 6),
                    statuses[(number + 1) % statuses.Length],
                    adminUser: adminUser,
                    staffGroup: staffGroup));
            }

            // Other buildings
            db.Halls.Add(MakeHall(id++, "Lab 3", "4-ти корпус", 1, 24, HallStatus.Free,
                roomType: "Лаборатория",
                suitableLab: true,
                hasComputers: true,
                computerStations: 24,
                adminUser: adminUser,
                staffGroup: staffGroup));
            db.Halls.Add(MakeHall(id++, "305", "4-ти корпус", 1, 80, HallStatus.UnderMaintenance,
                roomType: "Аудитория",
                suitableLectures: true,
                suitableLab: false,
                hasComputers: false,
                adminUser: adminUser,
                staffGroup: staffGroup));
            db.Halls.Add(MakeHall(id++, "201", "2-ри корпус", 1, 30, HallStatus.Free,
                adminUser: adminUser, staffGroup: staffGroup));
            db.Halls.Add(MakeHall(id++, "202", "2-ри корпус", 1, 30, HallStatus.Occupied,
                adminUser: adminUser, staffGroup: staffGroup));
        }

        // If the hall tables already existed (from earlier runs), we may still
        // need to fill weekly availability and admin access rights.
        if (!hasWeeklyAvailability || !hasAccessRights || !hasAuthorizedGroups)
        {
            var halls = db.Halls.ToList();
            if (!hasWeeklyAvailability)
            {
                foreach (var hall in halls)
                {
                    hall.WeeklyAvailability = CreateDefaultWeeklyAvailability(hall);
                }
            }

            if (!hasAccessRights)
            {
                foreach (var hall in halls)
                {
                    hall.AccessRights = new List<HallAccessRight>
                    {
                        new HallAccessRight
                        {
                            AccessMode = "full",
                            CanReserve = true,
                            ReservationPriority = 10,
                            Note = "Администраторски достъп",
                            User = adminUser,
                            Hall = hall
                        }
                    };
                }
            }

            if (!hasAuthorizedGroups)
            {
                foreach (var hall in halls)
                {
                    hall.AuthorizedUserGroups = new List<HallAuthorizedUserGroup>
                    {
                        new HallAuthorizedUserGroup
                        {
                            Priority = 1,
                            CanReserve = true,
                            UserGroup = staffGroup,
                            Hall = hall
                        }
                    };
                }
            }
        }

        db.SaveChanges();
    }

    static void SeedAuthUsers(HallPassportDbContext db, AuthService authService)
    {
        var demoUsers = new[]
        {
            ("admin", "Администратор Система", UserRole.Administrator, "Администрация"),
            ("manager", "Управител на сградата", UserRole.BuildingManager, "Сграден фонд"),
            ("teacher", "Преподавател Демо", UserRole.Teacher, "Факултет по информатика"),
            ("student", "Студент Демо", UserRole.Student, "Факултет по информатика"),
        };

        foreach (var (username, fullName, role, department) in demoUsers)
        {
            var user = db.AppUsers.FirstOrDefault(u => u.Username == username);
            if (user is null)
            {
                user = new AppUser
                {
                    Username = username,
                    FullName = fullName,
                    Role = role,
                    Department = department,
                    Email = $"{username}@university.bg",
                };
                user.PasswordHash = authService.HashPassword(user, $"{username}123");
                db.AppUsers.Add(user);
                continue;
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.FullName = fullName;
                user.Role = role;
                user.Department = department;
                user.PasswordHash = authService.HashPassword(user, $"{username}123");
            }
        }

        var legacyAdmin = db.AppUsers.FirstOrDefault(u => u.FullName == "Admin" && string.IsNullOrEmpty(u.Username));
        var adminAccount = db.AppUsers.FirstOrDefault(u => u.Username == "admin");
        if (legacyAdmin is not null && adminAccount is null)
        {
            legacyAdmin.Username = "admin";
            legacyAdmin.FullName = "Администратор Система";
            legacyAdmin.Role = UserRole.Administrator;
            legacyAdmin.Department = "Администрация";
            legacyAdmin.Email = "admin@university.bg";
            legacyAdmin.PasswordHash = authService.HashPassword(legacyAdmin, "admin123");
        }
        else if (legacyAdmin is not null && adminAccount is not null)
        {
            db.AppUsers.Remove(legacyAdmin);
        }

        db.SaveChanges();
    }

    static List<HallWeeklyScheduleSlot> CreateDefaultWeeklyAvailability(Hall hall)
    {
        var start = new TimeSpan(8, 30, 0);
        var end = new TimeSpan(17, 0, 0);

        return new List<HallWeeklyScheduleSlot>
        {
            new HallWeeklyScheduleSlot { DayOfWeek = DayOfWeek.Monday, StartTime = start, EndTime = end, Hall = hall },
            new HallWeeklyScheduleSlot { DayOfWeek = DayOfWeek.Tuesday, StartTime = start, EndTime = end, Hall = hall },
            new HallWeeklyScheduleSlot { DayOfWeek = DayOfWeek.Wednesday, StartTime = start, EndTime = end, Hall = hall },
            new HallWeeklyScheduleSlot { DayOfWeek = DayOfWeek.Thursday, StartTime = start, EndTime = end, Hall = hall },
            new HallWeeklyScheduleSlot { DayOfWeek = DayOfWeek.Friday, StartTime = start, EndTime = end, Hall = hall },
        };
    }

    static Hall MakeHall(
        int id,
        string roomNumber,
        string building,
        int floor,
        int maxCapacity,
        HallStatus status,
        string roomType = "Учебна зала",
        bool suitableLectures = false,
        bool suitableLab = false,
        bool hasComputers = false,
        int? computerStations = null,
        AppUser? adminUser = null,
        UserGroup? staffGroup = null)
    {
        var hall = new Hall
        {
            Id = id,
            RoomNumber = roomNumber,
            Name = $"Зала {roomNumber}",
            Building = building,
            Floor = floor,
            RoomType = roomType,
            MaxCapacity = maxCapacity,
            RecommendedCapacity = (int)(maxCapacity * 0.8),
            SeatingPlaces = maxCapacity,
            ComputerStations = computerStations,
            SuitableForLectures = suitableLectures || maxCapacity >= 40,
            SuitableForExercises = true,
            SuitableForExams = maxCapacity >= 20,
            SuitableForLabWork = suitableLab,
            SuitableForMeetingsAndEvents = maxCapacity >= 30,
            HasInternet = true,
            HasWifi = true,
            HasWiredNetwork = hasComputers,
            WifiNetworkName = "UniFi-Campus",
            Status = status,
            Description = $"Зала {roomNumber} в {building}, етаж {floor}.",
            Purpose = roomType == "Лаборатория" ? "Лабораторни занятия" : "Лекции и упражнения",
            Furniture = new HallFurniture
            {
                HasTeacherDesk = true,
                HasStudentDesks = true,
                HasWhiteboard = true,
                HasChalkboard = false,
                HasCabinets = roomType == "Лаборатория",
                FurnitureIsMovable = maxCapacity < 40,
                FurnitureCondition = "Добро"
            },
            Equipment =
            [
                new HallEquipment { EquipmentType = "Мултимедиен проектор", Quantity = 1, Condition = "Работещ" },
                new HallEquipment { EquipmentType = "Прожекционен екран", Quantity = 1, Condition = "Добро" },
            ]
        };

        if (hasComputers)
        {
            hall.Equipment.Add(new HallEquipment
            {
                EquipmentType = "Настолен компютър",
                Quantity = computerStations ?? maxCapacity,
                Condition = "Работещ"
            });
        }

        // Weekly availability + default access rights (minimal admin normalized tables).
        if (adminUser is not null)
        {
            hall.WeeklyAvailability = CreateDefaultWeeklyAvailability(hall);
            hall.AccessRights = new List<HallAccessRight>
            {
                new HallAccessRight
                {
                    AccessMode = "full",
                    CanReserve = true,
                    ReservationPriority = 10,
                    Note = "Администраторски достъп",
                    User = adminUser,
                    Hall = hall
                }
            };
        }

        if (staffGroup is not null)
        {
            hall.AuthorizedUserGroups = new List<HallAuthorizedUserGroup>
            {
                new HallAuthorizedUserGroup
                {
                    Priority = 1,
                    CanReserve = true,
                    UserGroup = staffGroup,
                    Hall = hall
                }
            };
        }

        return hall;
    }
}
