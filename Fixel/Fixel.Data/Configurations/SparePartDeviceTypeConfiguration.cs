using Fixel.Data.Models;
using Fixel.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixel.Data.Configurations
{
    public class SparePartDeviceTypeConfiguration : IEntityTypeConfiguration<SparePartDeviceType>
    {
        public void Configure(EntityTypeBuilder<SparePartDeviceType> builder)
        {
            builder.HasData(SparePartDeviceTypeSeedData.SparePartDeviceTypes);
        }
    }
}
