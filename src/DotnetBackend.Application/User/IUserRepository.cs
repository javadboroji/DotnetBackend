using DotnetBackend.Application.Identity.Models;
using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Identity.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user, Guid roleId);

    Task UpdateAsync(User request);

    Task AssignRoleAsync(Guid userId, Guid roleId);
}