using EmsServer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EmsServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<LogInfo> Logs { get; set; }
    public DbSet<Presence> Presences { get; set; }
    public DbSet<WorkShift> Shifts { get; set; }
    public DbSet<EmployeeSetting> EmployeeSetting { get; set; }
}
