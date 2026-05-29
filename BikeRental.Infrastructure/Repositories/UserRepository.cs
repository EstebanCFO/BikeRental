using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;
using BikeRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BikeRentalDbContext _context;

    public UserRepository(BikeRentalDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
