using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant
{
    public class NewParticipantActions : ActionsMenu<NewParticipantActions>
    {
        public NewParticipantActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ParticipantDetailsProfile Save()
        {
            ClickOnAction(ActionOptions.Save);

            // new Alert(Driver, TimeSpan.FromSeconds(30)).ExpectingSucccess().Load();

            /*
            // wait until no invalid fields
            new WebDriverWait(Driver, TimeSpan.FromSeconds(2))
                .Until(d => DiabloHelper.IsInvalidFields(d));
                */

            return new ParticipantDetailsProfile(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            var alert = new Alert(driver).ExpectingError().Load();
            System.Threading.Thread.Sleep(1000); // TODO wait until
            return alert;
        }

        public ParticipantsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new ParticipantsList(driver, null).Load();
        }

        public ParticipantsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new ParticipantsList(driver, null).Load();
        }

        public GrantsList ViewGrants()
        {
            ClickOnAction(ActionOptions.ViewGrants);
            return new GrantsList(driver, null).Load();
        }

        public EquityTransactionsList ViewTransactions()
        {
            ClickOnAction(ActionOptions.ViewTransactions);
            return new EquityTransactionsList(driver, null).Load();
        }
    }
}
