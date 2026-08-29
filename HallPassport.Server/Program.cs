using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using HallPassport.Server.Data;
using HallPassport.Server.Models;
using HallPassport.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("HallPassportDb")
    ?? "Server=localhost;Port=3306;Database=hallpassport;User=root;Password=;";

builder.Services.AddDbContext<HallPassportDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
builder.Services.AddSingleton<AuthService>();
builder.Services.AddScoped<EmailService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "HallPassportDevSecretKey_ChangeInProduction!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "HallPassport";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "HallPassport";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = ClaimTypes.Role,
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HallPassportDbContext>();
    var authService = scope.ServiceProvider.GetRequiredService<AuthService>();
    try
    {
        db.Database.Migrate();
        SampleHalls.Seed(db, authService);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Database init/seed failed: {Message}", ex.Message);
    }
}

app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");

api.MapPost("/auth/login", async (LoginRequest request, HallPassportDbContext db, AuthService authService) =>
{
    var username = request.Username.Trim();
    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(request.Password))
        return Results.BadRequest(new { message = "Моля, въведи потребителско име и парола." });

    var user = await db.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
    if (user is null || !authService.VerifyPassword(user, request.Password))
        return Results.Unauthorized();

    var token = authService.CreateToken(user);
    return Results.Ok(new
    {
        token,
        user = AuthService.ToDto(user),
    });
});

api.MapGet("/auth/me", (ClaimsPrincipal principal, HallPassportDbContext db) =>
{
    var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(userIdClaim, out var userId))
        return Results.Unauthorized();

    var user = db.AppUsers.AsNoTracking().FirstOrDefault(u => u.Id == userId);
    return user is null ? Results.Unauthorized() : Results.Ok(AuthService.ToDto(user));
}).RequireAuthorization();

// List halls (lightweight — no nested collections)
api.MapGet("/halls", async (HallPassportDbContext db) =>
    await db.Halls
        .AsNoTracking()
        .Select(h => new
        {
            h.Id,
            h.RoomNumber,
            h.Name,
            h.Building,
            h.Floor,
            h.MaxCapacity,
            Status = h.Status.ToString(),
            h.RoomType,
            h.Description
        })
        .ToListAsync());

