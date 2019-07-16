using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using Retry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class VestingScheduleModificationConfirmationModal : Modal<VestingScheduleModificationConfirmationModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "modal-RS-delete-events")]
        private IWebElement modalDialogElement;

#pragma warning restore 649
        #endregion


        public VestingScheduleModificationConfirmationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            const string expectedModalBodyText = "Any existing cancellations against vesting tranches that are being adjusted must be deleted and re-entered after modifying the vesting schedule.";

            if (!base.EvaluateLoadedStatus())
                return false;

            if (ModalBodyText != expectedModalBodyText)
            {
                UnableToLoadMessage = $"[VestingScheduleModificationConfirmationModal] ModalBodyText is \"{ModalBodyText}\"";
                return false;
            }

            return true;
        }

        protected override void WaitForClose(int timeoutInSeconds)
        {
            RetryHelper.Instance
                .Try(() => { })
                .WithTimeLimit(TimeSpan.FromSeconds(timeoutInSeconds))
                .OnTimeout(j => { throw new InvalidOperationException("VestingScheduleModificationConfirmationModal did not close"); })
                .Until(() => !IsModalAnimating() && !modalDialogElement.IsDisplayed());
        }

        public void Continue() => ClickContinue();
    }
}
