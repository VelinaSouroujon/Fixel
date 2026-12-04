using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Data.Models
{
    [PrimaryKey(nameof(DeviceTypeId), nameof(TechnicianId))]
    public class TechnicianSpecialty
    {
        public int TechnicianId { get; set; }

        [ForeignKey(nameof(TechnicianId))]
        public Technician Technician { get; set; } = null!;

        public int DeviceTypeId { get; set; }

        [ForeignKey(nameof(DeviceTypeId))]
        public DeviceType Specialty { get; set; } = null!;
    }
}
