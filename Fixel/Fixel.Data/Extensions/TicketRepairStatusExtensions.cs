using Fixel.Data.Models;
using System.ComponentModel;

namespace Fixel.Data.Extensions
{
    public static class TicketRepairStatusExtensions
    {
        private static readonly Dictionary<RepairStatus, bool> StatusIsActive = new()
        {
            [RepairStatus.Received] = true,
            [RepairStatus.Diagnosing] = true,
            [RepairStatus.AwaitingApproval] = true,
            [RepairStatus.Approved] = true,
            [RepairStatus.WaitingForParts] = true,
            [RepairStatus.InRepair] = true,
            [RepairStatus.Testing] = true,
            [RepairStatus.ReadyForCollection] = true,
            [RepairStatus.Collected] = false,
            [RepairStatus.Declined] = false,
            [RepairStatus.Unrepairable] = false,
            [RepairStatus.Cancelled] = false,
        };
        public static bool IsActive(this RepairStatus repairStatus)
        {
            if (!Enum.IsDefined(repairStatus))
            {
                throw new InvalidEnumArgumentException(
                    nameof(repairStatus), (int)repairStatus, typeof(RepairStatus));
            }

            return StatusIsActive[repairStatus];
        }
    }
}
