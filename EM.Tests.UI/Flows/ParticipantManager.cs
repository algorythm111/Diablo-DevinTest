using EM.Tests.Core;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.TestBase;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using static EM.Tests.UI.Model.Diablo.Administration.Participants.ParticipantsList;

namespace EM.Tests.UI.Flows
{
    public class ParticipantManager
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EquityHolderCode { get; set; }
        public string TaxId { get; set; }
        public string HireDate { get; set; }
        public string CompensationSource { get; set; }
        public string Citizenship { get; set; }
        public string ExerciseTaxTreatment { get; set; }
        public string ExpatriateTaxStatus { get; set; }
        public string AnnualSalary { get; set; }

        public string HomeState { get; set; }
        public string HomeCountry { get; set; }
        public string HomeAddress1 { get; set; }
        public string HomeAddress2 { get; set; }
        public string HomeAddress3 { get; set; }
        public string HomeAddress4 { get; set; }

        public string TerminationDate { get; private set; }

        public bool IsOver10PercentOwner { get; set; }

        private bool isActive;

        NewParticipantProfile NewParticipantProfile;
        NewParticipantTabBar NewParticipantTabBar;
        NewParticipantActions NewParticipantActions;
        ParticipantsList ParticipantsList;
        ParticipantDetailsActions ParticipantDetailsActions;
        ParticipantsListActions ParticipantsListActions;

        public ParticipantManager(IWebDriver driver, ILoadableComponent securedPage)
        {
            FirstName = "Bot";
            LastName = StaticRandom.GetString();
            EquityHolderCode = FirstName + LastName;

            // TODO when today, Diablo displays an error (for Kyiv timezone)
            // HireDate = DiabloHelper.Today();

            HireDate = DiabloHelper.Yesterday();

            NewParticipantProfile = new NewParticipantProfile(driver, securedPage);
            NewParticipantTabBar = new NewParticipantTabBar(driver);
            NewParticipantActions = new NewParticipantActions(driver);
            ParticipantsList = new ParticipantsList(driver, securedPage);
            ParticipantDetailsActions = new ParticipantDetailsActions(driver);
            ParticipantsListActions = new ParticipantsListActions(driver);
        }

        /// <summary>
        /// Create default participant
        /// </summary>
        /// <returns></returns>
        public ParticipantManager Create()
        {
            var page = NewParticipantProfile.Load();

            page.EnterFirstName(FirstName);
            page.EnterLastName(LastName);
            page.EnterParticipantId(EquityHolderCode);
            page.EnterHiredOn(HireDate);

            if (TaxId != null) page.EnterTaxId(TaxId);
            if (CompensationSource != null) page.SelectCompensationSource(CompensationSource);
            if (Citizenship != null) page.SelectCitizenship(Citizenship);
            if (ExerciseTaxTreatment != null) page.SelectExerciseTaxTreatment(ExerciseTaxTreatment);
            if (ExpatriateTaxStatus != null) page.SelectExpatriateTaxStatus(ExpatriateTaxStatus);
            if (AnnualSalary != null) page.EnterAnnualSalary(AnnualSalary);

            if (HomeCountry != null || HomeState != null || HomeAddress1 != null || HomeAddress2 != null || HomeAddress3 != null || HomeAddress4 != null)
            {
                var contact = NewParticipantTabBar.OpenContact();
                if (HomeCountry != null) contact.SelectHomeCountry(HomeCountry);
                if (HomeState != null) contact.SelectHomeState(HomeState);
                if (HomeAddress1 != null) contact.EnterHomeAddress1(HomeAddress1);
                if (HomeAddress2 != null) contact.EnterHomeAddress2(HomeAddress2);
                if (HomeAddress3 != null) contact.EnterHomeAddress3(HomeAddress3);
                if (HomeAddress4 != null) contact.EnterHomeAddress4(HomeAddress4);
            }

            if (IsOver10PercentOwner)
            {
                NewParticipantTabBar.OpenEmployment().Over10PercentOwner.Select();
            }

            NewParticipantActions.Save();
            isActive = true;
            return this;
        }

        /// <summary>
        /// Open created participant
        /// </summary>
        /// <returns></returns>
        public ParticipantDetailsProfile Open()
        {
            return ParticipantsList.Load().FilterById(EquityHolderCode).OpenFirst(Column.ParticipantId, EquityHolderCode);
        }

        /// <summary>
        /// Terminates the participant if it has been created or unterminated before
        /// </summary>
        public void Terminate()
        {
            if (isActive)
            {
                TerminationDate = Open().Terminate().StatusAsOf;
                isActive = false;
            }
        }

        /// <summary>
        /// Removes termination if the participant has been terminated before
        /// </summary>
        public void Activate()
        {
            if (!isActive)
            {
                Open().Activate();
                isActive = true;
            }
        }

        public void ClearHireHistory()
        {
            if (!isActive)
            {
                var historyModal = Open().OpenStatusHistory();
                foreach (var record in historyModal.Items)
                {
                    if (record.DeleteEnabled) record.Delete();
                }
                historyModal.Save();
                ParticipantDetailsActions.Save();
                isActive = true;
            }
        }

        /// <summary>
        /// Delete created participant
        /// </summary>
        /// <returns></returns>
        public ParticipantsList Delete()
        {
            var page = ParticipantsList.Load().FilterById(EquityHolderCode);
            if (page.Count == 0) return page;
            page.Select(0);
            return ParticipantsListActions.DeleteSelectedAndConfirm();
        }
    }
}
