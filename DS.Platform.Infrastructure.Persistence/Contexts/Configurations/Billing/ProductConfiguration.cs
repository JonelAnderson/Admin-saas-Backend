using DS.Platform.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DS.Platform.Infrastructure.Persistence.Contexts.Configurations.Billing
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", "Billing");
            builder.Property(x => x.Code).HasMaxLength(32);
            builder.Property(x => x.Name).HasMaxLength(100);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.Icon).HasMaxLength(50);
            builder.Property(x => x.CompaniesLabel).HasMaxLength(40);
            builder.Property(x => x.UsersLabel).HasMaxLength(40);
            builder.Property(x => x.BranchesLabel).HasMaxLength(40);
            builder.Property(x => x.ApiMode).HasConversion<int>();
            // Código único entre los productos no borrados (uno borrado libera su código).
            builder.HasIndex(x => x.Code).IsUnique().HasFilter("\"IsDeleted\" = false");
        }
    }
}
