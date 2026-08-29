using Microsoft.EntityFrameworkCore;
using HallPassport.Server.Models;

namespace HallPassport.Server.Data;

public class HallPassportDbContext : DbContext
{
    public HallPassportDbContext(DbContextOptions<HallPassportDbContext> options)
        : base(options) { }

    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<HallFurniture> HallFurniture => Set<HallFurniture>();
    public DbSet<HallEquipment> HallEquipment => Set<HallEquipment>();
    public DbSet<HallScheduleEntry> HallScheduleEntries => Set<HallScheduleEntry>();
    public DbSet<HallStatusRestriction> HallStatusRestrictions => Set<HallStatusRestriction>();
    public DbSet<HallWeeklyScheduleSlot> HallWeeklyScheduleSlots => Set<HallWeeklyScheduleSlot>();
    public DbSet<HallWeeklyClass> HallWeeklyClasses => Set<HallWeeklyClass>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<UserGroup> UserGroups => Set<UserGroup>();
    public DbSet<HallAccessRight> HallAccessRights => Set<HallAccessRight>();
    public DbSet<HallAuthorizedUserGroup> HallAuthorizedUserGroups => Set<HallAuthorizedUserGroup>();
    public DbSet<HallHistoryEntry> HallHistoryEntries => Set<HallHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hall>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoomNumber).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Building).HasMaxLength(100);
            entity.Property(e => e.RoomType).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(40);

            entity.HasOne(e => e.Furniture)
                  .WithOne(f => f.Hall)
                  .HasForeignKey<HallFurniture>(f => f.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Equipment)
                  .WithOne(eq => eq.Hall)
                  .HasForeignKey(eq => eq.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Schedule)
                  .WithOne(s => s.Hall)
                  .HasForeignKey(s => s.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.StatusRestrictions)
                  .WithOne(r => r.Hall)
                  .HasForeignKey(r => r.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.History)
                  .WithOne(h => h.Hall)
                  .HasForeignKey(h => h.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.WeeklyAvailability)
                  .WithOne(s => s.Hall)
                  .HasForeignKey(s => s.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.WeeklyClasses)
                  .WithOne(c => c.Hall)
                  .HasForeignKey(c => c.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.AccessRights)
                  .WithOne(r => r.Hall)
                  .HasForeignKey(r => r.HallId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.AuthorizedUserGroups)
                  .WithOne(r => r.Hall)
                  .HasForeignKey(r => r.HallId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HallFurniture>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FurnitureCondition).HasMaxLength(200);
        });

        modelBuilder.Entity<HallEquipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EquipmentType).HasMaxLength(100);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Condition).HasMaxLength(100);
        });

        modelBuilder.Entity<HallScheduleEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReservationStatus).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Teacher).HasMaxLength(200);
            entity.Property(e => e.Subject).HasMaxLength(300);
            entity.Property(e => e.StudentGroup).HasMaxLength(100);
            entity.Property(e => e.ActivityType).HasMaxLength(100);
        });

        modelBuilder.Entity<HallStatusRestriction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(40);
        });

        modelBuilder.Entity<HallHistoryEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).HasMaxLength(200);
            entity.Property(e => e.PerformedBy).HasMaxLength(200);
        });

        modelBuilder.Entity<HallWeeklyScheduleSlot>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Note).HasMaxLength(500);
        });

        modelBuilder.Entity<HallWeeklyClass>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Subject).HasMaxLength(200);
            entity.Property(e => e.ActivityType).HasMaxLength(50);
            entity.Property(e => e.StudentGroup).HasMaxLength(50);
            entity.Property(e => e.Teacher).HasMaxLength(200);

            entity.HasOne(e => e.CreatedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.CreatedByUserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(40);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.StudentGroup).HasMaxLength(50);
        });

        modelBuilder.Entity<UserGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<HallAccessRight>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AccessMode).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(500);

            entity.HasOne(r => r.User)
                  .WithMany(u => u.AccessRights)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HallAuthorizedUserGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CanReserve).HasDefaultValue(true);

            entity.HasOne(r => r.UserGroup)
                  .WithMany(g => g.AuthorizedHalls)
                  .HasForeignKey(r => r.UserGroupId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
