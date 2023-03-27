namespace EM.Utilities.Interfaces
{
    public interface IPhoneNumberUtil
    {
        (int countryCode, ulong nationalNumber) GetCountryCodeAndNationalNumber(string e164PhoneNumber);
        bool IsValidNumber(string e164PhoneNumber);
        bool TryFormatNumber(string number, out string formattedNumber, string defaulRegion);
    }
}