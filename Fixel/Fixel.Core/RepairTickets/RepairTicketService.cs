using EntityFramework.Exceptions.Common;
using Fixel.Core.Devices.Exceptions;
using Fixel.Core.RepairTickets.Exceptions;
using Fixel.Data;
using Fixel.Data.Models;
using Fixel.ViewModels.RepairTickets.Details;
using Fixel.ViewModels.RepairTickets.Form;
using Fixel.ViewModels.RepairTickets.Index;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Core.RepairTickets
{
    public class RepairTicketService : IRepairTicketService
    {
        private readonly IReadOnlyCollection<RepairStatus> _closedTicketStatuses =
            RepairTicketRules.GetClosedStatuses();

        private readonly AppDbContext _context;
        private readonly TimeProvider _timeProvider;

        public RepairTicketService(AppDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<IEnumerable<TicketIndexViewModel>> GetAllTicketsAsync()
        {
            List<TicketIndexViewModel> allTickets = await _context.RepairTickets
                .AsNoTracking()
                .OrderBy(rt => !_closedTicketStatuses.Contains(rt.Status) ? 0 : 1)
                .ThenByDescending(rt => rt.IntakeDate)
                .Select(rt => new TicketIndexViewModel
                {
                    Id = rt.Id,
                    ReferenceNumber = rt.ReferenceNumber,
                    CustomerFirstName = rt.Device.Customer!.FirstName,
                    CustomerLastName = rt.Device.Customer.LastName,
                    DeviceManufacturerName = rt.Device.Model.Manufacturer.Name,
                    DeviceModelName = rt.Device.Model.Name,
                    ExpectedCompletionDate = rt.ExpectedCompletionDate,
                    Priority = rt.Priority,
                    Status = rt.Status,
                })
                .ToListAsync();

            foreach (TicketIndexViewModel ticket in allTickets)
            {
                ticket.IsOverdue = RepairTicketRules
                    .IsTicketOverdue(_timeProvider, ticket.ExpectedCompletionDate, ticket.Status);
            }

            return allTickets;
        }

        public async Task<TicketDetailsViewModel?> DetailsAsync(int id)
        {
            TicketDetailsViewModel? ticketDetails = await _context.RepairTickets
                .Where(rt => rt.Id == id)
                .Select(rt => new TicketDetailsViewModel
                {
                    Id = rt.Id,
                    Priority = rt.Priority,
                    ReportedProblem = rt.ReportedProblem,
                    ReferenceNumber = rt.ReferenceNumber,
                    ExpectedCompletionDate = rt.ExpectedCompletionDate,
                    Status = rt.Status,
                    ConditionDescription = rt.ConditionDescription,
                    CustomerId = rt.Device.CustomerId,
                    CustomerFirstName = rt.Device.Customer!.FirstName,
                    CustomerLastName = rt.Device.Customer.LastName,
                    CustomerPhoneNumber = rt.Device.Customer.PhoneNumber,
                    DeviceId = rt.DeviceId,
                    DeviceManufacturerName = rt.Device.Model.Manufacturer.Name,
                    DeviceModelName = rt.Device.Model.Name,
                    DeviceSerialNumber = rt.Device.SerialNumber,
                    DeviceType = rt.Device.Model.DeviceType.TypeName,
                    IntakeDate = rt.IntakeDate
                })
                .FirstOrDefaultAsync();

            if (ticketDetails is not null)
            {
                ticketDetails.IsOverdue = RepairTicketRules
                    .IsTicketOverdue(_timeProvider, ticketDetails.ExpectedCompletionDate, ticketDetails.Status);
            }

            return ticketDetails;
        }

        public async Task CreateAsync(TicketFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            DateTime currTime = _timeProvider.GetUtcNow().UtcDateTime;

            RepairTicket repairTicket = new()
            {
                ReferenceNumber = model.ReferenceNumber,
                DeviceId = model.DeviceId!.Value,
                ConditionDescription = model.ConditionDescription,
                ExpectedCompletionDate = model.ExpectedCompletionDate,
                IntakeDate = currTime,
                Priority = model.Priority,
                ReportedProblem = model.ReportedProblem,
                Status = RepairStatus.Received,
            };

            _context.Add(repairTicket);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (UniqueConstraintException ex)
            {
                if (ex.ConstraintProperties.Contains(nameof(RepairTicket.ReferenceNumber)))
                {
                    throw new DuplicateReferenceNumberException("Reference number already exists", ex);
                }

                throw;
            }
            catch (ReferenceConstraintException ex)
            {
                if (ex.ConstraintProperties.Contains(nameof(RepairTicket.DeviceId)))
                {
                    throw new DeviceNotFoundException("Device not found", ex);
                }

                throw;
            }
        }
    }
}
