using Fixel.Data.Extensions;
using Fixel.Data.Models;
using System.ComponentModel;

namespace Fixel.Core.RepairTickets
{
    public static class RepairTicketUtilities
    {
        private static readonly HashSet<RepairStatus> InactiveStatuses = new();
        static RepairTicketUtilities()
        {
            foreach (RepairStatus status in Enum.GetValues<RepairStatus>())
            {
                bool isActive = status.IsActive();

                if (!isActive)
                {
                    InactiveStatuses.Add(status);
                }
            }
        }

        public static IReadOnlyCollection<RepairStatus> GetInactiveStatuses()
        {
            return InactiveStatuses;
        }

        public static bool IsTicketOverdue(TimeProvider timeProvider, DateOnly? expectedCompletionDate, RepairStatus status)
        {
            ArgumentNullException.ThrowIfNull(timeProvider);

            if (!Enum.IsDefined(status))
            {
                throw new InvalidEnumArgumentException(
                    nameof(status), (int)status, typeof(RepairStatus));
            }

            DateOnly currDate = DateOnly.FromDateTime(timeProvider.GetUtcNow().Date);

            return expectedCompletionDate is not null
                   && (status != RepairStatus.ReadyForCollection)
                   && status.IsActive()
                   && currDate > expectedCompletionDate;
        }
    }
}
