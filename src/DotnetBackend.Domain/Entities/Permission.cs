using System;
using System.Collections.Generic;
using System.Text;

namespace DotnetBackend.Domain.Entities;

    public class Permission
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }

    public string? Description { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<RolePermission> RolePermissions { get; private set; }
        = new List<RolePermission>();

    private Permission() { }

    public Permission(string name ,string? description=null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Permission name is required.");

        Name = name.Trim();

        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
}

