using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsEligibilityActions : ActionsMenu<OfferingPeriodsDetailsEligibilityActions>
    {
        public OfferingPeriodsDetailsEligibilityActions(IWebDriver driver)
            : base(driver)
        {
        }

        public NewEligibilityModal NewEligibility()
        {
            ClickOnAction(ActionOptions.AddParticipant);
            return new NewEligibilityModal(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }


        public OfferingPeriodsDetailEligibility DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new OfferingPeriodsDetailEligibility(driver).Load();
        }
    }
}
