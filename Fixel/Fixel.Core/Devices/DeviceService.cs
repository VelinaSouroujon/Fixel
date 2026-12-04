using EntityFramework.Exceptions.Common;
using Fixel.Core.Customers;
using Fixel.Core.Customers.Exceptions;
using Fixel.Core.DeviceModels;
using Fixel.Core.DeviceModels.Exceptions;
using Fixel.Core.Devices.Exceptions;
using Fixel.Core.RepairTickets;
using Fixel.Data;
using Fixel.Data.Models;
using Fixel.ViewModels.Customers.Search;
using Fixel.ViewModels.Devices.Details;
using Fixel.ViewModels.Devices.Form;
using Fixel.ViewModels.Devices.Index;
using Fixel.ViewModels.Devices.Search;
using Microsoft.EntityFrameworkCore;

using static Fixel.Common.Constants.ApplicationConstants;

namespace Fixel.Core.Devices
{
    public class DeviceService : IDeviceService
    {
        private readonly IReadOnlyCollection<RepairStatus> _closedTicketStatuses
            = RepairTicketRules.GetClosedStatuses();

        private readonly AppDbContext _context;
        private readonly IDeviceModelService _deviceModelService;
        private readonly ICustomerService _customerService;
        private readonly TimeProvider _timeProvider;

        public DeviceService(AppDbContext context,
            IDeviceModelService deviceModelService,
            ICustomerService customerService,
            TimeProvider timeProvider)
        {
            _context = context;
            _deviceModelService = deviceModelService;
            _customerService = customerService;
            _timeProvider = timeProvider;
        }

        public async Task<IEnumerable<DeviceIndexViewModel>> GetAllDevicesAsync()
        {
            return await _context.Devices
                .AsNoTracking()
                .Select(d => new DeviceIndexViewModel
                {
                    Id = d.Id,
                    DeviceType = d.Model.DeviceType.TypeName,
                    SerialNumber = d.SerialNumber,
                    ModelName = d.Model.Name,
                    TicketsCount = d.RepairTickets.Count,
                    CustomerId = d.CustomerId,
                    CustomerFirstName = d.Customer!.FirstName,
                    CustomerLastName = d.Customer.LastName,
                    ManufacturerName = d.Model.Manufacturer.Name,
                    ActiveTicketsCount = d.RepairTickets
                        .Count(rt => !_closedTicketStatuses.Contains(rt.Status)),
                })
                .OrderBy(d => d.ManufacturerName)
                .ThenBy(d => d.ModelName)
                .ToListAsync();
        }

        public async Task<IEnumerable<DeviceOptionViewModel>> SearchAsync(
            string? searchQuery,
            int count = DropdownSuggestionsDefaultLimit)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return Enumerable.Empty<DeviceOptionViewModel>();
            }

