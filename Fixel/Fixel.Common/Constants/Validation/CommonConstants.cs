namespace Fixel.Common.Constants.Validation
{
    public static class CommonConstants
    {
        public const int FirstNameMaxLength = 50;
        public const int FirstNameMinLength = 2;
        public const int LastNameMaxLength = 50;
        public const int LastNameMinLength = 2;
        public const int FullNameMaxLength = FirstNameMaxLength + LastNameMaxLength;
        public const int PhoneNumberMaxLength = 20;
        public const int EmailMaxLength = 254;
    }
}
