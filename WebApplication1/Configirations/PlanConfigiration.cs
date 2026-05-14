using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Configirations
{
    public class PlanConfigiration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(n => n.Name)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            builder.Property(n => n.Description)
                .HasMaxLength(300);
            builder.Property(n => n.Price)
                .HasPrecision(10, 2);
            builder.Property(n => n.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(n =>
            {
                n.HasCheckConstraint("PlanDurationCheck", "DurationDays Between 1 and 365");
            });
        }
    }
}
