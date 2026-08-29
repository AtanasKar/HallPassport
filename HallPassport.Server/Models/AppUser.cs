namespace HallPassport.Server.Models;

/// <summary>
/// Section 12/13 (admin): minimal user entity.
/// This project currently stores most admin fields as strings on Hall,
/// but we need users to support access rights and audit/history.
/// </summary>
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Student;
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }

    /// <summary>Academic group for students only (e.g. 6а / 6б).</summary>
    public string? StudentGroup { get; set; }

    public List<HallAccessRight> AccessRights { get; set; } = [];
    public List<HallAuthorizedUserGroup> AuthorizedGroups { get; set; } = [];
}

