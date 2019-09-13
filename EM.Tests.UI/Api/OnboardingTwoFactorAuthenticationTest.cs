using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders;
using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.TdaOnly)]
    public class OnboardingTwoFactorAuthenticationTest : BaseTdaDiabloTest
    {

        private EquityHolder equityHolder;
       
        private EquityHolder CreateOnboardingEquityHolder(int companyId)
        {
            var dateOfBirth = DateTime.Today.AddYears(-21);
            var hireDate = DateTime.Today.AddYears(-2);
            var taxId = StaticRandom.GetDigits(13);
            var postalCode = "44455";

            equityHolder = new EquityHolder();
            equityHolder.CompanyId = companyId;
            equityHolder.FirstName = "bot";
            equityHolder.LastName = StaticRandom.GetAlphanumericString(7);
            equityHolder.AsOfDate = DateTime.Today;
            equityHolder.EquityHolderCode = equityHolder.FirstName + equityHolder.LastName;
            equityHolder.EquityHolderCompanyInfo.HireDate = hireDate;
            equityHolder.CompanyId = companyId;
            equityHolder.AsOfDate = DateTime.Today.AddYears(-3);
            equityHolder.DateOfBirth = dateOfBirth;
            equityHolder.TaxID = taxId;
            equityHolder.ResidentialAddress.PostalCode = postalCode;

            return equityHolder;
        }
        


        [Test]
        [Priority(2)]
        public void TwoFactorNotifivationsApiTest_TC41972()
        {
            var equityHolder = CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //equityHolder.DateOfBirth = 
            //equityHolder.TaxID = 
            //equityHolder.ResidentialAddress.PostalCode

            var equityHolderNew = ApiClient.GetEquityHolder(equityHolder.Id);
            
        }
    }
}
