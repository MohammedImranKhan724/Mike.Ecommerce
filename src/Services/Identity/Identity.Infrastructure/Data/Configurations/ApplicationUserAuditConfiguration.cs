using Identity.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class ApplicationUserAuditConfiguration : IEntityTypeConfiguration<ApplicationUserAudit>
{
    public void Configure(EntityTypeBuilder<ApplicationUserAudit> builder)
    {
        builder.ToTable("application_user_audit");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.IpAddress).HasMaxLength(50);
        builder.Property(a => a.UserAgent).HasMaxLength(250);

        builder.HasOne(a => a.ApplicationUser)
            .WithMany(u => u.Audits)
            .HasForeignKey(a => a.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
