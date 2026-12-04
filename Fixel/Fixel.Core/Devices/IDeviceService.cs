using Fixel.ViewModels.Devices.Details;
using Fixel.ViewModels.Devices.Form;
using Fixel.ViewModels.Devices.Index;
using Fixel.ViewModels.Devices.Search;

using static Fixel.Common.Constants.ApplicationConstants;

namespace Fixel.Core.Devices
{
    public interface IDeviceService
    {
        Task<IEnumerable<DeviceIndexViewModel>> GetAllDevicesAsync();

        Task<IEnumerable<DeviceOptionViewModel>> SearchAsync(
            string? searchQuery,
            int count = DropdownSuggestionsDefaultLimit);

        Task<DeviceOptionViewModel?> GetDeviceOptionByIdAsync(int id);

        Task<DeviceDetailsViewModel?> DetailsAsync(int id);

        Task CreateAsync(DeviceFormModel model);

        Task<DeviceFormModel?> GetDeviceInfoAsync(int id);

        Task UpdateAsync(int id, DeviceFormModel model);

        Task RepopulateFormAsync(DeviceFormModel model);

        Task DeleteAsync(int id);
    }
}
