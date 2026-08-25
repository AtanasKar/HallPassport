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

builder.Services.AddSingleton<AuthService>();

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

app.MapDefaultEndpoints();
app.UseFileServer();

app.Run();

record LoginRequest(string Username, string Password);