            string[] tokens = searchQuery
                .Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return await _context.Devices
                .AsNoTracking()
                .Select(d => new DeviceOptionViewModel
                {
                    Id = d.Id,
                    ModelName = d.Model.Name,
                    ManufacturerName = d.Model.Manufacturer.Name,
                    SerialNumber = d.SerialNumber,
                    CustomerFirstName = d.Customer!.FirstName,
                    CustomerLastName = d.Customer.LastName,
                })
                .Where(d => tokens.All(t =>
                    d.ModelName.Contains(t)
                    || d.ManufacturerName.Contains(t)
                    || d.SerialNumber!.Contains(t)
                    || d.CustomerFirstName!.Contains(t)
                    || d.CustomerLastName!.Contains(t)))
                .OrderBy(d => (d.CustomerFirstName != null) ? 0 : 1)
                .ThenBy(d => d.ManufacturerName)
                .ThenBy(d => d.ModelName)
                .ThenBy(d => d.CustomerFirstName)
                .ThenBy(d => d.CustomerLastName)
                .Take(count)
                .ToListAsync();
        }

        public async Task<DeviceOptionViewModel?> GetDeviceOptionByIdAsync(int id)
        {
            return await _context.Devices
                .AsNoTracking()
                .Select(d => new DeviceOptionViewModel
                {
                    Id = d.Id,
                    ModelName = d.Model.Name,
                    ManufacturerName = d.Model.Manufacturer.Name,
                    SerialNumber = d.SerialNumber,
                    CustomerFirstName = d.Customer!.FirstName,
                    CustomerLastName = d.Customer.LastName,
                })
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<DeviceDetailsViewModel?> DetailsAsync(int id)
        {
            DeviceDetailsViewModel? deviceDetails = await _context.Devices
                .AsNoTracking()
                .Select(d => new DeviceDetailsViewModel
                {
                    Id = d.Id,
                    DeviceType = d.Model.DeviceType.TypeName,
                    ModelName = d.Model.Name,
                    SerialNumber = d.SerialNumber,
                    ManufacturerName = d.Model.Manufacturer.Name,
                    RepairTickets = d.RepairTickets
                        .OrderBy(rt => !_closedTicketStatuses.Contains(rt.Status) ? 0 : 1)
                        .ThenByDescending(rt => rt.IntakeDate)
                        .Select(rt => new DeviceTicketViewModel
                        {
                            Id = rt.Id,
                            Status = rt.Status,
                            ExpectedCompletionDate = rt.ExpectedCompletionDate,
                            IntakeDate = rt.IntakeDate,
                            Priority = rt.Priority,
                            ReferenceNumber = rt.ReferenceNumber,
                            ReportedProblem = rt.ReportedProblem,
                        })
                        .ToList(),
                    CustomerId = d.CustomerId,
                    CustomerFirstName = d.Customer!.FirstName,
                    CustomerLastName = d.Customer.LastName,
                    CustomerEmail = d.Customer.Email,
                    CustomerPhoneNumber = d.Customer.PhoneNumber,
                })
                .FirstOrDefaultAsync(d => d.Id == id);

            if (deviceDetails is null)
            {
                return null;
            }

            foreach (DeviceTicketViewModel ticket in deviceDetails.RepairTickets)
            {
                ticket.IsOverdue = RepairTicketRules
                    .IsTicketOverdue(_timeProvider, ticket.ExpectedCompletionDate, ticket.Status);
            }

            return deviceDetails;
        }

        public async Task CreateAsync(DeviceFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            Device device = new()
            {
                ModelId = model.DeviceModelId!.Value,
                CustomerId = model.CustomerId!.Value,
                SerialNumber = model.SerialNumber
            };

            _context.Devices.Add(device);
            await TrySaveDeviceAsync();
        }

        public async Task<DeviceFormModel?> GetDeviceInfoAsync(int id)
        {
            DeviceFormModel? model = await _context.Devices
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DeviceFormModel
                {
                    CustomerId = d.CustomerId,
                    DeviceModelId = d.ModelId,
                    SerialNumber = d.SerialNumber,
                    DropdownLimitDeviceModels = DropdownSuggestionsDefaultLimit,
                    SelectedCustomer = (d.Customer != null) ? new CustomerSearchResultViewModel
                    {
                        Id = d.Customer.Id,
                        FirstName = d.Customer.FirstName,
                        LastName = d.Customer.LastName,
                        PhoneNumber = d.Customer.PhoneNumber,
                    } : null,
                })
                .FirstOrDefaultAsync();

            if (model is null)
            {
                return null;
            }

            await PopulateDeviceModelsAsync(model);

            return model;
        }

        public async Task UpdateAsync(int id, DeviceFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            Device? device = await _context.Devices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device is null)
            {
                throw new DeviceNotFoundException("Device not found");
            }

            device.CustomerId = model.CustomerId!.Value;
            device.ModelId = model.DeviceModelId!.Value;
            device.SerialNumber = model.SerialNumber;

            await TrySaveDeviceAsync();
        }

        public async Task RepopulateFormAsync(DeviceFormModel model)
        {
            ArgumentNullException.ThrowIfNull(model);

            await PopulateDeviceModelsAsync(model);

            if (model.CustomerId is not null)
            {
                model.SelectedCustomer = await _customerService.GetByIdAsync(model.CustomerId.Value);

                if (model.SelectedCustomer is null)
                {
                    model.CustomerId = null;
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            Device? device = await _context.Devices.FindAsync(id);

            if (device is null)
            {
                throw new DeviceNotFoundException("Device not found");
            }

            _context.Devices.Remove(device);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (ReferenceConstraintException ex)
            {
                if (ex.ConstraintProperties.Contains(nameof(RepairTicket.DeviceId)))
                {
                    throw new CannotDeleteDeviceException("Cannot delete device that has a repair ticket", ex);
                }

                throw;
            }
        }

        private async Task TrySaveDeviceAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (UniqueConstraintException ex)
            {
                if (ex.ConstraintProperties.Contains(nameof(Device.SerialNumber)))
                {
                    throw new DuplicateSerialNumberException("Serial number already exists", ex);
                }

                throw;
            }
            catch (ReferenceConstraintException ex)
            {
                if (ex.ConstraintProperties.Contains(nameof(Device.CustomerId)))
                {
                    throw new CustomerNotFoundException("Customer not found", ex);
                }

                if (ex.ConstraintProperties.Contains(nameof(Device.ModelId)))
                {
                    throw new DeviceModelNotFoundException("Device model not found", ex);
                }

                throw;
            }
        }

        private async Task PopulateDeviceModelsAsync(DeviceFormModel model)
        {
            model.DeviceModels = await _deviceModelService.GetAllModelOptionsAsync();

            if (model.DeviceModelId is not null)
            {
                model.SelectedModel = model.DeviceModels
                    .FirstOrDefault(m => m.Id == model.DeviceModelId);

                if (model.SelectedModel is null)
                {
                    model.DeviceModelId = null;
                }
            }
        }
    }
}
