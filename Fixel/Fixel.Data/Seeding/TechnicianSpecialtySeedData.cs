using Fixel.Data.Models;

using static Fixel.Data.Seeding.DeviceTypeSeedData;
using static Fixel.Data.Seeding.TechnicianSeedData;

namespace Fixel.Data.Seeding
{
    public static class TechnicianSpecialtySeedData
    {
        public static IReadOnlyList<TechnicianSpecialty> TechnicianSpecialties { get; } = new List<TechnicianSpecialty>
        {
            new TechnicianSpecialty { TechnicianId = MarcoConti, DeviceTypeId = Laptop },
            new TechnicianSpecialty { TechnicianId = MarcoConti, DeviceTypeId = Desktop },

            new TechnicianSpecialty { TechnicianId = HannahLind, DeviceTypeId = Phone },
            new TechnicianSpecialty { TechnicianId = HannahLind, DeviceTypeId = Tablet },

            new TechnicianSpecialty { TechnicianId = TariqAlMansoor, DeviceTypeId = ConsoleDevice },
            new TechnicianSpecialty { TechnicianId = TariqAlMansoor, DeviceTypeId = Phone },
            new TechnicianSpecialty { TechnicianId = TariqAlMansoor, DeviceTypeId = Tablet },

            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = Laptop },
            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = Desktop },
            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = Phone },
            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = Tablet },
            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = ConsoleDevice },
            new TechnicianSpecialty { TechnicianId = KlaraNovak, DeviceTypeId = Other },

            new TechnicianSpecialty { TechnicianId = OwenGallagher, DeviceTypeId = Laptop },
            new TechnicianSpecialty { TechnicianId = OwenGallagher, DeviceTypeId = Desktop },
            new TechnicianSpecialty { TechnicianId = OwenGallagher, DeviceTypeId = Other }
        }.AsReadOnly();
    }
}