using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Gym.Entities;

namespace MVC_Gym.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(s => s.Trainer)
                   .WithMany(t => t.Sessions)
                   .HasForeignKey(s => s.TrainerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Session_Capacity", "Capacity BETWEEN 1 AND 25");
                tb.HasCheckConstraint("CK_Session_Dates", "EndDate > StartDate");
            });
        }
    }
}
