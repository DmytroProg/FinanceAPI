using Microsoft.EntityFrameworkCore;
using MyOwnAPIServer.Data;
using MyOwnAPIServer.Models;

namespace MyOwnAPIServer.Controllers;

public class UsersController
{
    private readonly DataContext _context;

    public UsersController(DataContext context)
    {
        _context = context;
    }

    // GET
    public async Task<IEnumerable<User>> GetUsers()
    {
        return await _context.Users.ToArrayAsync();
    }

    public async Task<User?> GetUserById(int id)
    {
        //_context.Users.FirstOrDefaultAsync(u => u.Id == id);
        //_context.Users.SingleOrDefaultAsync(u => u.Id == id);
        return await _context.Users.FindAsync(id);
    }

    // POST
    public async Task<User> AddUser(User user)
    {
        _context.Add(user);

        await _context.SaveChangesAsync();

        return user;
    }
}