using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.EndDate)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionEndDate", "EndDate>StartDate");
                t.HasCheckConstraint("Capacity_Between_1_25", "Capacity Between 1 And 25");
            });
            
            builder.HasOne(T=>T.Trainer)
                .WithMany(S => S.Sessions)
                .HasForeignKey(T => T.TrainerID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
