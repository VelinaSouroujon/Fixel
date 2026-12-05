using Fixel.Data.Models;
using Fixel.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixel.Data.Configurations
{
    public class TechnicianSpecialtyConfiguration : IEntityTypeConfiguration<TechnicianSpecialty>
    {
        public void Configure(EntityTypeBuilder<TechnicianSpecialty> builder)
        {
            builder.HasData(TechnicianSpecialtySeedData.TechnicianSpecialties);
        }
    }
}