// Single hall with full details
api.MapGet("/halls/{id:int}", async (int id, HallPassportDbContext db) =>
{
    var hall = await db.Halls
        .AsNoTracking()
        .Include(h => h.Furniture)
        .Include(h => h.Equipment)
        .Include(h => h.Schedule)
        .Include(h => h.StatusRestrictions)
        .Include(h => h.WeeklyAvailability)
        .Include(h => h.WeeklyClasses)
        .Include(h => h.AccessRights)
        .Include(h => h.AuthorizedUserGroups)
        .Include(h => h.History)
        .FirstOrDefaultAsync(h => h.Id == id);

    if (hall is null)
        return Results.NotFound();

    return Results.Ok(new
    {
        hall.Id,
        hall.RoomNumber,
        hall.Name,
        hall.Building,
        hall.Floor,
        hall.RoomType,
        hall.FacultyOrDepartment,
        hall.ResponsiblePerson,
        hall.Description,

        hall.MaxCapacity,
        hall.RecommendedCapacity,
        hall.SeatingPlaces,
        hall.WorkStations,
        hall.ComputerStations,
        hall.Purpose,
        hall.AllowedActivityTypes,
        hall.SuitableForLectures,
        hall.SuitableForExercises,
        hall.SuitableForExams,
        hall.SuitableForLabWork,
        hall.SuitableForMeetingsAndEvents,

        Furniture = hall.Furniture is null ? null : new
        {
            hall.Furniture.HasTeacherDesk,
            hall.Furniture.HasStudentDesks,
            hall.Furniture.HasCabinets,
            hall.Furniture.HasWardrobes,
            hall.Furniture.HasBookShelves,
            hall.Furniture.HasWhiteboard,
            hall.Furniture.HasChalkboard,
            hall.Furniture.FurnitureIsMovable,
            hall.Furniture.FurnitureCondition,
        },

        Equipment = hall.Equipment.Select(e => new
        {
            e.Id,
            e.EquipmentType,
            e.Brand,
            e.Model,
            e.Quantity,
            e.Condition,
            e.Notes
        }),

        hall.HasInternet,
        hall.HasWiredNetwork,
        hall.HasWifi,
        hall.WifiNetworkName,

        Status = hall.Status.ToString(),
        hall.UnavailabilityReason,
        hall.RestrictionStart,
        hall.RestrictionEnd,
        hall.ExpectedRestorationDate,
        hall.StatusNote,

        Schedule = hall.Schedule.Select(s => new
        {
            s.Id,
            s.StartTime,
            s.EndTime,
            s.IsRecurring,
            s.RecurrencePattern,
            s.Teacher,
            s.Subject,
            s.StudentGroup,
            s.ActivityType,
            s.ReservationPurpose,
            ReservationStatus = s.ReservationStatus.ToString(),
            s.CreatedBy,
            s.RequiresAdminApproval,
            s.ChangeOrCancelReason,
            s.CreatedAt
        }),

        WeeklyAvailability = hall.WeeklyAvailability.Select(s => new
        {
            s.Id,
            DayOfWeek = s.DayOfWeek.ToString(),
            s.StartTime,
            s.EndTime,
            s.IsAvailable,
            s.Note,
        }),

        WeeklyClasses = hall.WeeklyClasses.Select(c => new
        {
            c.Id,
            DayOfWeek = c.DayOfWeek.ToString(),
            c.StartTime,
            c.EndTime,
            c.Subject,
            c.ActivityType,
            c.StudentGroup,
            c.Teacher,
            c.IsHighlighted,
            c.CreatedByUserId,
        }),

        AccessRights = hall.AccessRights.Select(r => new
        {
            r.Id,
            r.AccessMode,
            r.ReservationPriority,
            r.CanReserve,
            r.Note
        }),

        AuthorizedUserGroups = hall.AuthorizedUserGroups.Select(r => new
        {
            r.Id,
            r.Priority,
            r.CanReserve,
            UserGroupId = r.UserGroupId
        }),

        StatusRestrictions = hall.StatusRestrictions.Select(r => new
        {
            r.Id,
            Status = r.Status.ToString(),
            r.Reason,
            r.StartDate,
            r.EndDate,
            r.ExpectedRestoration,
            r.Note,
            r.CreatedBy,
            r.CreatedAt
        }),

        hall.OwnerUnit,
        hall.MateriallyResponsiblePerson,
        hall.InventoryNumbers,
        hall.UsageRules,
        hall.WorkingHours,
        hall.AccessMode,
        hall.RequiresKeyOrCard,
        hall.AuthorizedPersons,
        hall.ReservationPriority,
        hall.AllowedUserGroups,
        hall.InternalNotes,
        hall.LastModifiedBy,

        History = hall.History.Select(h => new
        {
            h.Id,
            h.Action,
            h.Details,
            h.PerformedBy,
            h.PerformedAt
        }),

        hall.CreatedAt,
        hall.UpdatedAt,
    });
});

