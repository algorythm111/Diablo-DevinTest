using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class EnrollmentProfileMidCycleElectionsActions : ActionsDropdown<EnrollmentProfileMidCycleElectionsActions>
    {
        public EnrollmentProfileMidCycleElectionsActions(ISearchContext context, IWebDriver driver)
            : base(context, driver)
        {
        }

        public NewMidCycleElectionModal NewMidCycleElection()
        {
            ClickOnAction(ActionOptions.NewMidCycleElection);
            return new NewMidCycleElectionModal(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            throw new NotImplementedException();
        }


        public OfferingPeriodsDetailEligibility ExportSelected()
        {
            throw new NotImplementedException();
        }
    }
}
