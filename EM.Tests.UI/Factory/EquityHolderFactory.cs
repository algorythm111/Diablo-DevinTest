using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.TestBase;
using System;

namespace EM.Tests.UI.Factory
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
    }
}
