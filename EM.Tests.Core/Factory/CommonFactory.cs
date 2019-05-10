using System;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;

namespace EM.Tests.Core.Factory
{
    public static class CommonFactory
    {
        public static Address CreateAddress(AddressType addressType, string state, string country, string district = "", DateTime? asOf = null)
        {
            var asOfDate = asOf ?? DateTime.Today;
            var address = new Address()
            {
                AddressLine1 = "1452 Park Avenue",
                AddressLine2 = "a",
                AddressLine3 = "a",
                AddressLine4 = "a",
                City = "Eagle River",
                State = state,
                Country = country,
                District = district,
                PostalCode = "99577",
                Phone = "916-415-1369",
                Fax = "907-717-9938",
                AddressType = addressType,
                AsOfDate = asOfDate,
            };

            return address;
        }

        public static ContactInfo CreateContactInfo(string state, string country)
        {
            return new ContactInfo()
            {
                FirstName = "John",
                MiddleInitial = "A",
                LastName = "Smith",
                Address = CreateAddress(AddressType.Residential, state, country),
                OfficePhone = "8012551234",
                Email = "email@anymail.com",
            };
        }
    }
}
