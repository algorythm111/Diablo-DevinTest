using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class TerminationConfirmationModal : Modal<TerminationConfirmationModal>
    {
        public TerminationConfirmationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            const string expectedModalBodyText = "Acceleration or modification outside the standard terms of the grant should be processed prior to terminating the participant. Any existing cancellations against vesting tranches that are being adjusted due to termination must be deleted and re-entered after entering the termination.";

            if (!base.EvaluateLoadedStatus())
                return false;

            if (ModalBodyText != expectedModalBodyText)
            {
                UnableToLoadMessage = $"[TerminationConfirmationModal] ModalBodyText is \"{ModalBodyText}\"";
                return false;
            }

            return true;
        }

        public void Continue() => ClickContinue();
    }
}
