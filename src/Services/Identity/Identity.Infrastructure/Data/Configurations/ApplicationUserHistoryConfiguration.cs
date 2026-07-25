using Identity.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Data.Configurations;

public class ApplicationUserHistoryConfiguration : IEntityTypeConfiguration<ApplicationUserHistory>
{
    public void Configure(EntityTypeBuilder<ApplicationUserHistory> builder)
    {
        builder.ToTable("application_user_history");

        builder.HasKey(h => h.Id);

        builder.HasOne(h => h.ApplicationUser)
            .WithMany(u => u.PasswordHistory)
            .HasForeignKey(h => h.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