api.MapPost("/halls/{id:int}/weekly-classes", async (
    int id,
    AddWeeklyClassRequest request,
    HallPassportDbContext db,
    ClaimsPrincipal principal,
    EmailService emailService) =>
{
    var hall = await db.Halls.FirstOrDefaultAsync(h => h.Id == id);
    if (hall is null)
        return Results.NotFound(new { message = "Залата не е намерена." });

    if (string.IsNullOrWhiteSpace(request.Subject))
        return Results.BadRequest(new { message = "Моля, въведи име на занятието." });

    if (!Enum.TryParse<DayOfWeek>(request.DayOfWeek, ignoreCase: true, out var dayOfWeek)
        || dayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
    {
        return Results.BadRequest(new { message = "Избери валиден учебен ден (пн–пт)." });
    }

    if (!TimeSpan.TryParse(request.StartTime, out var startTime)
        || !TimeSpan.TryParse(request.EndTime, out var endTime)
        || endTime <= startTime)
    {
        return Results.BadRequest(new { message = "Невалиден часови диапазон." });
    }

    var group = string.IsNullOrWhiteSpace(request.StudentGroup) ? null : request.StudentGroup.Trim();
    if (group is not null && group is not ("6а" or "6б"))
        return Results.BadRequest(new { message = "Групата трябва да е 6а, 6б или и двете." });

    var overlap = await db.HallWeeklyClasses.AnyAsync(c =>
        c.HallId == id
        && c.DayOfWeek == dayOfWeek
        && c.StartTime < endTime
        && c.EndTime > startTime
        && (group == null || c.StudentGroup == null || c.StudentGroup == group));

    if (overlap)
        return Results.Conflict(new { message = "В този интервал вече има занятие за залата." });

    var teacherName = principal.FindFirstValue(ClaimTypes.GivenName)
        ?? principal.FindFirstValue(ClaimTypes.Name)
        ?? "Преподавател";

    var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(userIdClaim, out var userId))
        return Results.Unauthorized();

    var entry = new HallWeeklyClass
    {
        HallId = id,
        DayOfWeek = dayOfWeek,
        StartTime = startTime,
        EndTime = endTime,
        Subject = request.Subject.Trim(),
        ActivityType = string.IsNullOrWhiteSpace(request.ActivityType) ? null : request.ActivityType.Trim(),
        StudentGroup = group,
        Teacher = teacherName,
        IsHighlighted = true,
        CreatedByUserId = userId,
    };

    db.HallWeeklyClasses.Add(entry);
    await db.SaveChangesAsync();

    var hallLabel = FormatHallLabel(hall);
    var whenLabel = FormatClassWhen(entry.DayOfWeek, entry.StartTime, entry.EndTime);
    var activity = string.IsNullOrWhiteSpace(entry.ActivityType) ? "" : $" ({entry.ActivityType})";
    var groupLabel = entry.StudentGroup ?? "6а и 6б";
    await emailService.NotifyStudentGroupsAsync(
        ResolveNotifiedGroups(entry.StudentGroup),
        $"Ново занятие: {entry.Subject}{activity}",
        $"Добавено е ново занятие в разписанието.\n\n" +
        $"Занятие: {entry.Subject}{activity}\n" +
        $"Зала: {hallLabel}\n" +
        $"Време: {whenLabel}\n" +
        $"Група: {groupLabel}\n" +
        $"Преподавател: {entry.Teacher ?? "—"}\n\n" +
        $"Това е автоматично съобщение от системата „Паспорт на залите“.");

    return Results.Created($"/api/halls/{id}/weekly-classes/{entry.Id}", new
    {
        entry.Id,
        DayOfWeek = entry.DayOfWeek.ToString(),
        entry.StartTime,
        entry.EndTime,
        entry.Subject,
        entry.ActivityType,
        entry.StudentGroup,
        entry.Teacher,
        entry.IsHighlighted,
        entry.CreatedByUserId,
    });
}).RequireAuthorization(policy =>
    policy.RequireRole(
        nameof(UserRole.Teacher),
        nameof(UserRole.BuildingManager),
        nameof(UserRole.Administrator)));

