using ExamPortal.Api.Entities;

namespace ExamPortal.Api.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email);
    Task<AppUser?> GetByIdAsync(int userId);
}
