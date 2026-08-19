namespace HallPassport.Server.Models;

/// <summary>
/// Section 12: group of users (students/staff/guest/etc.)
/// </summary>
public class UserGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<HallAuthorizedUserGroup> AuthorizedHalls { get; set; } = [];
}