api.MapDelete("/halls/{hallId:int}/weekly-classes/{classId:int}", async (
    int hallId,
    int classId,
    HallPassportDbContext db,
    ClaimsPrincipal principal,
    EmailService emailService) =>
{
    var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(userIdClaim, out var userId))
        return Results.Unauthorized();

    var entry = await db.HallWeeklyClasses.FirstOrDefaultAsync(c => c.Id == classId && c.HallId == hallId);
    if (entry is null)
        return Results.NotFound(new { message = "Занятието не е намерено." });

    var isAdmin = principal.IsInRole(nameof(UserRole.Administrator));
    var isManager = principal.IsInRole(nameof(UserRole.BuildingManager));
    var cancelledByStaff = isAdmin || isManager;
    if (!cancelledByStaff && (entry.CreatedByUserId is null || entry.CreatedByUserId != userId))
        return Results.Forbid();

    var hall = await db.Halls.AsNoTracking().FirstOrDefaultAsync(h => h.Id == hallId);
    var hallLabel = hall is null ? $"зала #{hallId}" : FormatHallLabel(hall);
    var whenLabel = FormatClassWhen(entry.DayOfWeek, entry.StartTime, entry.EndTime);
    var activity = string.IsNullOrWhiteSpace(entry.ActivityType) ? "" : $" ({entry.ActivityType})";
    var groupLabel = entry.StudentGroup ?? "6а и 6б";
    var subjectName = entry.Subject;
    var notifiedGroups = ResolveNotifiedGroups(entry.StudentGroup);
    var createdByUserId = entry.CreatedByUserId;
    var cancelledBy =
        principal.FindFirstValue(ClaimTypes.GivenName)
        ?? principal.FindFirstValue(ClaimTypes.Name)
        ?? (isAdmin ? "Администратор" : isManager ? "Управител" : "Преподавател");

    db.HallWeeklyClasses.Remove(entry);
    await db.SaveChangesAsync();

    var studentBody =
        $"Премахнато е занятие от разписанието.\n\n" +
        $"Занятие: {subjectName}{activity}\n" +
        $"Зала: {hallLabel}\n" +
        $"Време: {whenLabel}\n" +
        $"Група: {groupLabel}\n\n" +
        $"Това е автоматично съобщение от системата „Паспорт на залите“.";

    await emailService.NotifyStudentGroupsAsync(
        notifiedGroups,
        $"Отменено занятие: {subjectName}{activity}",
        studentBody);

    // When manager/admin cancels a class, also notify the teacher who created it.
    if (cancelledByStaff && createdByUserId is int teacherId && teacherId != userId)
    {
        await emailService.NotifyUserByIdAsync(
            teacherId,
            $"Отменено занятие: {subjectName}{activity}",
            $"Занятие, което сте добавили, беше отменено от {cancelledBy}.\n\n" +
            $"Занятие: {subjectName}{activity}\n" +
            $"Зала: {hallLabel}\n" +
            $"Време: {whenLabel}\n" +
            $"Група: {groupLabel}\n\n" +
            $"Това е автоматично съобщение от системата „Паспорт на залите“.");
    }

    return Results.NoContent();
}).RequireAuthorization(policy =>
    policy.RequireRole(
        nameof(UserRole.Teacher),
        nameof(UserRole.BuildingManager),
        nameof(UserRole.Administrator)));

