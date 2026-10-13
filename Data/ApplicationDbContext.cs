using Microsoft.EntityFrameworkCore;
using Sondagsskola.Models;


namespace Sondagsskola.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Lesson> Lessons => Set<Lesson>();
}