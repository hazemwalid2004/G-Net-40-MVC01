using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Dbcontext
{
    public class GYMDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"Server=.;DataBase=GYM;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        #region DBset
        public DbSet<Plan> plans { get; set; }
        #endregion
        #region OnModelCreating
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new Configirations.PlanConfigiration());
        }
        #endregion
    }
}
