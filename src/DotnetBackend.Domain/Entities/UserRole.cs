namespace DotnetBackend.Domain.Entities;

public class UserRole
{
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Guid RoleId { get; private set; }
    public Role Role { get; private set; } = null!;

    private UserRole() { }

    public UserRole(Guid userId, Guid roleId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required.");

        if (roleId == Guid.Empty)
            throw new ArgumentException("RoleId is required.");

        UserId = userId;
        RoleId = roleId;
    }
}