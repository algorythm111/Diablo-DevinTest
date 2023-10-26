using System;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities;

namespace EM.Tests.DataGeneration
{
    public class CompanyGenerator
    {
        private readonly ICompanyRepository _companyRepo;
        private readonly IOracleContext _db;

        public CompanyGenerator(ICompanyRepository companyRepo, IOracleContext context)
        {
            _companyRepo = companyRepo;
            _db = context;
        }

        public Company GenerateCompany()
        {
            // modeled after abcc
            var company = new Company();
            company.CompanyName = Randomizer.RandomString(20);
            company.FiscalYearEnd = "131";
            company.FtpProfile = new FtpProfile();
            company.FtpProfile.ExpirationDate = DateTime.Now.AddYears(10).ToString(CultureInfo.InvariantCulture);
            company.FtpProfile.FtpDomain = "foo";
            company.FtpProfile.Password = "bar";
            company.FtpProfile.PasswordDBI = "baz";
            company.FtpProfile.Username = "blah";
            company.FtpProfile.UseSFTP = false;
            company.PubliclyTradedFlag = true;
            company.ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo();
            company.ExecutiveCompDisclosureInfo.UseMarketPrice = true;
            company.ExecutiveCompDisclosureInfo.UseTaxableGainFMVFromTransaction = true;
            company.ExecutiveCompDisclosureInfo.PriceDay = PriceDay.TransactionDay;
            company.ExecutiveCompDisclosureInfo.FMVBasis = FMVBasis.Close;
            company.ExecutiveCompDisclosureInfo.ExchangeClosedRule = ExchangeClosedRule.NextBusinessDayAfter;
            company.FixSettings = new FixSettings();
            company.FixSettings.ParticipantTaxLocation = ParticipantTaxLocation.Business;
            company.FixSettings.FixTickerSymbol = "BARF";
            company.FixSettings.AutomaticDBIApprovalFlag = true;
            company.FixExerciseSettings = new FixExerciseSettings();
            company.FixExerciseSettings.CompanyAttestation = true;
            company.FixExerciseSettings.CompanyTransAttestationDate = new DateTime(2010, 1, 1);
            company.FixExerciseSettings.NonSale_MinTransactionSpreadAmt = 1;
            company.FixExerciseSettings.NonSale_RequireSOAReleaseForSettlement = false;
            company.FixExerciseSettings.Sale_MinSaleProceedsAmt = 1;
            company.FixExerciseSettings.Sale_MinTransactionSpreadAmt = 1;
            company.FixExerciseSettings.Sale_RequireSOAReleaseForSettlement = false;
            company.FixExerciseSettings.ExerciseDateNonSaleMarketClosedRule = ExerciseRule.AllowExerciseOnCurrentDate;
            company.IsActive = true;
            company.IsProxyCompany = false;
            company.ParticipantPortalChoice = 2;
            company.ParticipantPortalConfiguration = new ParticipantPortalConfiguration();
            company.ParticipantPortalConfiguration.DashboardSettings = new DashboardSettings();
            company.ParticipantPortalConfiguration.DashboardSettings.ActivityStartDate = new DateTime(2010, 1, 1);
            company.ParticipantPortalConfiguration.DashboardSettings.MethodForEstimatedValueColumn = EstimatedValueMethod.Market;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowActionsWidget = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowActivityWidget = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowChartWidget = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowEstimatedValueColumn = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowFMVEstimatedValueColumnHeader = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowFMVModeler = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowNewsAndUpdatesWidget = true;
            company.ParticipantPortalConfiguration.DashboardSettings.SplashScreenMessage = "Now is the time to rise up and show your quality!";
            company.ParticipantPortalConfiguration.LegacyPortalOptions = new LegacyPortalOptions();            
            company.ParticipantPortalConfiguration.OtherSettings = new OtherSettings();
            company.ParticipantPortalConfiguration.OtherSettings.EnablePublicCompanyExerciseWizard = true;
            company.ParticipantPortalConfiguration.OtherSettings.EnableExerciseVisibility = true;
            company.ParticipantPortalConfiguration.OtherSettings.PaymentInstructionsForEmployeeExercise = "payment in blood required.";
            company.ParticipantPortalConfiguration.OtherSettings.ShowRSTaxElectionWizard = true;
            company.ParticipantPortalConfiguration.OtherSettings.SignatureAgreementTextForPrivateCompany = "";
            company.ParticipantPortalConfiguration.PortfolioColumnsSettings = new PortfolioColumnsSettings();            
            company.ParticipantPortalConfiguration.StatementsSettings = new StatementsSettings();
            company.ParticipantPortalConfiguration.StatementsSettings.ShowCustomDatesForStatements = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowExerciseStatement = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantHoldings = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowParticipantGrantStatus = false;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowPortfolioStatement = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowRestrictedBasedAwardTransaction = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowTaxForm6039Form3921ISOExercises = true;
            company.ParticipantPortalConfiguration.StatementsSettings.ShowTaxForm6039Form3922ESPPTransactions = true;
            company.ParticipantPortalConfiguration.TabsSettings = new TabsSettings();            
            company.TaxId = Randomizer.RandomString(8);
            company.PrimaryContactInfo = new ContactInfo();
            company.PrimaryContactInfo.FirstName = "yuppie";
            company.PrimaryContactInfo.LastName = "sauce";
            company.PrimaryContactInfo.Title = "dishwasher";
            company.PrimaryContactInfo.Address = new Address();
            company.PrimaryContactInfo.Address.AddressLine1 = "123 dammit st";
            company.PrimaryContactInfo.Address.AsOfDate = DateTime.Now;
            company.PrimaryContactInfo.Address.City = "Tucson";
            company.PrimaryContactInfo.Address.State = "AZ";
            company.PrimaryContactInfo.Address.PostalCode = "12345";
            company.SecondaryContactInfo = company.PrimaryContactInfo;


            var result = _companyRepo.Create(company, 0, 0);
            company.Id = result.CreatedIds.First();
            _companyRepo.Update(company, 0, 0);

            //var rolemap = new BS__EMS_COMPANY_ROLE();
            //rolemap.ROLEID = 22;
            //rolemap.COMPANYID = company.Id;
            //rolemap.USENEWUX = "Y";
            //_db.BS__EMS_COMPANY_ROLES.Add(rolemap);

            //var usermap = new BS__EMS_COMPANY_ROLE_USER();
            //usermap.ROLEID = 22;
            //usermap.USERID = 1;
            //usermap.COMPANYID = company.Id;
            //usermap.SECURITYLEVEL = 2;
            //usermap.LASTMODDATETIME = DateTime.Now;
            //usermap.LASTMODUSERID = 0;
            //_db.BS__EMS_COMPANY_ROLE_USERS.Add(usermap);
            //_db.SaveChanges();

            return company;
        }

        public void CleanupGeneratedData(int companyId)
        {
            _companyRepo.Delete(companyId);
        }

    }
}
