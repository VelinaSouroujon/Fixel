using Fixel.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixel.Data.Configurations
{
    public class FixedPricingConfiguration : IEntityTypeConfiguration<FixedPricing>
    {
        public void Configure(EntityTypeBuilder<FixedPricing> builder)
        {
            const int pricingType = (int) PricingType.Fixed;

            builder
                .HasOne(fp => fp.Pricing)
                .WithOne(p => p.FixedPricing)
                .HasForeignKey<FixedPricing>(fp => new { fp.Id, fp.PricingType })
                .HasPrincipalKey<Pricing>(p => new { p.Id, p.PricingType });

            builder
                .ToTable(fp => fp
                    .HasCheckConstraint("CK_FixedPricing_PricingType",
                        $"{nameof(FixedPricing.PricingType)} = {pricingType}"));
        }
    }
}
