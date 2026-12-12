using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Data.Models
{
    [PrimaryKey(nameof(DeviceTypeId), nameof(SparePartId))]
    public class SparePartDeviceType
    {
        public int SparePartId { get; set; }

        [ForeignKey(nameof(SparePartId))]
        public SparePart SparePart { get; set; } = null!;

        public int DeviceTypeId { get; set; }

        [ForeignKey(nameof(DeviceTypeId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public DeviceType DeviceType { get; set; } = null!;
    }
}