api.MapPost("/halls/{id:int}/restrictions", async (
    int id,
    AddRestrictionRequest request,
    HallPassportDbContext db,
    ClaimsPrincipal principal,
    EmailService emailService) =>
{
    var hall = await db.Halls
        .Include(h => h.StatusRestrictions)
        .FirstOrDefaultAsync(h => h.Id == id);
    if (hall is null)
        return Results.NotFound(new { message = "Залата не е намерена." });

    if (string.IsNullOrWhiteSpace(request.Reason))
        return Results.BadRequest(new { message = "Моля, въведи причина за забраната." });

    var mode = (request.Mode ?? "").Trim().ToLowerInvariant();
    DateTime startDate;
    DateTime endDate;

    if (mode == "fullday")
    {
        if (!DateOnly.TryParse(request.StartDate, out var startDay))
            return Results.BadRequest(new { message = "Невалидна начална дата." });

        var endDay = DateOnly.TryParse(request.EndDate, out var parsedEnd) ? parsedEnd : startDay;
        if (endDay < startDay)
            return Results.BadRequest(new { message = "Крайната дата трябва да е след началната." });

        startDate = startDay.ToDateTime(TimeOnly.MinValue);
        endDate = endDay.ToDateTime(new TimeOnly(23, 59, 59));
    }
    else if (mode == "timerange")
    {
        if (!DateOnly.TryParse(request.StartDate, out var day))
            return Results.BadRequest(new { message = "Невалидна дата." });

        if (!TimeSpan.TryParse(request.StartTime, out var startTime)
            || !TimeSpan.TryParse(request.EndTime, out var endTime)
            || endTime <= startTime)
        {
            return Results.BadRequest(new { message = "Невалиден часови диапазон." });
        }

        startDate = day.ToDateTime(TimeOnly.FromTimeSpan(startTime));
        endDate = day.ToDateTime(TimeOnly.FromTimeSpan(endTime));
    }
    else
    {
        return Results.BadRequest(new { message = "Избери режим: цели дни или часов диапазон." });
    }

    var createdBy = principal.FindFirstValue(ClaimTypes.GivenName)
        ?? principal.FindFirstValue(ClaimTypes.Name)
        ?? "Управител";

    var restriction = new HallStatusRestriction
    {
        HallId = id,
        Status = HallStatus.TemporarilyUnavailable,
        Reason = request.Reason.Trim(),
        StartDate = startDate,
        EndDate = endDate,
        ExpectedRestoration = endDate,
        Note = mode == "fullday" ? "Забрана за цели дни" : "Забрана за часов диапазон",
        CreatedBy = createdBy,
        CreatedAt = DateTime.UtcNow,
    };

    db.HallStatusRestrictions.Add(restriction);
    hall.StatusRestrictions.Add(restriction);
    HallStatusHelper.RefreshOperationalStatus(hall, hall.StatusRestrictions);
    hall.UpdatedAt = DateTime.UtcNow;
    hall.LastModifiedBy = createdBy;
    await db.SaveChangesAsync();

    var weeklyClasses = await db.HallWeeklyClasses
        .AsNoTracking()
        .Where(c => c.HallId == id)
        .ToListAsync();
    var affected = FindClassesOverlappingRestriction(weeklyClasses, startDate, endDate);

    if (affected.Count > 0)
    {
        var hallLabel = FormatHallLabel(hall);
        var restrictionWhen = $"{startDate:dd.MM.yyyy HH:mm} – {endDate:dd.MM.yyyy HH:mm}";
        var classLines = string.Join(
            "\n",
            affected.Select(c =>
            {
                var activity = string.IsNullOrWhiteSpace(c.ActivityType) ? "" : $" ({c.ActivityType})";
                var group = c.StudentGroup ?? "6а и 6б";
                return $"- {c.Subject}{activity}, {FormatClassWhen(c.DayOfWeek, c.StartTime, c.EndTime)}, група {group}";
            }));

        var mailSubject = $"Зала недостъпна: {hallLabel}";
        var mailBody =
            $"Залата е маркирана като временно недостъпна (профилактика / забрана) в период, " +
            $"който се застъпва със занятия от седмичното разписание.\n\n" +
            $"Зала: {hallLabel}\n" +
            $"Период на ограничението: {restrictionWhen}\n" +
            $"Причина: {restriction.Reason}\n" +
            $"Въведено от: {createdBy}\n\n" +
            $"Засегнати занятия:\n{classLines}\n\n" +
            $"Това е автоматично съобщение от системата „Паспорт на залите“.";

        var groups = affected
            .SelectMany(c => ResolveNotifiedGroups(c.StudentGroup))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var teacherIds = affected
            .Where(c => c.CreatedByUserId is not null)
            .Select(c => c.CreatedByUserId!.Value)
            .Distinct()
            .ToList();

        await emailService.NotifyStudentsAndUsersAsync(groups, teacherIds, mailSubject, mailBody);
    }

    return Results.Created($"/api/halls/{id}/restrictions/{restriction.Id}", new
    {
        restriction.Id,
        Status = restriction.Status.ToString(),
        restriction.Reason,
        restriction.StartDate,
        restriction.EndDate,
        restriction.ExpectedRestoration,
        restriction.Note,
        restriction.CreatedBy,
        restriction.CreatedAt,
        HallStatus = hall.Status.ToString(),
    });
}).RequireAuthorization(policy =>
    policy.RequireRole(nameof(UserRole.BuildingManager), nameof(UserRole.Administrator)));

