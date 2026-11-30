using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T>where T:GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                 .HasColumnType("varChar")
                 .HasMaxLength(50);

            builder.Property(X => X.Phone)
                 .HasColumnType("varChar")
                 .HasMaxLength(11);


            builder.HasIndex(X => X.Phone).IsUnique();
            builder.HasIndex(X => X.Email).IsUnique();

            builder.ComplexProperty(X => X.Address);



            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Check_Email", "Email Like '_%@_%._%'");
                t.HasCheckConstraint("PhoneNumber", "Len(Phone) = 11 AND (Phone Like '010%' or Phone Like '011%'  or Phone Like '012%'  or Phone Like '015%' )  ");
            });
        }
    }
}
