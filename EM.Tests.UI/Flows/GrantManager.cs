using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Flows
{
    public class GrantManager
    {
        /// <summary>
        /// EquityHolderCode aka ParticipantId aka ParticipantCode
        /// </summary>
        public string EquityHolderCode { get; set; }
        public string GrantNumber { get; set; }
        public string Plan { get; set; }
        public string GrantDate { get; set; }
        public string VestingTemplate { get; set; }
        public string VestingStartDate { get; set; }
        public string AccountingStartDate { get; set; }
        public string SharesGranted { get; set; }
        public string GrantPrice { get; set; }
        public string PerformanceTreatmentType { get; set; }
        public string PerformanceAward { get; set; }
        public string PerformanceCycle { get; set; }
        public string MetricName { get; set; }
        public string MinimumPerfFactor { get; set; }
        public string MaximumPerfFactor { get; set; }
        public string GrantType { get; private set; }
        public AwardType AwardType => GrantType.GetValueFromDescription<AwardType>();
        public string ReleaseDateAfterDeferral { get; set; }

        public bool? ReleaseAtTermination { get; set; }
        public string GrantPackageCode { get; set; }
        public string GrantActionSetup { get; set; }
        public string SpecialInstructions { get; set; }

        public List<string> AwardLabels { get; set; }

        [Obsolete]
        public int SharesGrantedAsInt { get { return int.Parse(SharesGranted); } }
        public decimal SharesGrantedAsDecimal => decimal.Parse(SharesGranted);

        public int PlanId { get; set; }
        public int Id { get; private set; }

        private string cachedUrl;

        private NewGrantParticipant NewGrantParticipant;
        private GrantsList GrantsList;
        private GrantsListActions GrantsListActions;

        private IWebDriver driver;

        public GrantManager(IWebDriver driver, ILoadableComponent securedPage)
        {
            this.driver = driver;

            NewGrantParticipant = new NewGrantParticipant(driver, securedPage);
            GrantsList = new GrantsList(driver, securedPage);
            GrantsListActions = new GrantsListActions(driver);

            SharesGranted = StaticRandom.GetIntAsString(100, 1000);
            GrantPrice = StaticRandom.GetIntAsString(100, 1000);
            Plan = TestData.PlanName.OptionPlan;
            GrantDate = DiabloHelper.Today();
            MetricName = "Lorem Ispum";
        }

        public override string ToString()
        {
            return $"GrantManager [GrantPrice={GrantPrice}; SharesGranted={SharesGranted}]";
        }

        private NewGrantBasicInfo SelectParticipant()
        {
            var grantees = NewGrantParticipant.Reload();
            if (EquityHolderCode == null)
            {
                grantees.Grid.FilterReset(); // TODO test
                EquityHolderCode = grantees.SelectEmployee();
            }
            else
            {
                grantees.Grid.FilterReset(GrantsList.Column.ParticipantId, new[] { EquityHolderCode });
                grantees.Grid.SelectWhere(EquityHolderCode, GrantsList.Column.ParticipantId);
            }
            return grantees.Next();
        }

        public GrantsList FilterGrant()
        {
            var page = GrantsList.Load();
            var filter = new Dictionary<string, string[]>();

            if (EquityHolderCode != null)
            {
                filter.Add(GrantsList.Column.ParticipantId, new[] { EquityHolderCode });
            }

            if (SharesGranted != null)
            {
                filter.Add(GrantsList.Column.SharesGranted, new[] { SharesGranted });
            }

            if (GrantType != null)
            {
                filter.Add(GrantsList.Column.GrantType, new[] { GrantType });
            }

            if (Plan != null)
            {
                filter.Add(GrantsList.Column.Plan, new[] { Plan });
            }

            page.Grid.FilterReset(filter);
            return page;
        }

        private GrantsList FilterGrantExpectingResults()
        {
            var page = FilterGrant();
            if (page.Grid.Count == 0)
            {
                throw new AwardNotFoundException("No such grant");
            }
            return page;
        }

        public GrantManager Create(AwardType value)
        {
            return Create(value.GetDescription());
        }

        public GrantManager Create(string grantType)
        {
            switch (grantType)
            {
                case "ISO": return CreateIso();
                case "NQSO": return CreateNqso();
                case "CSAR": return CreateCsar();
                case "SSAR": return CreateSsar();
                case "RSA": return CreateRsa();
                case "RSP": return CreateRsp();
                case "RSU": return CreateRsu();
                case "CRSU": return CreateCrsu();
                case "PSS": return CreatePssm(); // remove and use "PSSM"?
                case "PSSB": return CreatePssb();
                case "PSSM": return CreatePssm();
                case "PSU": return CreatePsum(); // remove and use "PSUM"?
                case "PSUB": return CreatePsub();
                case "PSUM": return CreatePsum();
                case "CPSU": return CreateCpsum(); // was CreateCpsub
                case "CPSUM": return CreateCpsum();
                case "CPSUB": return CreateCpsub();
                case "PNQ": return CreatePnq();
                default:
                    throw new ArgumentException("Invalid grant type: " + grantType, nameof(grantType));
            }
        }

        private NewGrantBasicInfo CreateBasic()
        {
            var basic = SelectParticipant();
            basic.SelectGrantType(AwardType);

            basic.SelectPlan(Plan);
            basic.EnterGrantDate(GrantDate);

            if (VestingStartDate != null) basic.EnterVestingStartDate(VestingStartDate);
            if (AccountingStartDate != null) basic.EnterAccountingCreateDate(AccountingStartDate);

            if (VestingTemplate == null) basic.SelectAnyVestingTemplate();
            else basic.SelectVestingTemplate(VestingTemplate);

            if (GrantPackageCode != null) basic.GrantPackageCode = GrantPackageCode;
            if (GrantActionSetup != null) basic.GrantActionSetup = GrantActionSetup;
            if (SpecialInstructions != null) basic.SpecialInstructions = SpecialInstructions;

            if (AwardLabels != null)
            {
                foreach (var item in AwardLabels)
                {
                    basic.AddAwardLabel(item);
                }
            }

            return basic;
        }

        private GrantManager FillPerformanceFields<T>(T details) where T : NewGrantDetailsPageL<T>
        {
            if (PerformanceTreatmentType == null) details.SelectAnyPerformanceThreatmentType();
            else details.SelectPerformanceTreatmentType(PerformanceTreatmentType);

            if (AwardType != AwardType.PNQ)
                details.SelectPerformanceAwardType(PerformanceAward);

            if (PerformanceAward == PerformanceAwardType.Banking.ToString() || AwardType == AwardType.PNQ)
            {
                if (PerformanceCycle == null) details.SelectAnyPerformanceCycle();
                else details.SelectPerformanceCycle(PerformanceCycle);
            }
            else
            {
                details.SetMetricName(MetricName);
                if (MinimumPerfFactor != null) details.SetMinimumPerfFactor(MinimumPerfFactor);
                if (MaximumPerfFactor != null) details.SetMaximumPerfFactor(MaximumPerfFactor);
            }

            return this;
        }

        public GrantManager CreatePnq()
        {
            GrantType = "PNQ";

            var basic = CreateBasic();
            var details = new NewGrantPnqDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.EnterGrantPrice(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        /// <summary>
        /// not tested!
        /// </summary>
        public GrantManager CreatePsub()
        {
            GrantType = "PSUB";
            PerformanceAward = PerformanceAwardType.Banking.ToString();

            var basic = CreateBasic();
            var details = new NewGrantPsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreatePssb()
        {
            GrantType = "PSSB";
            PerformanceAward = PerformanceAwardType.Banking.ToString();

            var basic = CreateBasic();
            var details = new NewGrantPssDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateCpsub()
        {
            GrantType = "CPSUB";
            PerformanceAward = PerformanceAwardType.Banking.ToString();

            var basic = CreateBasic();
            var details = new NewGrantCpsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreatePssm()
        {
            GrantType = "PSSM";
            PerformanceAward = PerformanceAwardType.Multiplier.ToString();

            var basic = CreateBasic();
            var details = new NewGrantPssDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateCpsum()
        {
            GrantType = "CPSUM";
            PerformanceAward = PerformanceAwardType.Multiplier.ToString();

            var basic = CreateBasic();
            var details = new NewGrantCpsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreatePsum()
        {
            GrantType = "PSUM";
            PerformanceAward = PerformanceAwardType.Multiplier.ToString();

            var basic = CreateBasic();
            var details = new NewGrantPsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            if (ReleaseDateAfterDeferral != null)
                details.EnterReleaseDateAfterDeferral(ReleaseDateAfterDeferral);

            FillPerformanceFields(details);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateSsar()
        {
            GrantType = "SSAR";

            var basic = CreateBasic();
            var details = new NewGrantSsarDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.EnterGrantPrice(GrantPrice);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateCrsu()
        {
            GrantType = "CRSU";

            var basic = CreateBasic();
            var details = new NewGrantCrsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateCsar()
        {
            GrantType = "CSAR";

            var basic = CreateBasic();
            var details = new NewGrantCsarDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.EnterGrantPrice(GrantPrice);

            basic.Next().Create();
            return this;
        }

        /// <summary>
        /// Create default NQSO grant
        /// </summary>
        /// <returns></returns>
        public GrantManager CreateNqso()
        {
            GrantType = "NQSO";

            var basic = CreateBasic();
            var details = new NewGrantNqsoDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.EnterGrantPrice(GrantPrice);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateRsu()
        {
            GrantType = "RSU";

            var basic = CreateBasic();
            var details = new NewGrantRsuDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            if (ReleaseDateAfterDeferral != null)
                details.EnterReleaseDateAfterDeferral(ReleaseDateAfterDeferral);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateRsa()
        {
            GrantType = "RSA";

            var basic = CreateBasic();
            var details = new NewGrantRsaDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateRsp()
        {
            GrantType = "RSP";

            var basic = CreateBasic();
            var details = new NewGrantRspDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.SetMarketPriceAtGrant(GrantPrice);

            basic.Next().Create();
            return this;
        }

        public GrantManager CreateIso()
        {
            GrantType = "ISO";

            var basic = CreateBasic();
            var details = new NewGrantIsoDetails(driver).Load();

            details.EnterSharesGranted(SharesGranted);
            details.EnterGrantPrice(GrantPrice);

            basic.Next().Create();
            return this;
        }


        public GrantManager SaveName(string value)
        {
            GrantNumber = value;
            return this;
        }

        /// <summary>
        /// Activate created grant
        /// </summary>
        /// <returns></returns>
        public GrantsList Activate()
        {
            var page = FilterGrantExpectingResults();
            page.SelectFirst(GrantsList.Column.GrantType, GrantType);
            return GrantsListActions.ActivateSelectedPendingAndConfirm();
        }

        /// <summary>
        /// Open created grant
        /// </summary>
        /// <returns></returns>
        public GrantDetailsProfile Open()
        {
            if (string.IsNullOrEmpty(cachedUrl))
            {
                FilterGrantExpectingResults();
                return OpenGrant();
            }

            driver.Navigate().GoToUrl(cachedUrl);
            return new GrantDetailsProfile(driver).Load();
        }

        /// <summary>
        /// Activates and immediately opens the created grant. Makes less operations compared to Activate().Open() by skipping filtering when opening the grant.
        /// </summary>
        /// <returns></returns>
        public GrantDetailsProfile ActivateAndOpen()
        {
            Activate();
            return OpenGrant();
        }

        private GrantDetailsProfile OpenGrant()
        {
            var page = GrantsList.Open(0);
            Id = page.Id;
            cachedUrl = driver.Url;
            return page;
        }

        /// <summary>
        /// Esures the created grant is deleted
        /// </summary>
        /// <returns></returns>
        public GrantsList Delete()
        {
            var page = FilterGrant();

            if (page.Grid.Count > 0)
            {
                page.SelectFirst(GrantsList.Column.GrantType, GrantType);
                return GrantsListActions.DeleteSelectedAndConfirm();
            }

            return page.FilterReset();
        }
    }
}
