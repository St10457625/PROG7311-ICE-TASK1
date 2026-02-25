using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RegICE.Models;

namespace RegICE.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<RegICE.Models.Event> Events { get; set; } = default!;
        public DbSet<RegICE.Models.Roles> Roles { get; set; } = default!;
    }
}
