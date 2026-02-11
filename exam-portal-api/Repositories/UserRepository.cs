using ExamPortal.Api.Data;
using ExamPortal.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<AppUser?> GetByEmailAsync(string email)
        => _db.Users.FirstOrDefaultAsync(x => x.Email == email && x.IsActive);

    public Task<AppUser?> GetByIdAsync(int userId)
        => _db.Users.FirstOrDefaultAsync(x => x.UserId == userId && x.IsActive);
}
