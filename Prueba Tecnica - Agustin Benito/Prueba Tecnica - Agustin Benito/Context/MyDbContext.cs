using Microsoft.EntityFrameworkCore;

namespace Prueba_Tecnica___Agustin_Benito.Context
{
    public class MyDbContext : DbContext 
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }


        public DbSet<Models.Users> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.Users>()
                .HasIndex(u => u.UserNameSensitive)
                .IsUnique();
        }
    }
}
