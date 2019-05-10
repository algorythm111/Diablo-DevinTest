using EM.BusinessLogic.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Portal2.Account
{
    public class AccountTests : BasePortal2Test
    {
        [Test]
        public void AccountDetails()
        {
            EquityHolder.FirstName = StaticRandom.GetString();
            EquityHolder.MiddleName = StaticRandom.GetString();
            EquityHolder.LastName = StaticRandom.GetString();
            //EquityHolder.EquityHolderCompanyInfo.Title = StaticRandom.GetString();
            //EquityHolder.EquityHolderCompanyInfo.TitleAsOf = EquityHolder.AsOfDate;
            EquityHolder.TaxID = StaticRandom.GetString();
            EquityHolder.EmailAddress = StaticRandom.GetString() + "@certent.com";
            ApiClient.UpdateEquityHolder(EquityHolder);

            Page.Account.Reload();

            Assert.That(Page.Account.EmployeeId, Is.EqualTo(EquityHolder.EquityHolderCode));
            Assert.That(Page.Account.Name, Does.StartWith(EquityHolder.FirstName).And.EndsWith(EquityHolder.LastName).And.Contains(EquityHolder.MiddleName));
            // Assert.That(Account.Title, Is.EqualTo(EquityHolder.EquityHolderCompanyInfo.Title));
            // Assert.That(Account.TaxId, Is.EqualTo(EquityHolder.TaxID));
            Assert.That(Page.Account.Email, Is.EqualTo(EquityHolder.EmailAddress));
        }

        [Test]
        public void AccountAddress()
        {
            EquityHolder.ResidentialAddress = CommonFactory.CreateAddress(AddressType.Residential, "California", "United States");
            EquityHolder.BusinessAddress = CommonFactory.CreateAddress(AddressType.Work, "Florida", "United States");
            ApiClient.UpdateEquityHolder(EquityHolder);

            Page.Account.Reload();

            Assert.That(Page.Account.HomeAddress, Does.Contain(EquityHolder.ResidentialAddress.AddressLine1)
                .And.Contains(EquityHolder.ResidentialAddress.AddressLine2)
                .And.Contains(EquityHolder.ResidentialAddress.AddressLine3));
            
            Assert.That(Page.Account.HomeCityCodeZipCountry, Does.Contain(EquityHolder.ResidentialAddress.City)
                .And.Contains("CA")
                .And.Contains(EquityHolder.ResidentialAddress.PostalCode)
                .And.Contains("USA"));
                
            Assert.That(Page.Account.WorkAddress, Does.Contain(EquityHolder.BusinessAddress.AddressLine1)
                .And.Contains(EquityHolder.BusinessAddress.AddressLine2)
                .And.Contains(EquityHolder.BusinessAddress.AddressLine3));
            
            Assert.That(Page.Account.WorkCityCodeZipCountry, Does.Contain(EquityHolder.ResidentialAddress.City)
                .And.Contains("FL")
                .And.Contains(EquityHolder.BusinessAddress.PostalCode)
                .And.Contains("USA"));
        }
    }
}
