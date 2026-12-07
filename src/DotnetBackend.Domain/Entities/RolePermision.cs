using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace DotnetBackend.Domain.Entities;

    public class RolePermission
{
    public Guid RoleId { get; private set; }
    public Role Role { get; private set; } = null!;

    public Guid PermissionId { get; private set; }
    public Permission Permission { get; private set; } = null!;

    private RolePermission() { }

    public RolePermission(Guid roleId, Guid permissionId)
    {
        if (roleId == Guid.Empty)
            throw new ArgumentException("RoleId is required.");

        if (permissionId == Guid.Empty)
            throw new ArgumentException("PermissionId is required.");

        RoleId = roleId;
        PermissionId = permissionId;
    }
    }

