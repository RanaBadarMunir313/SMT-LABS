using Lab10.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab10.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
