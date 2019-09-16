using System;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Enums;

namespace EM.Tests.Core.Factory
{
    public static class CompanyFactory
    {
        public static Company CreateCompany(string name = null, bool isBaml = false)
        {
            var companyName = name ?? "~" + StaticRandom.GetString();

            return new Company()
            {
                GrantLabelInfo = new LabelInfo(),
                ParticipantLabelInfo = new LabelInfo(),

                Id = 0x10000000, // When Id = 0, the server returns Error 400: 'Id' must be greater than '0'.
                BrokerId = 0,
                ChannelPartnerId = 0,
                ClientCompanyId = "QA_" + StaticRandom.GetLowercaseLatinLetters(9),
                DedicatedFixBrokerId = 0,
                HasBoxApiKey = false,
                IsProxyCompany = false,
                LegacyHRPC = false,
                ParticipantPortalChoice = 0,
                Secretary = "secretary",
                ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                {
                    DisplayLine1 = "Diablo Automation",
                    DisplayLine2 = "Grants",
                    DisplayLine3 = "ESPP",
                    LegacyPortalOptions = new LegacyPortalOptions()
                    {
                        AllowSalePriceEntryOnModeling = true,
                        AlwaysShowPlanColumn = true,
                        SetMarketPriceToZeroOnPortfolio = false,
                        ShowBrokerInfo = true,
                        ShowCompanyNameOnHeader = true,
                        ShowFMVOnGridIfSingle = true,
                        ShowFMVOnHeader = true,
                        ShowRSElectionsWizard = true,
                        ShowSalePriceAsNAOnExerciseDetail = false,
                        ShowSecuritiesListOnTransactionPage = false,
                    },
                    OtherSettings = new OtherSettings()
                    {
                        EnableCashDivVisibility = true,
                        EnableExerciseVisibility = false,
                        EnablePublicCompanyExerciseWizard = false,
                        MarketPriceChoice = "U",
                        MarketPriceSecurityId = 0,
                        PaymentInstructionsForEmployeeExercise = "Testing the Submit Tax Election Confirmation Text",
                        ShowFMVPortfolioInDetailsSummary = false,
                        ShowRSTaxElectionWizard = true,
                        ShowTerminationDetailsOnGrantDetailsView = true,
                    },
                    ParticipantPortalLabels = "{\"chart\":{\"options_vested_exercisable\":\"Vest Exer\",\"options_unvested_exercisable\":\"UnVest Exer\",\"options_unvested\":\"Unvest Opt\",\"options_exercise_pending\":\"Exer Pend\",\"awards_unvested\":\"Unvest Awr\",\"awards_releaseable\":\"Rel Awards\",\"awards_deferred_vested\":\"Awards Def\",\"awards_earnable_perf\":\"Earn Perf AW\",\"options_earnable_perf\":\"Earn Perf Gr\",\"options_perf_exercisable\":\"Perf Gr Ex\",\"shares_owned_rsa\":\"Res Shr Awards\",\"shares_owned\":\"Shares\"}}",
                    ParticipantPortalMessage = "Testing Message",
                    PortfolioColumnsSettings = new PortfolioColumnsSettings()
                    {
                        PACancelled = true,
                        PACurrMktShare = false,
                        PADeferredVested = true,
                        PAGrantDate = true,
                        PAGrantNumber = true,
                        PAGrantType = true,
                        PAGranted = true,
                        PAPlan = false,
                        PAReleasable = true,
                        PAReleased = true,
                        PAUnvested = false,
                        PAUnvestedValue = false,
                        PAValAtGrant = false,
                        PAVested = false,
                        PAVestedValue = false,
                        RACancelled = true,
                        RACurrMktShare = true,
                        RADeferredVested = true,
                        RAGrantDate = true,
                        RAGrantNumber = true,
                        RAGrantType = true,
                        RAGranted = true,
                        RAPlan = true,
                        RAReleasable = true,
                        RAReleased = true,
                        RAUnvested = true,
                        RAUnvestedValue = true,
                        RAValAtGrant = true,
                        RAVested = true,
                        RAVestedValue = true,
                        SOCancelled = true,
                        SOCurrMktShare = true,
                        SOExercisable = true,
                        SOExercisableValue = false,
                        SOExercisePending = true,
                        SOExercised = true,
                        SOGrantDate = true,
                        SOGrantNumber = true,
                        SOGrantPrice = true,
                        SOGrantType = true,
                        SOGranted = true,
                        SOPlan = true,
                        SOUnvested = true,
                        SOUnvestedValue = true,
                        SOVested = true,
                        SOVestedValue = true,
                        CDId = true,
                        CDIssueDate = true,
                        CDPrincipal = true,
                        CDInterestRate = true,
                        CDInterestAccrued = true,
                        CDConversionPrice = true,
                        CDDiscountPercent = true,
                        CDDiscountPrice = true,
                        CDEstimatedConversionShares = true,
                        CDConversionSecurity = true,
                        CDConverted = true,
                        CDConversionDate = true,
                        CDMaturityDate = true,
                        SFId = true,
                        SFIssueDate = true,
                        SFPrincipal = true,
                        SFConversionPrice = true,
                        SFDiscountPercent = true,
                        SFDiscountPrice = true,
                        SFEstimatedConversionShares = true,
                        SFConversionSecurity = true,
                        SFConverted = true,
                        SFConversionDate = true
                    },
                    PortfolioPageSettings = new PortfolioPageSettings()
                    {
                        ShowAllCanceledGrants = true,
                        ShowAllRepricedGrants = true,
                        ShowLongShares = false
                    },
                    StatementsSettings = new StatementsSettings()
                    {
                        ShowCustomDatesForStatements = true,
                        ShowESSPPartSummary = false,
                        ShowExerciseStatement = true,
                        ShowOptionsOutstandInTheMoney = false,
                        ShowOptionsSARExercise = false,
                        ShowParticipantHoldings = true,
                        ShowPortfolioStatement = true,
                        ShowReleaseSummary = false,
                        ShowRestrictedBasedAwardTransaction = true,
                        ShowTaxForm6039Form3921ISOExercises = false,
                        ShowTaxForm6039Form3922ESPPTransactions = false,
                    },
                    TabsSettings = new TabsSettings()
                    {
                        DashboardTabText = "Dashboard",
                        DocumentsTabText = "Documents",
                        ESPPTabText = "ESPP",
                        PortfolioTabText = "Portfolio",
                        SharesOwnedTabText = "Blocked Shares Issued Tab",
                        ShowDashboardTab = true,
                        ShowDocumentsTab = true,
                        ShowESPPTab = false,
                        ShowPortfolioTab = true,
                        ShowSharesIssuedTab = false,
                        ShowTransactionsTab = true,
                        TransactionsTabText = "Transactions",
                    }
                },
                President = "president",

                IsActive = true,
                FiscalYearEnd = "12/31",

                PubliclyTradedFlag = false,
                CompanyName = companyName,
                WebAddress = "certent.com",
                CompanyAddress = new BusinessLogic.Common.Address()
                {
                    AddressLine1 = "4683 Chabot Dr.",
                    AddressLine2 = "Suite 260",
                    City = "Pleasanton",
                    Country = TestData.CountryCode.UnitedStates,
                    State = TestData.StateCode.California,
                    PostalCode = "94863",
                    AddressType = AddressType.Residential,
                    AsOfDate = new DateTime(2001, 1, 1)
                },
                PrimaryContactInfo = new BusinessLogic.Common.ContactInfo()
                {
                    FirstName = "John",
                    MiddleInitial = "A",
                    LastName = "Smith",
                    Address = new BusinessLogic.Common.Address()
                    {
                        AddressLine1 = "7896 Center",
                        AddressLine2 = "Suite #9",
                        AddressType = AddressType.Residential,
                        City = "Pleasanton",
                        State = TestData.StateCode.California,
                        PostalCode = "56789",
                        AsOfDate = new DateTime(2001, 1, 1),
                    },
                    OfficePhone = "8012551234",
                    Email = "Companyemail@anyemail.com",
                },

                DateFormat = BusinessLogic.Companies.Enums.DateFormatEnum.Mmddyyyy,
                Currency = "United States Dollar ($)",
                TransferAgentId = isBaml ? 0 : 100943, // ABC Sample Company
                DTCIdentifier = "ABC12345",
                CUSIP = "54321234",
                StateOfIncorporation = isBaml ? 1592581 : 905369, //TestData.State.California, ???
                TaxId = "78-9456789",
                UseBankingForIncremental = false, // Vesting Processing Date
                // Fix Security Id ??
                // tax location ??
                ReportParametersOnCsv = "None",
                DeuPrecision = 0,
                RevertSSOonTermination = false,
                HideInteractive = "Y",

                FtpProfile = new BusinessLogic.Common.FtpProfile()
                {
                    Password = "Password123@",
                    ExpirationDate = "8/18/2020 12:00:00 AM",
                },
                ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo()
                {
                    UseTaxableGainFMVFromTransaction = false,
                    UseMarketPrice = false,
                    FMVBasis = BusinessLogic.Plans.Enums.FMVBasis.Close,
                    PriceDay = BusinessLogic.Plans.Enums.PriceDay.TransactionDay,
                    ExchangeClosedRule = BusinessLogic.Plans.Enums.ExchangeClosedRule.FirstBusinessDayPrior,
                },
                FixExerciseSettings = new FixExerciseSettings()
                {
                    AllowElectionSDSFixOrdersWhenExchClosed = true,
                    CompanyAttestation = false,
                    CompanyTransAttestationDate = null,
                    ExerciseDateNonSaleMarketClosedRule = BusinessLogic.Companies.Enums.ExerciseRule.AllowExerciseOnCurrentDate,
                    NonSale_MinTransactionSpreadAmt = 0,
                    NonSale_RequireSOAReleaseForSettlement = false,
                    Sale_MinSaleProceedsAmt = 0,
                    Sale_MinTransactionSpreadAmt = 0,
                    Sale_RequireSOAReleaseForSettlement = false,
                },
                FixSettings = new FixSettings()
                {
                    AutomaticDBIApprovalFlag = false,
                    FixTickerSymbol = "ABCD",
                    ParticipantTaxLocation = ParticipantTaxLocation.Residence,
                }
            };
        }
    }
}
