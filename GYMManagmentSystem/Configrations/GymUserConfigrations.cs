using GYMManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMManagmentSystem.Configrations
{
    public class GymUserConfigrations<T> : IEntityTypeConfiguration<T> where T:GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name).HasColumnType("VARCHAR").HasMaxLength(50);
            builder.Property(X => X.Phone).HasColumnType("VARCHAR").HasMaxLength(11);

            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();

            builder.ComplexProperty(X => X.Address);

            builder.ToTable(
                T =>
                {
                    T.HasCheckConstraint("Email_FormatCheck", "Email Like '_%@_%._%'");
                    T.HasCheckConstraint("Phone_FormateCheck", "LEN(phone)=11 and phone like'010%' or phone like'011%' or phone like'012%' or phone like'015%' ");


                }
                );
        }
    }
}
