using Fixel.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixel.Data.Configurations
{
    public class HourlyPricingConfiguration : IEntityTypeConfiguration<HourlyPricing>
    {
        public void Configure(EntityTypeBuilder<HourlyPricing> builder)
        {
            const int pricingType = (int)PricingType.Hourly;

            builder
                .HasOne(hp => hp.Pricing)
                .WithOne(p => p.HourlyPricing)
                .HasForeignKey<HourlyPricing>(hp => new { hp.Id, hp.PricingType })
                .HasPrincipalKey<Pricing>(p => new { p.Id, p.PricingType });

            builder
                .ToTable(hp => hp
                    .HasCheckConstraint("CK_HourlyPricing_PricingType",
                    $"{nameof(HourlyPricing.PricingType)} = {pricingType}"));
        }
    }
}
