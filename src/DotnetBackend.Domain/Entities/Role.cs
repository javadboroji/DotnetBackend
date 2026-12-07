namespace DotnetBackend.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    public ICollection<RolePermission> RolePermissions { get; private set; }
    = new List<RolePermission>();
    private Role() { } // For EF Core

    public Role(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.");

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

}