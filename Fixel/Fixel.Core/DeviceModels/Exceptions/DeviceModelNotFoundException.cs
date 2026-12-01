namespace Fixel.Core.DeviceModels.Exceptions
{
    public class DeviceModelNotFoundException : Exception
    {
        public DeviceModelNotFoundException()
        {

        }

        public DeviceModelNotFoundException(string? message)
            : base(message)
        {

        }

        public DeviceModelNotFoundException(string? message, Exception? innerException)
            : base(message, innerException)
        {

        }
    }
}
