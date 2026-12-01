using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC2Updated.Entities;

namespace MVC2Updated.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("PlanDurationCheck", "Duration between 1 and 365 ");
            });
        }
    }
}