api.MapDelete("/halls/{hallId:int}/restrictions/{restrictionId:int}", async (
    int hallId,
    int restrictionId,
    HallPassportDbContext db,
    ClaimsPrincipal principal) =>
{
    var hall = await db.Halls
        .Include(h => h.StatusRestrictions)
        .FirstOrDefaultAsync(h => h.Id == hallId);
    if (hall is null)
        return Results.NotFound(new { message = "Залата не е намерена." });

    var restriction = hall.StatusRestrictions.FirstOrDefault(r => r.Id == restrictionId);
    if (restriction is null)
        return Results.NotFound(new { message = "Ограничението не е намерено." });

    db.HallStatusRestrictions.Remove(restriction);
    hall.StatusRestrictions.Remove(restriction);
    HallStatusHelper.RefreshOperationalStatus(hall, hall.StatusRestrictions);
    hall.UpdatedAt = DateTime.UtcNow;
    hall.LastModifiedBy = principal.FindFirstValue(ClaimTypes.GivenName)
        ?? principal.FindFirstValue(ClaimTypes.Name)
        ?? "Управител";
    await db.SaveChangesAsync();

    return Results.Ok(new { hallStatus = hall.Status.ToString() });
}).RequireAuthorization(policy =>
    policy.RequireRole(nameof(UserRole.BuildingManager), nameof(UserRole.Administrator)));

app.MapDefaultEndpoints();
app.UseFileServer();

app.Run();

static IReadOnlyList<string> ResolveNotifiedGroups(string? studentGroup) =>
    string.IsNullOrWhiteSpace(studentGroup) ? ["6а", "6б"] : [studentGroup.Trim()];

static List<HallWeeklyClass> FindClassesOverlappingRestriction(
    IEnumerable<HallWeeklyClass> classes,
    DateTime restrictionStart,
    DateTime restrictionEnd)
{
    var affected = new Dictionary<int, HallWeeklyClass>();
    var cursor = restrictionStart.Date;
    var last = restrictionEnd.Date;

    while (cursor <= last)
    {
        if (cursor.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
        {
            var isFirst = cursor == restrictionStart.Date;
            var isLast = cursor == restrictionEnd.Date;
            var windowStart = isFirst ? restrictionStart.TimeOfDay : TimeSpan.Zero;
            var windowEnd = isLast ? restrictionEnd.TimeOfDay : new TimeSpan(23, 59, 59);

            if (windowEnd > windowStart)
            {
                foreach (var entry in classes.Where(c => c.DayOfWeek == cursor.DayOfWeek))
                {
                    if (entry.StartTime < windowEnd && entry.EndTime > windowStart)
                        affected[entry.Id] = entry;
                }
            }
        }

        cursor = cursor.AddDays(1);
    }

    return affected.Values.ToList();
}

static string FormatHallLabel(Hall hall)
{
    var room = string.IsNullOrWhiteSpace(hall.RoomNumber) ? hall.Name : hall.RoomNumber;
    return string.IsNullOrWhiteSpace(hall.Building) ? room : $"{hall.Building}, {room}";
}

static string FormatClassWhen(DayOfWeek day, TimeSpan start, TimeSpan end)
{
    var dayBg = day switch
    {
        DayOfWeek.Monday => "понеделник",
        DayOfWeek.Tuesday => "вторник",
        DayOfWeek.Wednesday => "сряда",
        DayOfWeek.Thursday => "четвъртък",
        DayOfWeek.Friday => "петък",
        DayOfWeek.Saturday => "събота",
        _ => "неделя",
    };
    return $"{dayBg} {FormatClock(start)}–{FormatClock(end)}";
}

static string FormatClock(TimeSpan time) =>
    $"{(int)time.TotalHours:D2}:{time.Minutes:D2}";

record LoginRequest(string Username, string Password);

record AddWeeklyClassRequest(
    string DayOfWeek,
    string StartTime,
    string EndTime,
    string Subject,
    string? ActivityType,
    string? StudentGroup);

record AddRestrictionRequest(
    string Mode,
    string StartDate,
    string? EndDate,
    string? StartTime,
    string? EndTime,
    string Reason);
