using Microsoft.EntityFrameworkCore;
using MyOwnAPIServer.Models;

namespace MyOwnAPIServer.Data;

public class DataContext : DbContext
{
    public DataContext()
    {
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FinanceDB;Integrated Security=True");
    }

    public DbSet<User> Users { get; set; }
}