using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Gym.Entities;

namespace MVC_Gym.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                   .HasColumnType("varchar(50)")
                   .HasMaxLength(50);

            builder.Property(u => u.Phone)
                   .HasColumnType("varchar(11)")
                   .HasMaxLength(11);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint($"CK_{typeof(T).Name}_Email", "Email LIKE '_%@_%._%'");
                tb.HasCheckConstraint($"CK_{typeof(T).Name}_Phone", "LEN(Phone) = 11 AND Phone LIKE '01[0125]%'");
            });

            builder.ComplexProperty(u => u.Address);
        }
    }
}
