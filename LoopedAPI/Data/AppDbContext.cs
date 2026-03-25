using LoopedAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LoopedAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Message> Messages => Set<Message>();
}