using Identity.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class ApplicationUserInstallationConfiguration : IEntityTypeConfiguration<ApplicationUserInstallation>
{
    public void Configure(EntityTypeBuilder<ApplicationUserInstallation> builder)
    {
        builder.ToTable("application_user_installation");

        builder.HasKey(i => i.Id);
        builder.HasIndex(i => i.RefreshTokenHash);

        builder.HasOne(i => i.ApplicationUser)
            .WithMany(u => u.Installations)
            .HasForeignKey(i => i.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
