using Gym.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Configurations
{
    public class MemberConfiguration :GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Member> builder)
        {

            base.Configure(builder);
            builder.Property(X => X.CreatedAt)
                .HasColumnName("JoinedDate")
                .HasDefaultValueSql("GETDATE()");


        }
    }


}
