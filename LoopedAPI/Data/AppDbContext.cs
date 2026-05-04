using LoopedAPI.Models;
using Microsoft.EntityFrameworkCore;
using LoopedAPI.Utilities.Interceptors;

namespace LoopedAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<StudyGroupListing> GroupListings => Set<StudyGroupListing>();
    public DbSet<UserStudyGroupListing> UserGroupListings => Set<UserStudyGroupListing>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder
            .AddInterceptors(new SoftDeleteInterceptor());
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudyGroupListing>()
            .HasQueryFilter(gl => gl.IsDeleted == false);
    }
}