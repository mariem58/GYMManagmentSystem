using GYMManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMManagmentSystem.Configrations
{
    public class MembershipConfigrations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(MS => MS.Plan)
                .WithMany(P => P.PlanSubscriptions)
                .HasForeignKey(MS=>MS.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasKey(x => x.Id);
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(MS => MS.Member)
                .WithMany(M => M.Membersubscriptions)
                .HasForeignKey(MS=>MS.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(X => X.status);
        }
    }
}
