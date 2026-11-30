using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(X => X.CreatedAt)
          .HasColumnName("JoinedDate")
          .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Member)
                .WithMany(x => x.MemberSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x => x.Plan)
                .WithMany(x => x.PlanSubscription)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
