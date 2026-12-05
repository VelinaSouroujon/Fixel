using Fixel.Data.Models;

namespace Fixel.Data.Seeding
{
    public static class TechnicianSeedData
    {
        public const int MarcoConti = 1;
        public const int HannahLind = 2;
        public const int TariqAlMansoor = 3;
        public const int KlaraNovak = 4;
        public const int OwenGallagher = 5;

        public static IReadOnlyList<Technician> Technicians { get; } = new List<Technician>
        {
            new Technician
            {
                Id = MarcoConti,
                FirstName = "Marco",
                LastName = "Conti",
                Email = "marco.conti@fixel.example.com",
                PhoneNumber = "+44 7700 900201",
                IsActive = true
            },
            new Technician
            {
                Id = HannahLind,
                FirstName = "Hannah",
                LastName = "Lind",
                Email = "hannah.lind@fixel.example.com",
                PhoneNumber = "+44 7700 900202",
                IsActive = true
            },
            new Technician
            {
                Id = TariqAlMansoor,
                FirstName = "Tariq",
                LastName = "Al-Mansoor",
                Email = "tariq.almansoor@fixel.example.com",
                PhoneNumber = "+44 7700 900203",
                IsActive = true
            },
            new Technician
            {
                Id = KlaraNovak,
                FirstName = "Klara",
                LastName = "Novak",
                Email = "klara.novak@fixel.example.com",
                PhoneNumber = "+44 7700 900204",
                IsActive = true
            },
            new Technician
            {
                Id = OwenGallagher,
                FirstName = "Owen",
                LastName = "Gallagher",
                Email = "owen.gallagher@fixel.example.com",
                PhoneNumber = "+44 7700 900205",
                IsActive = false
            }
        }.AsReadOnly();
    }
}