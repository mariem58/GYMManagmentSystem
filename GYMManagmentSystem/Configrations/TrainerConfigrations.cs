using GYMManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMManagmentSystem.Configrations
{
    public class TrainerConfigrations : GymUserConfigrations<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()");
            base.Configure(builder);            
        }
    }
}
