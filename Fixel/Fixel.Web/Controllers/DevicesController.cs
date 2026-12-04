using Fixel.Core.Customers.Exceptions;
using Fixel.Core.DeviceModels.Exceptions;
using Fixel.Core.Devices;
using Fixel.Core.Devices.Exceptions;
using Fixel.ViewModels.Devices.Details;
using Fixel.ViewModels.Devices.Form;
using Fixel.ViewModels.Devices.Index;
using Fixel.ViewModels.Devices.Search;
using Microsoft.AspNetCore.Mvc;

using static Fixel.ViewModels.Common.Constants.ValidationErrorMessages;

namespace Fixel.Web.Controllers
{
    public class DevicesController : Controller
    {
        private readonly IDeviceService _deviceService;

        public DevicesController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<DeviceIndexViewModel> devices = await _deviceService.GetAllDevicesAsync();

            return View(devices);
        }

        [HttpGet]
        public async Task<JsonResult> Search(string? searchQuery)
        {
            IEnumerable<DeviceOptionViewModel> matchingDevices =
                await _deviceService.SearchAsync(searchQuery);

            return Json(matchingDevices);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            DeviceDetailsViewModel? deviceDetails = await _deviceService.DetailsAsync(id);

            if (deviceDetails is null)
            {
                return NotFound();
            }

            return View(deviceDetails);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? customerId)
        {
            DeviceFormModel model = new()
            {
                CustomerId = customerId
            };

            await _deviceService.RepopulateFormAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DeviceFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await _deviceService.RepopulateFormAsync(model);
                return View(model);
            }

            await TrySaveDeviceAsync(model, async Task() => await _deviceService.CreateAsync(model));

            if (!ModelState.IsValid)
            {
                await _deviceService.RepopulateFormAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            DeviceFormModel? model = await _deviceService.GetDeviceInfoAsync(id);

            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, DeviceFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await _deviceService.RepopulateFormAsync(model);
                return View(model);
            }

            try
            {
                await TrySaveDeviceAsync(model, async Task () => await _deviceService.UpdateAsync(id, model));
            }
            catch (DeviceNotFoundException)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await _deviceService.RepopulateFormAsync(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _deviceService.DeleteAsync(id);
            }
            catch (DeviceNotFoundException)
            {
                return NotFound();
            }
            catch (CannotDeleteDeviceException)
            {
                // TODO: error view
                return Json("Device with a repair ticket cannot be deleted");
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task TrySaveDeviceAsync(DeviceFormModel model, Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (DuplicateSerialNumberException)
            {
                ModelState.AddModelError(nameof(model.SerialNumber), "Serial number is already taken");
            }
            catch (CustomerNotFoundException)
            {
                ModelState.AddModelError(nameof(model.CustomerId), InvalidDeviceOwnerMessage);
            }
            catch (DeviceModelNotFoundException)
            {
                ModelState.AddModelError(nameof(model.DeviceModelId), InvalidDeviceModelMessage);
            }
        }
    }
}
