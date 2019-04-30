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
            const string expectedModalBodyText = "Acceleration or modification outside the standard terms of the grant should be processed prior to terminating the participant.";

            if (ModalBodyText != expectedModalBodyText)
            {
                UnableToLoadMessage = $"[TerminationConfirmationModal] ModalBodyText is \"{ModalBodyText}\"";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public void Continue() => ClickContinue();
    }
}
