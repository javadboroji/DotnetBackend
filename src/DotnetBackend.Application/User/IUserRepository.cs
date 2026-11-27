using DotnetBackend.Application.Identity.Models;
using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Identity.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);

    Task UpdateAsync(User request);
}