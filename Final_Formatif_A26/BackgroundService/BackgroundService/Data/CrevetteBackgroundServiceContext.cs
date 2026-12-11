using MonBackgroundService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MonBackgroundService.Data;

public class CrevetteBackgroundServiceContext(DbContextOptions<CrevetteBackgroundServiceContext> options) : IdentityDbContext(options)
{
    public DbSet<Crevette> Crevettes { get; set; } = default!;

    public DbSet<CompteUsager> CompteUsagers { get; set; } = default!;
    
}