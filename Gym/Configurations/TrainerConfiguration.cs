using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class TrainerConfiguration:GymUserConfiguration<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure (EntityTypeBuilder<Trainer> builder)
        {
            base.Configure (builder);


            builder.Property(X => X.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
