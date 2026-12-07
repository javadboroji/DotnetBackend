using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.IRoleRepository;
public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string name);
}