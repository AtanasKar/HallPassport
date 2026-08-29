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
        var hasWeeklyClasses = db.HallWeeklyClasses.Any();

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
                    number == 101 ? HallStatus.Free : statuses[number % statuses.Length],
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

        if (!hasWeeklyClasses)
        {
            SeedWeeklyClasses(db);
        }

        // Demo hall with the rich weekly timetable should appear as free.
        var hall101 = db.Halls.FirstOrDefault(h => h.RoomNumber == "101" && h.Building == "1-ви корпус");
        if (hall101 is not null && hall101.Status != HallStatus.Free)
        {
            hall101.Status = HallStatus.Free;
        }

        db.SaveChanges();
    }

    static void SeedWeeklyClasses(HallPassportDbContext db)
    {
        var halls = db.Halls.OrderBy(h => h.Id).Take(6).ToList();
        if (halls.Count == 0)
            return;

        // Sample schedule inspired by the university weekly grid (for demonstration).
        var samples = new List<(int hallIndex, DayOfWeek day, int startH, int startM, int endH, int endM, string subject, string? activity, string? group, bool highlight)>
        {
            (0, DayOfWeek.Monday, 11, 30, 13, 15, "Матем. I", "с.у.", null, false),
            (0, DayOfWeek.Monday, 13, 45, 15, 30, "Физик.", "л.", null, false),
            (0, DayOfWeek.Monday, 15, 45, 17, 30, "Физик.", "л.у.", "6а", false),
            (0, DayOfWeek.Monday, 15, 45, 17, 30, "Физик.", "л.у.", "6б", false),
            (0, DayOfWeek.Monday, 17, 45, 19, 30, "Физик.", "с.у.", null, false),

            (0, DayOfWeek.Tuesday, 7, 30, 10, 15, "Химия", "л.", null, false),
            (0, DayOfWeek.Tuesday, 10, 30, 13, 15, "Матем. I", "л.", null, false),
            (0, DayOfWeek.Tuesday, 13, 45, 16, 30, "Химия", "л.у.", "6а", false),
            (0, DayOfWeek.Tuesday, 13, 45, 16, 30, "Химия", "л.у.", "6б", false),

            (0, DayOfWeek.Wednesday, 9, 30, 13, 15, "ИГ", "л.у.", null, false),
            (0, DayOfWeek.Wednesday, 13, 45, 17, 30, "ЧЕ", "с.у.", null, true),

            (0, DayOfWeek.Friday, 7, 30, 9, 15, "ИГ", "л.", null, false),

            (1, DayOfWeek.Monday, 8, 30, 10, 15, "Прогр.", "л.", null, false),
            (1, DayOfWeek.Monday, 10, 30, 12, 15, "Прогр.", "у.", "6а", false),
            (1, DayOfWeek.Monday, 10, 30, 12, 15, "Прогр.", "у.", "6б", false),
            (1, DayOfWeek.Wednesday, 13, 45, 15, 30, "ООП", "л.", null, false),
            (1, DayOfWeek.Thursday, 11, 30, 13, 15, "Бази данни", "с.у.", null, true),

            (2, DayOfWeek.Tuesday, 8, 30, 11, 15, "Английски", "с.у.", null, false),
            (2, DayOfWeek.Thursday, 14, 45, 16, 30, "История", "л.", null, false),
            (2, DayOfWeek.Friday, 10, 30, 12, 15, "Спорт", "у.", null, true),
        };

        foreach (var sample in samples)
        {
            if (sample.hallIndex >= halls.Count)
                continue;

            var hall = halls[sample.hallIndex];
            db.HallWeeklyClasses.Add(new HallWeeklyClass
            {
                HallId = hall.Id,
                DayOfWeek = sample.day,
                StartTime = new TimeSpan(sample.startH, sample.startM, 0),
                EndTime = new TimeSpan(sample.endH, sample.endM, 0),
                Subject = sample.subject,
                ActivityType = sample.activity,
                StudentGroup = sample.group,
                IsHighlighted = sample.highlight,
            });
        }
    }

    static void SeedAuthUsers(HallPassportDbContext db, AuthService authService)
    {
        var demoUsers = new (string Username, string FullName, UserRole Role, string Department, string? StudentGroup)[]
        {
            ("admin", "Администратор Система", UserRole.Administrator, "Администрация", null),
            ("manager", "Управител на сградата", UserRole.BuildingManager, "Сграден фонд", null),
            ("teacher", "Преподавател Демо", UserRole.Teacher, "Факултет по информатика", null),
            ("student", "Студент Демо 6а", UserRole.Student, "Факултет по информатика", "6а"),
            ("student6b", "Студент Демо 6б", UserRole.Student, "Факултет по информатика", "6б"),
        };

        foreach (var (username, fullName, role, department, studentGroup) in demoUsers)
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
                    StudentGroup = studentGroup,
                };
                user.PasswordHash = authService.HashPassword(user, $"{username}123");
                db.AppUsers.Add(user);
                continue;
            }

            user.FullName = fullName;
            user.Role = role;
            user.Department = department;
            user.StudentGroup = studentGroup;
            if (string.IsNullOrWhiteSpace(user.Email))
                user.Email = $"{username}@university.bg";
            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                user.PasswordHash = authService.HashPassword(user, $"{username}123");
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
