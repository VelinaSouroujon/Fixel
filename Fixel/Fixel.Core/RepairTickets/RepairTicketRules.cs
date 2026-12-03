using Fixel.Data.Extensions;
using Fixel.Data.Models;
using System.ComponentModel;

namespace Fixel.Core.RepairTickets
{
    public static class RepairTicketRules
    {
        private static readonly HashSet<RepairStatus> ClosedStatuses = new();
        static RepairTicketRules()
        {
            foreach (RepairStatus status in Enum.GetValues<RepairStatus>())
            {
                bool isOpen = status.IsOpen();

                if (!isOpen)
                {
                    ClosedStatuses.Add(status);
                }
            }
        }

        public static IReadOnlyCollection<RepairStatus> GetClosedStatuses()
        {
            return ClosedStatuses;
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
                   && status.IsOpen()
                   && currDate > expectedCompletionDate;
        }
    }
}
