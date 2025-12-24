using Lab_15.Models;
using Microsoft.EntityFrameworkCore;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions<ApiDbContext> options)
    : base(options)
    {
    }

    public DbSet<StudentModel> StudentModel { get; set; }
}