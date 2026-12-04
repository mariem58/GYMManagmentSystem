using GYMManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Xml.Xsl;

namespace GYMManagmentSystem.Configrations
{
    public class SessionConfigrations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(T => 
           { T.HasCheckConstraint("Session_CapacityCheck", "Capacity between 1 AND 25");
             T.HasCheckConstraint("Session_StartEndDateCheck", "EndDate > StartDate ");
           }
           );
            builder.HasOne(s => s.Trainer)
                .WithMany(T => T.Sessions)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
