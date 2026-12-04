namespace Fixel.Core.Devices.Exceptions
{
    public class CannotDeleteDeviceException : Exception
    {
        public CannotDeleteDeviceException()
        {

        }

        public CannotDeleteDeviceException(string? message)
            : base(message)
        {

        }

        public CannotDeleteDeviceException(string? message, Exception? innerException)
            : base(message, innerException)
        {

        }
    }
}
