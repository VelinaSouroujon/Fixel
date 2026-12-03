using Fixel.Core.Devices;
using Fixel.Core.Devices.Exceptions;
using Fixel.Core.RepairTickets;
using Fixel.Core.RepairTickets.Exceptions;
using Fixel.ViewModels.RepairTickets.Details;
using Fixel.ViewModels.RepairTickets.Form;
using Fixel.ViewModels.RepairTickets.Index;
using Microsoft.AspNetCore.Mvc;

namespace Fixel.Web.Controllers
{
    public class RepairTicketsController : Controller
    {
        private readonly IRepairTicketService _repairTicketService;
        private readonly IDeviceService _deviceService;

        public RepairTicketsController(
            IRepairTicketService repairTicketService,
            IDeviceService deviceService)
        {
            _repairTicketService = repairTicketService;
            _deviceService = deviceService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<TicketIndexViewModel> tickets = await _repairTicketService.GetAllTicketsAsync();

            return View(tickets);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            TicketDetailsViewModel? ticketDetails = await _repairTicketService.DetailsAsync(id);

            if (ticketDetails is null)
            {
                return NotFound();
            }

            return View(ticketDetails);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TicketFormModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(TicketFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelectedDeviceAsync(model);

                return View(model);
            }

            try
            {
                await _repairTicketService.CreateAsync(model);
            }
            catch (DuplicateReferenceNumberException)
            {
                ModelState.AddModelError(nameof(model.ReferenceNumber), "Reference number is already taken");
            }
            catch (DeviceNotFoundException)
            {
                ModelState.AddModelError(nameof(model.DeviceId), "Select a valid device");
            }

            if (!ModelState.IsValid)
            {
                await PopulateSelectedDeviceAsync(model);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSelectedDeviceAsync(TicketFormModel model)
        {
            if (model.DeviceId is not null)
            {
                model.SelectedDevice = await _deviceService.GetDeviceOptionByIdAsync(model.DeviceId.Value);
            }
        }
    }
}
