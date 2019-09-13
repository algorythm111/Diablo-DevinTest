using System;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;

namespace EM.Tests.Core.Factory
{
    public static class EquityHolderFactory
    {
        public static EquityHolder CreateEquityHolder(int companyId, string lastName = null)
        {
            var date = new DateTime(2001, 1, 1);

            var equityHolder = new EquityHolder();
            equityHolder.FirstName = "bot";
            equityHolder.LastName = lastName ?? StaticRandom.GetString();
            equityHolder.AsOfDate = date;
            equityHolder.EquityHolderCode = equityHolder.FirstName + equityHolder.LastName;
            equityHolder.EquityHolderCompanyInfo.HireDate = date;
            equityHolder.CompanyId = companyId;

            return equityHolder;
        }

        public static EquityHolder WithAddress(this EquityHolder equityHolder, AddressType addressType, string country, string state, string district = "", DateTime? asOf = null)
        {
            var asOfDate = asOf ?? equityHolder.AsOfDate;
            var address = CommonFactory.CreateAddress(addressType, state, country, district, asOfDate);

            switch (addressType)
            {
                case AddressType.Work:
                    equityHolder.BusinessAddress = address;
                    break;
                case AddressType.Residential:
                    equityHolder.ResidentialAddress = address;
                    break;
                default: throw new InvalidOperationException();
            }

            return equityHolder;
        }

        public static EquityHolder CreateOnboardingEquityHolder(int companyId)
        {
            var days = StaticRandom.GetInt(7665, 29200);
            var dateOfBirth = DateTime.Today.AddDays(-days);
            var hireDate = DateTime.Today.AddYears(-2);
            var taxId = StaticRandom.GetDigits(13);
            var addr1 = StaticRandom.GetDigits(4) + " " + StaticRandom.GetUppercaseLatinLetters(1) + StaticRandom.GetLowercaseLatinLetters(11) + " str";
            var postalCode = StaticRandom.GetDigits(5);

            var equityHolder = new EquityHolder();
            equityHolder.CompanyId = companyId;
            equityHolder.FirstName = "bot";
            equityHolder.LastName = StaticRandom.GetAlphanumericString(7);
            equityHolder.AsOfDate = DateTime.Today;
            equityHolder.EquityHolderCode = equityHolder.FirstName + equityHolder.LastName;
            equityHolder.EmailAddress = equityHolder.FirstName + equityHolder.LastName + "@certenttestauto.com";
            equityHolder.EquityHolderCompanyInfo.HireDate = hireDate;
            equityHolder.AsOfDate = DateTime.Today.AddYears(-3);
            equityHolder.DateOfBirth = dateOfBirth;
            equityHolder.TaxID = taxId;
            equityHolder.ResidentialAddress.AddressLine1 = addr1;
            equityHolder.ResidentialAddress.PostalCode = postalCode;
            equityHolder.ResidentialAddress.Country = "United States";

            return equityHolder;
        }
    }
}
