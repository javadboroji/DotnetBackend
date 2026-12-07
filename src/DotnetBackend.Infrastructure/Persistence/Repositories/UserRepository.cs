using DotnetBackend.Application.Identity.Interfaces;
using DotnetBackend.Application.Identity.Models;
using DotnetBackend.Domain.Entities;
using DotnetBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace DotnetBackend.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Users
            .Include(x=>x.UserRoles)
             .ThenInclude(x=>x.Role)
             .ThenInclude(x=>x.RolePermissions)
             .ThenInclude(x=>x.Permission)
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail);
    }

    public async Task AddAsync(User user,Guid roleId)
    {
        await _context.Users.AddAsync(user);

        var userRole = new UserRole(user.Id, roleId);

        await _context.UserRoles.AddAsync(userRole);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        await _context.SaveChangesAsync();
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId)
    {
        var userRole = new UserRole(userId, roleId);

        await _context.UserRoles.AddAsync(userRole);
        await _context.SaveChangesAsync();
    }
}