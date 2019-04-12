/************************************************************************
                                                        ___,------,
             _,--.---.                         __,--'         /
           ,' _,'_`._ \                    _,-'           ___,|
          ;--'       `^-.                ,'        __,---'   ||
        ,'               \             ,'      _,-'          ||
       /                  \         _,'     ,-'              ||
      :                    .      ,'     _,'                 |:
      |                    :     `.    ,'                    |:
      |           _,-      |       `-,'                      ::
     ,'____ ,  ,-'  `.   , |,         `.                     : \
     ,'    `-,'       ) / \/ \          \                     : :
     |      _\   o _,-'    '-.           `.                    \ \
      `o_,-'  `-,-' ____   ,` )-.______,'  `.                   : :
       \-\    _,---'    `-. -'.\  `.  /     `.                  \  \
        / `--'             `.   \   \:        \                  \,.\
       (              ____,  \  |    \\        \                 :\ \\
        )         _,-'    `   | |    | \        \                 \\_\\
       /      _,-'            | |   ,'-`._      _\                 \,'
       `-----' |`-.           ;/   (__ ,' `-. _;-'`\           _,--'
     ,'        |   `._     _,' \-._/  Y    ,-'      \      _,-'
    /        _ |      `---'    :,-|   |    `     _,-'\_,--'   \
   :          `|       \`-._   /  |   '     `.,-' `._`         \
   |           _\_    _,\/ _,-'|                     `-._       \
   :   ,-         `.-'_,--'    \                         `       \
   | ,'           ,--'      _,--\           _,                    :
    )         .    \___,---'   ) `-.____,--'                      |
   _\    .     `    ||        :            \                      ;
 ,'  \    `.    )--' ;        |             `-.                  /
|     \     ;--^._,-'         |                `-._            _/_\
\    ,'`---'                  |                    `--._____,-'_'  \
 \_,'                         `._                          _,-'     `
                                 - -.___           __,---'
                          ,'             `---------'
                        ,'
*****************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Brokers;
using EM.Entities.Companies;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using EM.BusinessLogic.Plans.Enums;

namespace EM.Entities.Repositories
{
    public class CompanyRepository : SessionInfoRepository, ICompanyRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IBrokerRepository _brokerRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        public CompanyRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository, ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        public Company GetCompanyById(int companyId)
        {
            var company = QueryCompanies(companyId).FirstOrDefault() ?? new Company();
            if (company.ParticipantPortalConfiguration.CompanyLogo == null)
            {
                var logo = context.EMS_COMPANY_FILES.Where(f => f.TYPEID == 3 && f.COMPANYID == companyId).Join(context.EMS_COMPANY_FILE_DATA, f => f.FILEID, fd => fd.FILEID,
                    (f, fd) => new {Logo = fd.DATA});

                company.ParticipantPortalConfiguration.CompanyLogo = logo.FirstOrDefault()?.Logo;
            }
            return company;
        }

        public Company GetBasicCompanyById(int companyId)
        {
            var entity = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(c => new
            {
                Id = c.COMPANYID,
                CompanyName = c.COMPANYNAME,
                DateFormat = c.BS__LOOKUP_VALUE.Where(lv => lv.COMPANYID == c.COMPANYID && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION),
                Status = c.STATUS,
                SetupPeriodEndDate = c.SETUPPERIODENDDATE,
                DeuPrecision = c.DEUPRECISION,
                ClientCompanyId = c.CLIENTCOMPANYID,
                City = c.CITY,
                State = c.STATE,
                ChannelPartnerId = c.CHANNELPARTNERID,
                HideEquityholderCode = c.HIDEPARTICIPANTID,
                ShowChat = c.SHOWCHAT,
                publiclyTraded = c.PUBLICLYTRADED,
                HideInteractive = c.EMS_COMPANY_EXTENDED.HIDEINTERACTIVE
            }).FirstOrDefault();

            var internalId = context.Database.SqlQuery<int>("SELECT nt.INTERNALID FROM NETSUITE_CUST_DATA nt, BS__EMS_COMPANY cc WHERE cc.companyid = :companyId AND trim(nt.CUSTENTITY_EASI_EMS_ID) = to_char(cc.companyid)", companyId).FirstOrDefault();

            return new Company()
            {
                Id = entity.Id.ToInt(),
                CompanyName = entity.CompanyName,
                ClientCompanyId = entity.ClientCompanyId,
                DateFormat = DateFormatTranslator.TranslateDateFormat(entity.DateFormat),
                IsActive = entity.Status == "A",
                ConnectorTypes = context.EMS_CONNECTOR_COMPANY.Where(x => x.COMPANYID == companyId).Select(x => x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE).ToList(),
                LegacyHRPC = context.EMS_INTG.Count(x => x.COMPANYID == companyId) > 0 ? true : false,
                IsCapTableAnalyticsCompany = IsCapTableAnalyticsCompany(companyId),
                ShowBrokerJurisdiction = GetShowBrokerJurisdictionFlag(companyId),
                SetupPeriodEndDate = entity.SetupPeriodEndDate,
                DeuPrecision = entity.DeuPrecision.ToInt(),
                ChannelPartnerId = entity.ChannelPartnerId.ToInt(),
                HideEquityholderCode = entity.HideEquityholderCode,
                PubliclyTradedFlag = entity.publiclyTraded?.ToUpper() == "Y",
                ShowChat = entity.ShowChat == "Y" ? true : false,
                NetsuiteInternalId = internalId,
                CompanyAddress = new Address()
                {
                    City = entity.City,
                    State = entity.State
                },
                HideInteractive = entity.HideInteractive
            };
        }

        public List<Company> GetCompanies()
        {
            return QueryCompanies(null) ?? new List<Company>();
        }

        public CompanyExtendedShallow GetCompanyExtendedById(int companyId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            var companyRaw = context.Database.SqlQuery<CompanyExtendedRaw>(
                @"begin pkg_ems_company.sp_get_company_extended(in_companyid => :COMPANYID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).FirstOrDefault();
            var companyExtended = companyRaw == null ? new CompanyExtendedShallow() : MapRawToBusinessObject(companyRaw);
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: 1",
            System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds);
            return companyExtended;
        }

        private CompanyExtendedShallow MapRawToBusinessObject(CompanyExtendedRaw raw)
        {
            var companyExtended = new CompanyExtendedShallow()
            {
                CUSIP = raw.CUSIP,
                DTCIdentifier = raw.DTC,
                ExecutiveCompDisclosureInfo = new ExecutiveCompDisclosureInfo()
                {
                    ExchangeClosedRule = raw.EXECCOMPDISCLOSUREEXCLOSED != null ? ExchangeClosedRuleTranslator.TranslateExchangeClosedRule(raw.EXECCOMPDISCLOSUREEXCLOSED) : (ExchangeClosedRule?)null,
                    FMVBasis = raw.EXECCOMPDISCLOSUREBASIS != null ? FMVBasisTranslator.TranslateFMVBasis(raw.EXECCOMPDISCLOSUREBASIS) : (FMVBasis?)null,
                    PriceDay = raw.EXECCOMPDISCLOSUREPRICEDAY != null ? PriceDayTranslator.TranslatePriceDay(raw.EXECCOMPDISCLOSUREPRICEDAY) : (PriceDay?)null,
                    UseTaxableGainFMVFromTransaction = string.Equals(raw.EXECCOMPDISCLOSUREGAINPRICE ?? string.Empty, "T", StringComparison.InvariantCultureIgnoreCase)
                },
                Id = raw.COMPANYID.ToInt(),
                ParticipantPortalChoice = raw.PPTPORTALCHOICE.ToInt(),
                ParticipantPortalConfiguration = new ParticipantPortalConfiguration()
                {
                    DashboardSettings = new DashboardSettings()
                    {
                        ActivityStartDate = raw.PPT_ACTIVITYSTARTDATE,
                        MethodForEstimatedValueColumn = raw.PPT_CHART_EST_VALUE_METHOD != null ? EstimatedValueMethodTranslator.TranslateEstimatedValueMethod(raw.PPT_CHART_EST_VALUE_METHOD) : EstimatedValueMethod.Market,
                        ShowActionsWidget = string.Equals(raw.PPT_DASH_SHOW_ACTIONS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowActivityWidget = string.Equals(raw.PPT_DASH_SHOW_ACTIVITY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowChartWidget = string.Equals(raw.PPT_DASH_SHOW_CHART ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowEstimatedValueColumn = string.Equals(raw.ISDISPVALUE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVEstimatedValueColumnHeader = string.Equals(raw.PPT_CHART_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVModeler = string.Equals(raw.PPT_DASH_CHART_MODELER ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowNewsAndUpdatesWidget = string.Equals(raw.PPT_DASH_SHOW_NEWS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SplashScreenMessage = raw.SPLASHSCREENMESSAGE
                    },
                    DisplayLine1 = raw.DISPLAYLINE1,
                    DisplayLine2 = raw.DISPLAYLINE2,
                    DisplayLine3 = raw.DISPLAYLINE3,
                    LegacyPortalOptions = new LegacyPortalOptions()
                    {
                        AllowSalePriceEntryOnModeling = string.Equals(raw.ALLOWPPTSALEPRICEENTRY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        AlwaysShowPlanColumn = string.Equals(raw.PPT_LGCY_GRID_SHOW_PLAN_COL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SetMarketPriceToZeroOnPortfolio = string.Equals(raw.ZEROMARKETPRICE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowBrokerInfo = string.Equals(raw.PPT_ENABLE_BROKER_INFO ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowCompanyNameOnHeader = string.Equals(raw.PPT_LGCY_HDR_SHOW_COMPANY_NAME ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVOnGridIfSingle = string.Equals(raw.PPT_LGCY_GRID_HDR_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVOnHeader = string.Equals(raw.PPT_LGCY_HDR_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowRSElectionsWizard = string.Equals(raw.SHOWRSTAXELECTIONWIZARD ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowSalePriceAsNAOnExerciseDetail = string.Equals(raw.PPTPORTSHOWSALESASNAONEXERCISE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowSecuritiesListOnTransactionPage = string.Equals(raw.PPTPORTALSHOWSECURITIESLIST ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    OtherSettings = new OtherSettings()
                    {
                        EnableCashDivVisibility = string.Equals(raw.PPT_ENBL_CASHDIV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        EnableExerciseVisibility = string.Equals(raw.PPT_ENBL_EXER ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        EnablePublicCompanyExerciseWizard = string.Equals(raw.PPT_ENBL_EXER_FIXORDERS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        MarketPriceChoice = raw.PPTPORTALSECURITYPRICECHOICE,
                        MarketPriceSecurityId = (int?)raw.PPTPORTALMARKETPRICESECURITYID,
                        PaymentInstructionsForEmployeeExercise = raw.EMPEXERCISEMESSAGE,
                        ShowFMVPortfolioInDetailsSummary = string.Equals(raw.PPT_GRANT_DETAILS_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowRSTaxElectionWizard = string.Equals(raw.PPT_RSTAX_ELECT_WIZ ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowTerminationDetailsOnGrantDetailsView = string.Equals(raw.PPT_GRNTDET_TERMDET ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    ParticipantPortalLabels = raw.PPT_LABELS,
                    PortfolioColumnsSettings = new PortfolioColumnsSettings()
                    {
                        PACancelled = string.Equals(raw.PPT_PC_PACANCELLED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PACurrMktShare = string.Equals(raw.PPT_PC_PACURRMKTSHARE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PADeferredVested = string.Equals(raw.PPT_PC_PADEFERREDVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAGrantDate = string.Equals(raw.PPT_PC_PAGRANTDATE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAGranted = string.Equals(raw.PPT_PC_PAGRANTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAGrantNumber = string.Equals(raw.PPT_PC_PAGRANTNUM ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAGrantType = string.Equals(raw.PPT_PC_PAGRANTTYPE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAPlan = string.Equals(raw.PPT_PC_PAPLAN ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAReleasable = string.Equals(raw.PPT_PC_PARELEASABLE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAReleased = string.Equals(raw.PPT_PC_PARELEASED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAUnvested = string.Equals(raw.PPT_PC_PAUNVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAUnvestedValue = string.Equals(raw.PPT_PC_PAUNVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAValAtGrant = string.Equals(raw.PPT_PC_PAVALATGRANT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAVested = string.Equals(raw.PPT_PC_PAVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAVestedValue = string.Equals(raw.PPT_PC_PAVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RACancelled = string.Equals(raw.PPT_PC_RACANCELLED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RACurrMktShare = string.Equals(raw.PPT_PC_RACURRMKTSHARE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RADeferredVested = string.Equals(raw.PPT_PC_RADEFERREDVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantDate = string.Equals(raw.PPT_PC_RAGRANTDATE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGranted = string.Equals(raw.PPT_PC_RAGRANTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantNumber = string.Equals(raw.PPT_PC_RAGRANTNUM ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantType = string.Equals(raw.PPT_PC_RAGRANTTYPE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAPlan = string.Equals(raw.PPT_PC_RAPLAN ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAReleasable = string.Equals(raw.PPT_PC_RARELEASABLE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAReleased = string.Equals(raw.PPT_PC_RARELEASED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAUnvested = string.Equals(raw.PPT_PC_RAUNVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAUnvestedValue = string.Equals(raw.PPT_PC_RAUNVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAValAtGrant = string.Equals(raw.PPT_PC_RAVALATGRANT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAVested = string.Equals(raw.PPT_PC_RAVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAVestedValue = string.Equals(raw.PPT_PC_RAVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOCancelled = string.Equals(raw.PPT_PC_SOCANCELLED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOCurrMktShare = string.Equals(raw.PPT_PC_SOCURRMKTSHARE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOExercisable = string.Equals(raw.PPT_PC_SOEXERCISABLE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOExercisableValue = string.Equals(raw.PPT_PC_SOEXERCISABLEVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOExercised = string.Equals(raw.PPT_PC_SOEXERCISED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOExercisePending = string.Equals(raw.PPT_PC_SOEXERCISEPEND ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGrantDate = string.Equals(raw.PPT_PC_SOGRANTDATE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGranted = string.Equals(raw.PPT_PC_SOGRANTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGrantNumber = string.Equals(raw.PPT_PC_SOGRANTNUM ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGrantPrice = string.Equals(raw.PPT_PC_SOGRANTPRICE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGrantType = string.Equals(raw.PPT_PC_SOGRANTTYPE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOPlan = string.Equals(raw.PPT_PC_SOPLAN ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOUnvested = string.Equals(raw.PPT_PC_SOUNVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOUnvestedValue = string.Equals(raw.PPT_PC_SOUNVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOVested = string.Equals(raw.PPT_PC_SOVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOVestedValue = string.Equals(raw.PPT_PC_SOVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    PortfolioPageSettings = new PortfolioPageSettings()
                    {
                        ShowAllCanceledGrants = string.Equals(raw.PPT_PRT_SHOWCANCELEDGRANTS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowAllRepricedGrants = string.Equals(raw.PPT_PRT_SHOWREPRICEDGRANTS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    StatementsSettings = new StatementsSettings()
                    {
                        ShowCustomDatesForStatements = string.Equals(raw.PPT_REPORT_ENABLE_DATE_RANGE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowESSPPartSummary = string.Equals(raw.PPT_RPT_ESSPPARTSUMMARY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowExerciseStatement = string.Equals(raw.PPT_RPT_EXERCISESTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowOptionsOutstandInTheMoney = string.Equals(raw.PPT_RPT_OPTOUTSTANDINTHEMONEY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowOptionsSARExercise = string.Equals(raw.PPT_RPT_OPTIONSAREXERCISE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowParticipantHoldings = string.Equals(raw.PPT_RPT_HOLDINGSTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowPortfolioStatement = string.Equals(raw.PPT_RPT_PORTFOLIOSTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowReleaseSummary = string.Equals(raw.PPT_RPT_RELEASESUMMARY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowRestrictedBasedAwardTransaction = string.Equals(raw.PPT_RPT_RSUSTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowTaxForm6039Form3921ISOExercises = string.Equals(raw.PPT_RPT_TAX_3921 ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowTaxForm6039Form3922ESPPTransactions = string.Equals(raw.PPT_RPT_TAX_3922 ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    TabsSettings = new TabsSettings()
                    {
                        DashboardTabText = raw.PPT_TAB_DASHBOARD,
                        DocumentsTabText = raw.PPT_TAB_DOCUMENTS,
                        ESPPTabText = raw.PPT_TAB_ESPP,
                        PortfolioTabText = raw.PPT_TAB_PORTFOLIO,
                        SharesOwnedTabText = raw.PPT_TAB_SHARESOWNED,
                        ShowDashboardTab = string.Equals(raw.PPT_SHOWDASHBOARD ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowDocumentsTab = string.Equals(raw.PPT_SHOWDOCUMENTS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowESPPTab = string.Equals(raw.PPT_SHOWESPP ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowPortfolioTab = string.Equals(raw.PPT_SHOWPORTFOLIO ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowSharesIssuedTab = string.Equals(raw.PPT_SHOWSHAREISSUES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowTransactionsTab = string.Equals(raw.PPT_SHOWTRANSACTIONS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        TransactionsTabText = raw.PPT_TAB_TRANSACTIONS
                    }
                }
            };
            return companyExtended;
        }

        private List<Company> QueryCompanies(int? companyId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY>();
            if (companyId.HasValue) predicate = predicate.And(x => x.COMPANYID == companyId.Value);

            var entities = context.BS__EMS_COMPANIES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.COMPANYID,
                Status = x.STATUS, //x.STATUS defaulting to active
                CompanyName = x.COMPANYNAME,
                WebAddress = x.WEBSITEADDRESS,
                PubliclyTradedFlag = x.PUBLICLYTRADED,
                President = x.PRESIDENT,
                Secretary = x.SECRETARY,
                DateFormat = x.BS__LOOKUP_VALUE.Where(lv => lv.COMPANYID == x.COMPANYID && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE").Max(lv => lv.DESCRIPTION),
                Currency = x.BS__LOOKUP_VALUE.Where(lv => lv.COMPANYID == x.COMPANYID && lv.LOOKUPCATEGORYID == 24).Max(lv => lv.VALUE),
                TransferAgentId = x.TRANSFERAGENTID,
                DTCIdentifier = x.EMS_COMPANY_EXTENDED.DTC,
                UseBankingForIncremental = x.USEBANKINGFORINCREMENTAL,
                RevertSSOonTerm = x.ONTERMINATIONDISABLESSO,
                Cusip = x.EMS_COMPANY_EXTENDED.CUSIP,
                StateOfIncorporation = x.BS__LOOKUP_VALUE.Where(lv => lv.COMPANYID == x.COMPANYID && lv.LOOKUPID == x.INCORPSTATELOOKUPID).Max(lv => (decimal?)lv.LOOKUPID),
                TaxId = x.TAXID,
                BrokerId = x.BROKERID,
                DefaultFixBrokerID = x.COMPANYDEDICATEDFIXBROKER,
                FiscalYearEnd = x.FISCALYEAREND,
                ChannelPartnerId = x.CHANNELPARTNERID,
                SetupPeriodEndDate = x.SETUPPERIODENDDATE,
                ReportParametersOnCSV = x.REPORTPARAMETERSONCSV,
                DeuPrecision = x.DEUPRECISION,
                C_AddressLine1 = x.ADDRESSLINE1,
                C_AddressLine2 = x.ADDRESSLINE2,
                C_City = x.CITY,
                C_State = x.STATE,
                C_ZipCode = x.ZIPCODE,
                C_Country = x.COUNTRY,
                PrimaryContact = context.BS__EMS_CONTACT_INFO.Where(ci => ci.COMPANYID == x.COMPANYID && ci.CONTACTINFOID == x.PRIMARYCONTACTID).ToList(),
                //SecondaryContact = context.BS__EMS_CONTACT_INFO.Where(ci => ci.COMPANYID == x.COMPANYID && ci.CONTACTINFOID == x.CONTACTINFOID)
                M_ClientCompanyID = x.CLIENTCOMPANYID,
                M_SetupPeriodEndDate = x.SETUPPERIODENDDATE,
                M_ChannelPartnerId = x.CHANNELPARTNERID,
                FtpPassword = x.FTPPASSWORD,
                FtpDomain = x.EMS_AUTOEX_COMPANY_CONFIG.FTPADDRESS,
                FtpUserName = x.EMS_AUTOEX_COMPANY_CONFIG.FTPUSERNAME,
                FtpPasswordDBI = x.EMS_AUTOEX_COMPANY_CONFIG.FTPPASSWORD,
                FtpUseSFTP = x.EMS_AUTOEX_COMPANY_CONFIG.FTPSFLAG,
                FtpExpirationDate = OracleFunctions.F_WRAP_PKG_EMS_SERV_U(x.CLIENTCOMPANYID),
                ParticipantPortalChoice = x.EMS_COMPANY_EXTENDED.PPTPORTALCHOICE,
                IsCapTableAnalyticsCompany = x.CAPTABLEANALYTICSFLAG,
                HasBoxApiKey = context.EMS_VENDOR_SERVICES
                                        .Where(s => s.SERVICETYPE == "BOXUPLOAD" && s.STATUS == "ACTIVE")
                                        .Join(context.EMS_VENDOR_COMPANY.Where(c => c.COMPANYID == x.COMPANYID && c.STATUS == "ACTIVE"),
                                             svc => svc.ID,
                                             cmpny => cmpny.VENDOR_SERVICE_ID,
                                             (svc, cmpny) => new { ApiKey = cmpny.APIKEY }).Max(j => j.ApiKey),
                ExecComp_DisclosureGainPrice = x.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREGAINPRICE,
                ExecComp_FMVBasis = x.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREBASIS,
                ExecComp_PriceDay = x.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREPRICEDAY,
                ExecComp_ExchangeClosedRule = x.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREEXCLOSED,
                Fix_ParticipantTaxLocationCode = x.PARTICIPANTTAXLOCATIONCODE,
                Fix_AutomaticDBIApprovalFlag = x.DBIAUTOMATICAPPROVALFLAG,
                Fix_FixTickerSymbol = x.TICKERSYMBOL,
                FixS_CompanyAttestation = x.COMPANYTRANSATTESTATIONDATE,
                FixS_ExerciseDateNonSaleMarketClosedRule = x.EXERDATENONSALEMKTCLOSEDRULE,
                FixS_Sale_RequireSOARReleaseForSettlement = x.SOARELREQSETTLEMENTSALE,
                FixS_NonSale_RequireSOARReleaseForSettlement = x.SOARELREQSETTLEMENTNONSALE,
                FixS_Sale_MinTransactionSpreadAmt = x.MINIMUMSALEEXERCISESPREAD,
                FixS_Sale_MinSaleProceedsAmt = x.MINIMUMSALEPROCEEDS,
                FixS_NonSale_MinTransactionSpreadAmt = x.MINIMUMNONSALEEXERCISESPREAD,
                FixS_AllowElectionSDSFixOrdersWhenExchClosed = x.ALLOWSDSFIXELECTEDMKTCLOSED,
                PPC_DisplayLine1 = x.EMS_COMPANY_EXTENDED.DISPLAYLINE1,
                PPC_DisplayLine2 = x.EMS_COMPANY_EXTENDED.DISPLAYLINE2,
                PPC_DisplayLine3 = x.EMS_COMPANY_EXTENDED.DISPLAYLINE3,
                PPC_ParticipantPortalLabels = x.EMS_COMPANY_EXTENDED.PPT_LABELS,
                PPC_ParticipantPortalMessage = context.EMS_PARTICIPANT_HOME_PAGE_MSGS.Where(pm => pm.COMPANYID == x.COMPANYID).Max(pm => pm.MESSAGE),
                L_SetMarketPriceToZeroOnPortfolio = x.EMS_COMPANY_EXTENDED.ZEROMARKETPRICE,
                L_ShowSalePriceAsNAOnExerciseDetail = x.EMS_COMPANY_EXTENDED.PPTPORTSHOWSALESASNAONEXERCISE,
                L_ShowSecuritiesListOnTransactionPage = x.EMS_COMPANY_EXTENDED.PPTPORTALSHOWSECURITIESLIST,
                L_ShowRSElectionsWizard = x.EMS_COMPANY_EXTENDED.SHOWRSTAXELECTIONWIZARD,
                L_AllowSalePriceEntryOnModeling = x.EMS_COMPANY_EXTENDED.ALLOWPPTSALEPRICEENTRY,
                L_ShowFMVOnHeader = x.EMS_COMPANY_EXTENDED.PPT_LGCY_HDR_SHOW_FMV,
                L_ShowFMVOnGridIfSingle = x.EMS_COMPANY_EXTENDED.PPT_LGCY_GRID_HDR_SHOW_FMV,
                L_ShowCompanyNameOnHeader = x.EMS_COMPANY_EXTENDED.PPT_LGCY_HDR_SHOW_COMPANY_NAME,
                L_AlwaysShowPlanColumn = x.EMS_COMPANY_EXTENDED.PPT_LGCY_GRID_SHOW_PLAN_COL,
                L_ShowBrokerInfo = x.EMS_COMPANY_EXTENDED.PPT_ENABLE_BROKER_INFO,
                DS_SplashScreenMessage = x.EMS_COMPANY_EXTENDED.SPLASHSCREENMESSAGE,
                DS_ShowActionsWidget = x.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_ACTIONS,
                DS_ShowNewsAndUpdatesWidget = x.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_NEWS,
                DS_ActivityStartDate = (DateTime?)x.EMS_COMPANY_EXTENDED.PPT_ACTIVITYSTARTDATE ?? null,
                DS_ShowActivityWidget = x.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_ACTIVITY,
                DS_ShowChartWidget = x.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_CHART,
                DS_ShowEstimatedValueColumn = x.EMS_COMPANY_EXTENDED.ISDISPVALUE,
                DS_MethodForEstimatedValueColumn = x.EMS_COMPANY_EXTENDED.PPT_CHART_EST_VALUE_METHOD,
                DS_ShowFMVEstimatedValueColumnHeader = x.EMS_COMPANY_EXTENDED.PPT_CHART_SHOW_FMV,
                DS_ShowFMVModeler = x.EMS_COMPANY_EXTENDED.PPT_DASH_CHART_MODELER,
                OS_ShowFMVPortfolioInDetailsSummary = x.EMS_COMPANY_EXTENDED.PPT_GRANT_DETAILS_SHOW_FMV,
                OS_ShowTerminationDetailsOnGrantDetailsView = x.EMS_COMPANY_EXTENDED.PPT_GRNTDET_TERMDET,
                OS_ShowRSTaxElectionWizard = x.EMS_COMPANY_EXTENDED.PPT_RSTAX_ELECT_WIZ,
                OS_PaymentInstructionsForEmployeeExercise = x.EMS_COMPANY_EXTENDED.EMPEXERCISEMESSAGE,
                OS_EnableExerciseVisibility = x.EMS_COMPANY_EXTENDED.PPT_ENBL_EXER,
                OS_EnableCashDivVisibility = x.EMS_COMPANY_EXTENDED.PPT_ENBL_CASHDIV,
                OS_EnablePublicCompanyExerciseWizard = x.EMS_COMPANY_EXTENDED.PPT_ENBL_EXER_FIXORDERS,
                OS_MarketPriceChoice = x.EMS_COMPANY_EXTENDED.PPTPORTALSECURITYPRICECHOICE,
                OS_MarketPriceSecurityId = x.EMS_COMPANY_EXTENDED.PPTPORTALMARKETPRICESECURITYID,
                TS_ShowDashboardTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWDASHBOARD,
                TS_ShowPortfolioTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWPORTFOLIO,
                TS_ShowTransactionsTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWTRANSACTIONS,
                TS_ShowSharesIssuedTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWSHAREISSUES,
                TS_ShowESPPTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWESPP,
                TS_DashboardTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_DASHBOARD,
                TS_PortfolioTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_PORTFOLIO,
                TS_TransactionsTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_TRANSACTIONS,
                TS_SharesOwnedTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_SHARESOWNED,
                TS_ESPPTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_ESPP,
                TS_DocumentsTab = x.EMS_COMPANY_EXTENDED.PPT_TAB_DOCUMENTS,
                TS_ShowDocumentsTab = x.EMS_COMPANY_EXTENDED.PPT_SHOWDOCUMENTS,
                SS_ShowCustomDatesForStatements = x.EMS_COMPANY_EXTENDED.PPT_REPORT_ENABLE_DATE_RANGE,
                SS_ShowPortfolioStatement = x.EMS_COMPANY_EXTENDED.PPT_RPT_PORTFOLIOSTATEMENT,
                SS_ShowParticipantHoldings = x.EMS_COMPANY_EXTENDED.PPT_RPT_HOLDINGSTATEMENT,
                SS_ShowRestrictedBasedAwardTransaction = x.EMS_COMPANY_EXTENDED.PPT_RPT_RSUSTATEMENT,
                SS_ShowExerciseStatement = x.EMS_COMPANY_EXTENDED.PPT_RPT_EXERCISESTATEMENT,
                SS_ShowTaxForm6039Form3921ISOExercises = x.EMS_COMPANY_EXTENDED.PPT_RPT_TAX_3921,
                SS_ShowTaxForm6039Form3922ESPPTransactions = x.EMS_COMPANY_EXTENDED.PPT_RPT_TAX_3922,
                SS_ShowESSPPartSummary = x.EMS_COMPANY_EXTENDED.PPT_RPT_ESSPPARTSUMMARY,
                SS_ShowOptionsSARExercise = x.EMS_COMPANY_EXTENDED.PPT_RPT_OPTIONSAREXERCISE,
                SS_ShowOptionsOutstandInTheMoney = x.EMS_COMPANY_EXTENDED.PPT_RPT_OPTOUTSTANDINTHEMONEY,
                SS_ShowReleaseSummary = x.EMS_COMPANY_EXTENDED.PPT_RPT_RELEASESUMMARY,
                PP_ShowAllCancelledGrants = x.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWCANCELEDGRANTS,
                PP_ShowAllRepricedGrants = x.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWREPRICEDGRANTS,
                // stock options columns
                PC_SOGrantNumber = x.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTNUM,
                PC_SOGrantDate = x.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTDATE,
                PC_SOGrantType = x.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTTYPE,
                PC_SOGrantPrice = x.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTPRICE,
                PC_SOPlan = x.EMS_COMPANY_EXTENDED.PPT_PC_SOPLAN,
                PC_SOGranted = x.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTED,
                PC_SOVested = x.EMS_COMPANY_EXTENDED.PPT_PC_SOVESTED,
                PC_SOExercised = x.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISED,
                PC_SOCancelled = x.EMS_COMPANY_EXTENDED.PPT_PC_SOCANCELLED,
                PC_SOExercisable = x.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISABLE,
                PC_SOUnvested = x.EMS_COMPANY_EXTENDED.PPT_PC_SOUNVESTED,
                PC_SOCurrMktShare = x.EMS_COMPANY_EXTENDED.PPT_PC_SOCURRMKTSHARE,
                PC_SOVestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_SOVESTEDVAL,
                PC_SOUnvestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_SOUNVESTEDVAL,
                PC_SOExercisableValue = x.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISABLEVAL,
                PC_SOExercisePending = x.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISEPEND,
                // restricted award columns
                PC_RAGrantNumber = x.EMS_COMPANY_EXTENDED.PPT_PC_RAGRANTNUM,
                PC_RAGrantDate = x.EMS_COMPANY_EXTENDED.PPT_PC_RAGRANTDATE,
                PC_RAGrantType = x.EMS_COMPANY_EXTENDED.PPT_PC_RAGRANTTYPE,
                PC_RAValueAtGrant = x.EMS_COMPANY_EXTENDED.PPT_PC_RAVALATGRANT,
                PC_RAPlan = x.EMS_COMPANY_EXTENDED.PPT_PC_RAPLAN,
                PC_RAGranted = x.EMS_COMPANY_EXTENDED.PPT_PC_RAGRANTED,
                PC_RAVested = x.EMS_COMPANY_EXTENDED.PPT_PC_RAVESTED,
                PC_RAReleased = x.EMS_COMPANY_EXTENDED.PPT_PC_RARELEASED,
                PC_RACancelled = x.EMS_COMPANY_EXTENDED.PPT_PC_RACANCELLED,
                PC_RAUnvested = x.EMS_COMPANY_EXTENDED.PPT_PC_RAUNVESTED,
                PC_RACurrMktShare = x.EMS_COMPANY_EXTENDED.PPT_PC_RACURRMKTSHARE,
                PC_RAVestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_RAVESTEDVAL,
                PC_RAUnvestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_RAUNVESTEDVAL,
                PC_RAReleasable = x.EMS_COMPANY_EXTENDED.PPT_PC_RARELEASABLE,
                PC_RADeferredVested = x.EMS_COMPANY_EXTENDED.PPT_PC_RADEFERREDVESTED,
                // performance award columns
                PC_PAGrantNumber = x.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTNUM,
                PC_PAGrantDate = x.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTDATE,
                PC_PAGrantType = x.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTTYPE,
                PC_PAValueAtGrant = x.EMS_COMPANY_EXTENDED.PPT_PC_PAVALATGRANT,
                PC_PAPlan = x.EMS_COMPANY_EXTENDED.PPT_PC_PAPLAN,
                PC_PAGranted = x.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTED,
                PC_PAVested = x.EMS_COMPANY_EXTENDED.PPT_PC_PAVESTED,
                PC_PAReleased = x.EMS_COMPANY_EXTENDED.PPT_PC_PARELEASED,
                PC_PACancelled = x.EMS_COMPANY_EXTENDED.PPT_PC_PACANCELLED,
                PC_PAUnvested = x.EMS_COMPANY_EXTENDED.PPT_PC_PAUNVESTED,
                PC_PACurrMktShare = x.EMS_COMPANY_EXTENDED.PPT_PC_PACURRMKTSHARE,
                PC_PAVestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_PAVESTEDVAL,
                PC_PAUnvestedValue = x.EMS_COMPANY_EXTENDED.PPT_PC_PAUNVESTEDVAL,
                PC_PAReleasable = x.EMS_COMPANY_EXTENDED.PPT_PC_PARELEASABLE,
                PC_PADeferredVested = x.EMS_COMPANY_EXTENDED.PPT_PC_PADEFERREDVESTED,
                //// convertible debt columns
                //PC_CDID = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_ID,
                //PC_CDIssueDate = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_ISSUEDATE,
                //PC_CDPrincipal = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_PRINCIPAL,
                //PC_CDInterestRate = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_INTERESTRATE,
                //PC_CDInterestAccrued = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_INTERESTACCRUED,
                //PC_CDConversionPrice = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONPRICE,
                //PC_CDDiscountPercent = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_DISCOUNTPERCENT,
                //PC_CDDiscountPrice = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_DISCOUNTPRICE,
                //PC_CDEstimatedConversionShares = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_ESTCONVERSIONSHRS,
                //PC_CDConversionSecurity = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONSECURITY,
                //PC_CDConverted = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERTED,
                //PC_CDConversionDate = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONDATE,
                //PC_CDMaturityDate = x.EMS_COMPANY_EXTENDED.PPT_PC_CD_MATURITYDATE,
                //// safe columns
                //PC_SFID = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_ID,
                //PC_SFIssueDate = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_ISSUEDATE,
                //PC_SFPrincipal = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_PRINCIPAL,
                //PC_SFConversionPrice = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONPRICE,
                //PC_SFDiscountPercent = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_DISCOUNTPERCENT,
                //PC_SFDiscountPrice = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_DISCOUNTPRICE,
                //PC_SFEstimatedConversionShares = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_ESTCONVERSIONSHRS,
                //PC_SFConversionSecurity = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONSECURITY,
                //PC_SFConverted = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERTED,
                //PC_SFConversionDate = x.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONDATE,

                HideInteractive = x.EMS_COMPANY_EXTENDED.HIDEINTERACTIVE
                //CompanyLogo = 
            }).ToList();

            var companies = new List<Company>();
            foreach (var entity in entities)
            {
                var companyBrokerInterface = context.EMS_COMPANY_BROKER_INTERFACES.AsNoTracking().FirstOrDefault(x => x.COMPANYID == entity.Id);
                var c = new Company
                {
                    Id = entity.Id.ToInt(),
                    IsActive = entity.Status == "A",
                    CompanyName = entity.CompanyName,
                    WebAddress = entity.WebAddress,
                    President = entity.President,
                    Secretary = entity.Secretary,
                    PubliclyTradedFlag = String.Equals("Y", entity.PubliclyTradedFlag),
                    DateFormat = entity.DateFormat != null ? DateFormatTranslator.TranslateDateFormat(entity.DateFormat) : DateFormatEnum.Mmddyyyy,
                    Currency = entity.Currency,
                    TransferAgentId = entity.TransferAgentId.HasValue ? (int)entity.TransferAgentId.Value : 0,
                    DTCIdentifier = entity.DTCIdentifier,
                    CUSIP = entity.Cusip,
                    DeuPrecision = entity.DeuPrecision.ToInt(),
                    UseBankingForIncremental = entity.UseBankingForIncremental == "Y",
                    RevertSSOonTermination = entity.RevertSSOonTerm == "Y",
                    StateOfIncorporation = entity.StateOfIncorporation,
                    TaxId = !string.IsNullOrEmpty(entity.TaxId) ? entity.TaxId.Trim().Length == 9 ? entity.TaxId.Insert(2, "-") : entity.TaxId.Trim() : "",
                    BrokerId = entity.BrokerId.ToInt(),
                    DedicatedFixBrokerId = entity.DefaultFixBrokerID.ToInt(),
                    ChannelPartnerId = entity.ChannelPartnerId.ToInt(),
                    SetupPeriodEndDate = (DateTime?)entity.SetupPeriodEndDate,
                    ClientCompanyId = entity.M_ClientCompanyID,
                    FiscalYearEnd = entity.FiscalYearEnd != null ? ((decimal)entity.FiscalYearEnd).ToDateString() : "12/31",
                    ParticipantPortalChoice = entity.ParticipantPortalChoice.ToInt(),
                    HasBoxApiKey = !string.IsNullOrEmpty(entity.HasBoxApiKey),
                    //IsProxyCompany = entity.ProxyCompany ???
                    ReportParametersOnCsv = entity.ReportParametersOnCSV,

                    // sub-objects
                    CompanyAddress = CreateCompanyAddress(entity),
                    PrimaryContactInfo = CreatePrimaryContact(entity.PrimaryContact),
                    //SecondaryContactInfo = CreateSecondaryContact(entity),
                    FtpProfile = CreateFtpProfile(entity),
                    ExecutiveCompDisclosureInfo = CreateExecutiveCompDisclosureInfo(entity),
                    FixSettings = CreateFixSettings(entity),
                    ParticipantLabelInfo = CreateLabelSettings(entity.Id.ToInt(), "ems_optionee_user_codes"),
                    GrantLabelInfo = CreateLabelSettings(entity.Id.ToInt(), "ems_award_grant_codes"),
                    // BAML Broker ID = 107051, FIDELITY Broker ID = 153064
                    IsBamlOrFidelity = companyBrokerInterface != null && (companyBrokerInterface.BROKERID == 107051 || companyBrokerInterface.BROKERID == 153064),
                    FixExerciseSettings = CreateFixExerciseSettings(entity),
                    ParticipantPortalConfiguration = CreateNewParticipantPortalConfiguration(entity)
                };

                companies.Add(c);
            }

            return companies.OrderBy(x => x.Id).ToList();
        }

        public int GetCompanyIdByURL(string vanityUrl)
        {
            int companyId = 0;
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.EMS_COMPANY_EXTENDED.VANITYURLPREFIX == vanityUrl);
            if (entity != null) companyId = entity.COMPANYID.ToInt();
            return companyId;
        }

        public Company GetCompanyByClientCompanyID(string clientCompanyId)
        {
            Company company = new Company();
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.CLIENTCOMPANYID == clientCompanyId);
            if (entity != null)
            {
                //TODO - finish filling this out and use a common mapping
                company.Id = entity.COMPANYID.ToInt();
                company.CompanyName = entity.COMPANYNAME;
                company.ClientCompanyId = entity.CLIENTCOMPANYID;
                company.ChannelPartnerId = (entity.CHANNELPARTNERID ?? 0).ToInt();
            }
            return company;

        }

        public string GetCompanyStatus(int id)
        {
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == id);
            if (entity != null) return entity.STATUS;
            // default to active
            return "A";
        }

        public string GetCompanyName(int companyId)
        {
            return
                context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                    .Select(x => x.COMPANYNAME)
                    .FirstOrDefault();
        }

        public Address GetCompanyAddress(int companyId)
        {
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId);
            if (entity != null)
            {
                var address = new Address();
                address.AddressLine1 = entity.ADDRESSLINE1;
                address.AddressLine2 = entity.ADDRESSLINE2;
                address.AsOfDate = DateTime.Now;
                address.AddressType = AddressType.Work;
                address.City = entity.CITY;
                address.State = entity.STATE ?? " ";
                address.PostalCode = entity.ZIPCODE;
                address.Country = entity.COUNTRY;
                address.Phone = entity.PHONE;
                return address;
            }
            return new Address();
        }

        public ISaveResult Create(Company company)
        {
            var result = new SaveResult();
            try
            {
                result = PersistCompany(company, true);
            }
            catch (Exception ex)
            {
                Log.Error("Failed to create company: " + company.CompanyName, ex);
                result.Errors.Add("Database error during save operation");

                throw;
            }
            return result;
        }

        public ISaveResult Update(Company company)
        {
            var result = new SaveResult();
            try
            {
                result = PersistCompany(company, false);
            }
            catch (Exception ex)
            {
                Log.Error("Failed to save company: " + company.CompanyName, ex);
                result.Errors.Add("Database error during update operation");

                throw;
            }
            return result;
        }

        public ISaveResult Delete(int companyId)
        {
            var result = new SaveResult();

            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId);
            if (entity == null)
            {
                result.AddError("Company not found");
                return result;
            }
            var oracleParams = new[]
            {
                new OracleParameter("intablename", OracleDbType.Varchar2).Value = "BS__EMS_COMPANY",
                new OracleParameter("inrefcolname", OracleDbType.Varchar2).Value = "COMPANYID",
                new OracleParameter("inkeyvalue", OracleDbType.Decimal).Value = companyId,
                new OracleParameter("inuserid", OracleDbType.Varchar2).Value = 0
            };

            try
            {
                var deleteOp =
                    context.Database.ExecuteSqlCommand(
                        "begin pkg_ems_delete_by_key.main(intablename => :intablename,inrefcolname => :inrefcolname,inkeyvalue => :inkeyvalue,inuserid => :inuserid);end;",
                        oracleParams);
                result.RecordsChanged = Math.Abs(deleteOp);
            }
            catch (Exception ex)
            {
                Log.Error("Error deleting company", ex);
                result.AddError("Unable to delete company "+ companyId);
            }

            return result;
        }


        public ISaveResult UploadLogo(int companyId, int userId, string fileName, byte[] imageAsByteArray)
        {
            var result = new SaveResult();
            var file = context.EMS_COMPANY_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DESCR.Equals("Company Logo"));

            if (file == null)
            {
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_COMPANY_FILE.NEXTVAL FROM DUAL");
                file = new EMS_COMPANY_FILE
                {
                    FILEID = key.FirstOrDefault(),
                    COMPANYID = companyId,
                    DESCR = "Company Logo",
                    CONTENTTYPE = "image"
                };
                context.EMS_COMPANY_FILES.Add(file);
            }

            file.TYPEID = (int) FileType.CompanyLogo;
            file.FILESIZE = imageAsByteArray.Length;
            file.FILENAME = $"{companyId}-Logo.png";
            file.LASTMODUSERID = userId;
            file.LASTMODDATETIME = DateTime.Now.Date;

            var fileData = context.EMS_COMPANY_FILE_DATA.FirstOrDefault(x => x.COMPANYID == companyId && x.FILEID == file.FILEID);
            if (fileData == null)
            {
                fileData = new EMS_COMPANY_FILE_DATA
                {
                    FILEID = file.FILEID,
                    COMPANYID = companyId
                };
                context.EMS_COMPANY_FILE_DATA.Add(fileData);
            }
            fileData.DATA = imageAsByteArray.Length > 0 ? imageAsByteArray : null;

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("Error uploading company logo", ex);
                result.AddError("Unable to upload company logo");
            }
            return result;
        }

        public ISaveResult DeleteLogo(int companyId, int userID)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction()) {

                var existing = context.EMS_COMPANY_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DESCR == "Company Logo");
                var fileId = existing.FILEID;
                if (existing != null)
                    context.EMS_COMPANY_FILES.Remove(existing);

                var fileData = context.EMS_COMPANY_FILE_DATA.FirstOrDefault(x => x.COMPANYID == companyId && x.FILEID == fileId);
                if(fileData != null)
                    context.EMS_COMPANY_FILE_DATA.Remove(fileData);

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error("Failed to delete company logo", ex);
                    result.Errors.Add("Database error during delete operation");

                    trans.Rollback();
                }
            }
            return result;
        }

        public CompanyOptions GetCompanyOptions(int companyId, bool hasSeedCapitalSetup)
        {
            var options = new CompanyOptions();
            options.DateFormats = GetDateFormats();
            options.TransferAgents = GetTransferAgents(companyId);
            options.States = GetStates(companyId);
            options.StatesOfIncorporation = GetStatesOfIncorporation(companyId);
            options.CountriesOfIncorporation = GetCountries(companyId);
            options.Currencies = GetCurrencies(companyId);
            options.FMVBasis = GetFMVBasis();
            options.PriceDays = GetPriceDays();
            options.ExchangeClosedRules = GetExchangeClosedRules();
            options.FixTickers = GetFixTickers(companyId);
            options.ParticipantTaxLocations = GetParticipantTaxLocations();
            options.CompanyBrokers = _brokerRepository.GetAvailableBrokerSettings(companyId);
            options.PossibleBrokers = GetPossibleBrokers(companyId);
            options.ExerciseRule = GetExerciseRules();
            options.HasSeedCapital = IsSeedCapitalEnabled(companyId, hasSeedCapitalSetup);
            return options;
        }

        public bool IsPublicCompany(int companyId)
        {
            var ispublic = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.PUBLICLYTRADED).FirstOrDefault();
            return ispublic?.ToUpper() == "Y";
        }

        private bool IsCapTableAnalyticsCompany(int companyId)
        {
            var schemaValue = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_CAPS_CONTROL", "ON");
            if(!schemaValue.Equals("ON"))  return false;
            var isCapTableAnalyticsCompany = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.CAPTABLEANALYTICSFLAG).FirstOrDefault();
            if (isCapTableAnalyticsCompany == "Y" &&  schemaValue == "ON")
            {
                return true;
            }
            return false;
        }

        public bool IsSeedCapitalEnabled(int companyId, bool hasSeedCapitalSetup)
        {
            var schemaValue = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_SEED_CAPITAL", "ON");
            if (schemaValue == "ON" && hasSeedCapitalSetup)
            {
                return true;
            }

            return false;
        }

        public int GetAccessCount(int userId)
        {
            var count = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x=>x.COMPANYID).Distinct().Count();
            return count;
        }

        private SaveResult PersistCompany(Company company, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_COMPANY entity;
                if (createNew)
                {
                    entity = new BS__EMS_COMPANY();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_BS__EMS_COMPANY.NEXTVAL FROM DUAL").First();
                    company.Id = key.ToInt();
                    entity.COMPANYID = company.Id;
                    entity.CLIENTCOMPANYID = company.ClientCompanyId;
                    entity.EMAILACTIVE = "N";
                    entity.USEHYPERBOLICFORFCALC = "Y";
                    entity.COMPANYTYPEID = 5;
                    entity.BLOCKSAACCESS = "N";
                    entity.ECHOSUBSCRIBER = "N";
                    entity.PARTICIPANTTAXLOCATIONCODE = "R";
                    entity.PEERGROUPVOLATILITYENABLEDFLAG = "N";
                    entity.EXERDATENONSALEMKTCLOSEDRULE = "C";
                    entity.ALLOWSDSFIXELECTEDMKTCLOSED = "N";
                    entity.MINIMUMNONSALEEXERCISESPREAD = 0;
                    entity.MINIMUMSALEEXERCISESPREAD = 0;
                    entity.MINIMUMSALEPROCEEDS = 0;
                    entity.SOARELREQSETTLEMENTNONSALE = "N";
                    entity.SOARELREQSETTLEMENTSALE = "N";
                    entity.ALLOWFIXAUTOEXECWHENAPPRREQ = "N";
                    entity.PARTICIPANTTRANSACTIONSENABLED = "Y";
                    entity.PARTICIPANTAIAPENABLED = "N";
                    entity.PARTICIPANTLTIPENABLED = "N";
                    entity.UDBIFLAG = "N";
                    entity.ALLOWSTCFIX = "Y";
                    entity.USESALEPRICEONPROXYREPORTS = "N";
                    entity.ALLOWPASSWORDRESETONPPTPORTAL = "Y";
                    entity.ALLOWONLINEAUTHENTICATION = "N";
                    entity.DBIAUTOMATICAPPROVALFLAG = "N";
                    entity.DBISAAUTOMATICAPPROVALFLAG = "N";
                    entity.DTAREVERSALTAXRATEASOF = "P";
                    entity.ENABLEPARTIALDEFERRALS = "N";
                    entity.SENDRSRELEASESTOBROKERFLAG = "N";
                    entity.ALLOW_ESPP_FVO = 0;
                    entity.CAPTABLEANALYTICSFLAG = "N";
                    entity.EXERCISEPRECISION = 0;
                    entity.DEFAULTROLE = 2;
                    entity.DEFAULTSECURITYLEVEL = 2;
                    entity.STATUS = "A";
                    entity.SECTION16FILERFLAG = "N";
                    entity.INCLUDEDEU = "N";
                    entity.HIDEPARTICIPANTID = "N";
                    entity.BLOCKESPPFINANCIALREPORTS = "N";
                    context.BS__EMS_COMPANIES.Add(entity);
                }
                else
                {
                    entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == company.Id);
                    if (entity == null)
                    {
                        result.AddError("Cannot find company");
                        return result;
                    }
                }

                entity.COMPANYNAME = company.CompanyName;
                entity.WEBSITEADDRESS = company.WebAddress;
                entity.PRESIDENT = company.President;
                entity.SECRETARY = company.Secretary;
                entity.PUBLICLYTRADED = company.PubliclyTradedFlag ? "Y" : "N";
                entity.TRANSFERAGENTID = company.TransferAgentId;
                //
                entity.INCORPSTATELOOKUPID = company.StateOfIncorporation;
                entity.DBIAUTOMATICAPPROVALFLAG = company.FixSettings.AutomaticDBIApprovalFlag ? "Y" : "N";
                entity.USEBANKINGFORINCREMENTAL = company.UseBankingForIncremental ? "Y" : "N";
                entity.ONTERMINATIONDISABLESSO = company.RevertSSOonTermination ? "Y" : "N";
                entity.ADDRESSLINE1 = company.CompanyAddress.AddressLine1;
                entity.ADDRESSLINE2 = company.CompanyAddress.AddressLine2;
                entity.CITY = company.CompanyAddress.City;
                entity.STATE = company.CompanyAddress.State;
                entity.ZIPCODE = company.CompanyAddress.PostalCode;
                entity.COUNTRY = company.CompanyAddress.Country;
                entity.TAXID = company.TaxId?.Replace("-", "") ?? "";
                //entity.EMAILACTIVE = company.EmailNotificationActiveFlag ? "Y" : "N";
                //entity.PARTICIPANTTRANSACTIONSENABLED = company.ShowGrantsInPortal ? "Y" : "N";
                //entity.AUTO422ADJ = company?? "Y" : "N";
                //entity.BROKERID = company.BrokerId;
                entity.SETUPPERIODENDDATE = company.SetupPeriodEndDate;
                entity.CHANNELPARTNERID = company.ChannelPartnerId;
                //entity.CLIENTCOMPANYID = company.ClientCompanyId;
                entity.FISCALYEAREND = company.FiscalYearEnd.ToDateDecimal();
                if (!string.IsNullOrEmpty(company.FtpProfile.Password))
                {
                    entity.FTPPASSWORD = company.FtpProfile.Password;
                }
                entity.REPORTPARAMETERSONCSV = company.ReportParametersOnCsv;
                // fix settings
                entity.PARTICIPANTTAXLOCATIONCODE = ParticipantTaxLocationTranslator.TranslateTaxLocation(company.FixSettings.ParticipantTaxLocation);
                //entity.TICKERSYMBOL = company.FixSettings.FixTickerSymbol.HasValue ? FixTickerSymbolTranslator.TranslateFixTickerSymbol(company.FixSettings.FixTickerSymbol.Value) : null;
                entity.TICKERSYMBOL = company.FixSettings.FixTickerSymbol;
                //entity.TREASSTOCKACCTMETHOD = TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(company.AccountingInfo.TreasuryStockAcctMethod);

                // exercise transaction info
                if(company.FixExerciseSettings.CompanyTransAttestationDate == null && company.FixExerciseSettings.CompanyAttestation == true)
                    entity.COMPANYTRANSATTESTATIONDATE = DateTime.Now;
                else if (company.FixExerciseSettings.CompanyTransAttestationDate != null)
                    entity.COMPANYTRANSATTESTATIONDATE = company.FixExerciseSettings.CompanyTransAttestationDate;

                entity.EXERDATENONSALEMKTCLOSEDRULE = ExerciseRuleTranslator.TranslateExerciseRule(company.FixExerciseSettings.ExerciseDateNonSaleMarketClosedRule);

                entity.SOARELREQSETTLEMENTSALE = company.FixExerciseSettings.Sale_RequireSOAReleaseForSettlement ? "Y" : "N";
                entity.SOARELREQSETTLEMENTNONSALE = company.FixExerciseSettings.NonSale_RequireSOAReleaseForSettlement ? "Y" : "N";
                entity.MINIMUMSALEEXERCISESPREAD = company.FixExerciseSettings.Sale_MinTransactionSpreadAmt;
                entity.MINIMUMSALEPROCEEDS = company.FixExerciseSettings.Sale_MinSaleProceedsAmt;
                entity.MINIMUMNONSALEEXERCISESPREAD = company.FixExerciseSettings.NonSale_MinTransactionSpreadAmt;
                entity.ALLOWSDSFIXELECTEDMKTCLOSED = company.FixExerciseSettings.AllowElectionSDSFixOrdersWhenExchClosed ? "Y" : "N";
                entity.DEUPRECISION = company.DeuPrecision;

                result.RecordsChanged += context.SaveChanges();

                // random tables
                //if (!createNew)
                {
                    decimal newContactId = 0;
                    UpdateContact(company.Id, company.PrimaryContactInfo, createNew, out newContactId);
                    if (newContactId != 0)
                    {
                        entity.PRIMARYCONTACTID = newContactId;
                    }
                    result.RecordsChanged += context.SaveChanges();
                    UpdateCompanyExtended(company, createNew);
                    UpdateDateFormat(company, createNew);
                    UpdateCurrency(company);
                    UpdateFtpProfile(company, createNew);
                    UpdateParticipantPortalMessage(company, createNew);
                    UpdateUserDefinedLabels(company, createNew);
                    //UpdateBoxApiKey(company);
                    UpdateBrokerList(company);
                }




                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.Add(entity.COMPANYID.ToInt());


                }
                catch (Exception ex)
                {
                    Log.Error("Failed to save company", ex);
                    result.Errors.Add("Database error during save operation");

                    trans.Rollback();
                }
            }
            return result;
        }

        #region private custom methods

        #region company options methods

        private static Dictionary<string, string> GetExerciseRules()
        {
            return new Dictionary<string, string>
            {
                { "SetExerciseDateNextToExchangeOpenDate", "Set exercise date to next exchange open date"},
                { "AllowExerciseOnCurrentDate", "Allow exercise on current date"}
            };
        }
        /// <summary>
        /// Returns dictionary from DateFormatEnum
        /// </summary>
        /// <returns></returns>
        private static Dictionary<int, string> GetDateFormats()
        {
            // LookupCategory 25
            return new Dictionary<int, string>
            {
                { 1, "MM/DD/YYYY"},
                { 2, "DD/MM/YYYY"}
            };
        }
        /// <summary>
        /// Returns dictionary from FMVBasisEnum
        /// </summary>
        /// <returns></returns>
        private static Dictionary<int, string> GetFMVBasis()
        {
            return new Dictionary<int, string>
            {
                { 1, "Average"},
                { 2, "Close"},
                { 3, "Special" }
            };
        }
        /// <summary>
        /// Returns dictionary from PriceDaysEnum
        /// </summary>
        /// <returns></returns>
        private static Dictionary<int, string> GetPriceDays()
        {
            return new Dictionary<int, string>()
            {
                {1, "Prior Day"},
                {2, "Transaction Day"}
            };
        }
        /// <summary>
        /// Returns dictionary from ExchangeClosedRulesEnum
        /// </summary>
        /// <returns></returns>
        private static Dictionary<int, string> GetExchangeClosedRules()
        {
            return new Dictionary<int, string>()
            {
                {1, "First Business Day Prior"},
                {2, "Next Business Day After"}
            };
        }
        /// <summary>
        /// Returns dictionary from ParticipantTaxLocationEnum
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> GetParticipantTaxLocations()
        {
            return new Dictionary<string, string>()
            {
                {"R", "Residence Address"},
                {"W", "Business/Work Address"}
            };
        }
        /// <summary>
        /// Returns dictionary from FixTickerSymbolEnum
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, string> GetFixTickers(int companyId)
        {
            var obj = (from c in context.BS__EMS_COMPANIES
                       where c.COMPANYID == companyId
                       select new { TickerSymbol = c.TICKERSYMBOL }).Distinct()
                .Concat(from s in context.BS__EMS_SECURITIES
                        where s.COMPANYID == companyId
                        && !string.IsNullOrEmpty(s.TICKERSYMBOL)
                        select new { TickerSymbol = s.TICKERSYMBOL})
                .Concat(from s in context.BS__EMS_SECURITIES
                        where s.COMPANYID == companyId
                        && !string.IsNullOrEmpty(s.ISIN)
                        select new { TickerSymbol = s.ISIN })
                .Distinct().ToList();

            var fSymbols = obj.ToSafeDictionary(x => x.TickerSymbol, x => x.TickerSymbol, x => !String.IsNullOrEmpty(x.TickerSymbol));
            return fSymbols;
        }
        /// <summary>
        /// Transfer Agents dictionary
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<int, string> GetTransferAgents(int companyId)
        {
            //missing distinct on companyname
            var obj = (from c in context.BS__EMS_COMPANIES
                       where (from cr in context.BS__EMS_COMPANY_ROLES
                              where cr.ROLEID == 8
                              select cr.COMPANYID)
                           .Contains(c.COMPANYID)
                               || (from c2 in context.BS__EMS_COMPANIES
                                   where c2.COMPANYID == companyId
                                   select c2.TRANSFERAGENTID)
                                   .Contains(c.COMPANYID)
                       orderby c.COMPANYNAME
                       select new
                       {
                           Key = c.COMPANYID,
                           Value = c.COMPANYNAME
                       }).AsEnumerable();

#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
            var taDictionary = obj.ToSafeDictionary(x => x.Key.ToInt(), x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'

            return taDictionary;
        }

        /// <summary>
        /// returns dictionary of transferagents
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<int, string> GetTransferAuthorities(int companyId)
        {
            var obj = (from u in context.BS__EMS_USERS
                       join ci in context.BS__EMS_CONTACT_INFO on u.CONTACTINFOID equals ci.CONTACTINFOID
                       join cru in context.BS__EMS_COMPANY_ROLE_USERS on u.USERID equals cru.USERID
                       where cru.ROLEID == 22
                             && cru.COMPANYID == companyId
                       select new
                       {
                           UserId = u.USERID,
                           LastName = ci.LASTNAME,
                           FirstName = ci.FIRSTNAME,
                           MiddleInitial = ci.MIDDLEINITIAL
                       }).Concat(
                        from e in context.EMS_EQUITYHOLDERS
                        join r in context.BS__EMS_COMPANY_ROLE_USERS
                            on new { p1 = e.COMPANYID ?? 0, p2 = e.USERID ?? 0 } equals new { p1 = r.COMPANYID, p2 = r.USERID }
                        where r.COMPANYID == companyId
                        && r.ROLEID == 22
                        select new
                        {
                            UserId = e.USERID ?? 0,
                            LastName = e.LASTNAME,
                            FirstName = e.FIRSTNAME,
                            MiddleInitial = e.MIDDLENAME
                        }).AsEnumerable();

            var transferAuthorities = obj.Select(x => new
            {
                Key = x.UserId,
                Value = $"{x.LastName.TrimIfNotNull()}, {x.FirstName.TrimIfNotNull()} {x.MiddleInitial.TrimIfNotNull()}"
            });

#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
            var taDictionary = transferAuthorities.ToSafeDictionary(x => x.Key.ToInt(), x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'

            return taDictionary;
        }

        /// <summary>
        /// Returns list of states with string abbreviation as key. 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetStates(int companyId)
        {
            var data = RetrieveLookupAsAbbr(LookupCategory.State, false, companyId);
            return data;
        }
        /// <summary>
        /// Returns dictionary of States
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<int, string> GetStatesOfIncorporation(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.State, false, companyId);
            return data;
        }
        /// <summary>
        /// Returns dictionary of countries.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetCountries(int companyId)
        {
            int lookup = (int)LookupCategory.Country;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Key = x.VALUE,
                        Value = x.DESCRIPTION
                    }).Distinct().ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
            return data;
        }
        /// <summary>
        /// Returns a dictionary of currency and country codes 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetCurrencies(int companyId)
        {
            var data = (from co in context.BS__LOOKUP_VALUES
                        join curr in context.BS__LOOKUP_VALUES
                            on new { cid = co.COMPANYID, val = co.VALUE } equals new { cid = curr.COMPANYID, val = curr.VALUE }
                        where co.COMPANYID == companyId
                              && curr.LOOKUPCATEGORYID == 21
                              && co.LOOKUPCATEGORYID == 6
                              && curr.DESCRIPTION != null
                              && co.VALUE != "USA"
                        orderby co.DESCRIPTION
                        select new
                        {
                            Value = co.VALUE,
                            Description = co.DESCRIPTION,
                            CurrencyDescription = curr.DESCRIPTION
                        }).AsEnumerable().Distinct();

            var currencies = data.Select(x => new
            {
                Key = x.Value,
                Value = $"{x.Description} {x.CurrencyDescription.Substring(6)} ({x.CurrencyDescription.Substring(0, 1)})"
            });

            var dict = currencies.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
            dict.Add("USA", "United States Dollar ($)");

            return dict;
        }
        /// <summary>
        /// Returns a dictionary with all available brokers for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<int, string> GetPossibleBrokers(int companyId)
        {
            var data = (from b in context.EMS_BROKERS
                        join c in context.BS__EMS_COMPANIES on b.BROKERID equals c.COMPANYID
                        join cr in context.BS__EMS_COMPANY_ROLES on b.BROKERID equals cr.COMPANYID
                        join ci in context.BS__EMS_COMPANIES on companyId equals ci.COMPANYID
                        join cb in context.EMS_COMPANY_BROKERS on b.BROKERID equals cb.BROKERID into temp
                        from cb in temp.Where(x => x.COMPANYID == companyId).DefaultIfEmpty()
                        where c.STATUS == "A"
                        && b.FIXPROTOCOL == null
                        && cr.ROLEID == 6
                        //&& cb.COMPANYBROKERID == null
                        && (c.COMPANYTYPEID == 13 && ci.COMPANYTYPEID == 5 || c.COMPANYTYPEID == 11 && ci.COMPANYTYPEID != 5 )
                        orderby c.COMPANYNAME
                        select new
                        {
                            Key = b.BROKERID,
                            Value = c.COMPANYNAME
                        }).AsEnumerable();

#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
            return data.ToSafeDictionary(x => x.Key.ToInt(), x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        /// <param name="useValue"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<int, string> RetrieveLookup(LookupCategory category, bool useValue, int companyId)
        {
            int lookup = (int)category;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Key = (int)x.LOOKUPID,
                        Value = useValue ? x.VALUE : x.DESCRIPTION
                    }).ToSafeDictionary(x => x.Key, x => x.Value, x => !String.IsNullOrEmpty(x.Value));
            return data;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        /// <param name="useValue"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        private Dictionary<string, string> RetrieveLookupAsAbbr(LookupCategory category, bool useValue, int companyId)
        {
            int lookup = (int)category;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Key = x.VALUE,
                        Value = useValue ? x.VALUE : x.DESCRIPTION
                    }).Distinct().ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
            return data;
        }
        #endregion

        #region company object methods
        /// <summary>
        /// 
        /// </summary>
        /// <param name="company"></param>
        private void UpdateBrokerList(Company company)
        {
            var companyIds = new List<decimal>();
            foreach (var cb in company.CompanyBrokers)
            {
                EMS_COMPANY_BROKER entity;
                if (cb.Id == 0)
                {
                    entity = new EMS_COMPANY_BROKER();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_COMPANY_BROKER_ID.NEXTVAL FROM DUAL");

                    entity.COMPANYBROKERID = key.FirstOrDefault();
                    entity.COMPANYID = cb.CompanyId;
                    entity.BROKERID = cb.BrokerId;
                    context.EMS_COMPANY_BROKERS.Add(entity);
                }
                else
                {
                    entity =
                        context.EMS_COMPANY_BROKERS.FirstOrDefault(
                            x => x.COMPANYBROKERID == cb.Id && x.BROKERID == cb.BrokerId && x.COMPANYID == cb.CompanyId);
                    if (entity == null)
                    {
                        Log.Error("No company extended for company: " + company.Id);
                        throw new Exception();
                    }
                }
                entity.DWACELIGIBLEFLAG = cb.DWACEligible ? "Y" : "N";
                entity.DWACNUMBER = cb.DWACNumber.ToString();
                entity.DWACREQUESTTIMING = cb.DWACRequestTiming.ToString();
                entity.MAXVALUEFIXTRANSACTION = cb.MaxValueFixTransaction;
                entity.SHAREORDOLLARAMOUNTCODE = String.IsNullOrEmpty(cb.ShareOrDollarAmountCode) ? "D" : cb.ShareOrDollarAmountCode;

                entity.MINIMUMCOMMISSIONAMOUNT = cb.MinimumCommissionAmount;
                entity.MAXIMUMCOMMISSIONAMOUNT = cb.MaximumCommissionAmount;
                entity.SECFEEFLAG = cb.CalculateSECSection31Fee ? "Y" : "N";
                entity.GTCLIMITORDERSUPPORTEDFLAG = cb.GTCLimitOrderSupported ? "Y" : "N";
                entity.DAYLIMITORDERSUPPORTEDFLAG = cb.DayLimitOrdersSupported ? "Y" : "N";
                entity.GTCMONTHSUNTILEXPIRE = cb.GTCMonthsToExpire;
                entity.GTCDAYSUNTILEXPIRE = cb.GTCDaysToExpire;
                entity.CHGMARGININTERESTSALEFLAG = cb.ChgMarginInterestSale ? "Y" : "N";
                entity.CHGMARGININTERESTNONSALEFLAG = cb.ChgMarginInterestNonSale ? "Y" : "N";
                entity.STOPFIXEXPIRELIMITCANCELORDMSG = cb.StopFixExpireLimitCancelOrdMsg ? "Y" : "N";
                entity.SUPPORTFIXSELLALLFLAG = cb.SupportFixSellAll ? "Y" : "N";
                entity.SUPPORTFIXSELLREMAININGFLAG = cb.SupportFixSellRemaining ? "Y" : "N";
                entity.SUPPORTFIXSELLTOCOVERFLAG = cb.SupportFixSellToCover ? "Y" : "N";

                UpdateBrokerRelations(entity.COMPANYBROKERID, cb);
                //UpdateLimitOrder(entity.COMPANYBROKERID, cb);

                companyIds.Add(entity.COMPANYBROKERID);
            }

            context.EMS_COMPANY_BROKERS.RemoveRange(
                context.EMS_COMPANY_BROKERS.Where(x => x.COMPANYID == company.Id && !companyIds.Contains(x.COMPANYBROKERID)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyBrokerId"></param>
        /// <param name="companyBroker"></param>
        private void UpdateLimitOrder(decimal companyBrokerId, CompanyBrokerSettings companyBroker)
        {
            EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD entity =
                context.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.FirstOrDefault(x => x.COMPANYBROKERID == companyBrokerId);
            if (entity == null)
            {
                entity = new EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD();
                entity.LIMITORDERCHANGETYPEID = 1;
                entity.COMPANYBROKERID = companyBrokerId;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyBrokerId"></param>
        /// <param name="companyBroker"></param>
        private void UpdateBrokerRelations(decimal companyBrokerId, CompanyBrokerSettings companyBroker)
        {
            EMS_COMP_BROKER_REL_SETTING sect16;
            EMS_COMP_BROKER_REL_SETTING nonSect16;
            var entity = context.EMS_COMP_BROKER_REL_SETTINGS.Where(x => x.COMPANYBROKERID == companyBrokerId);
            if (!entity.Any())
            {
                sect16 = new EMS_COMP_BROKER_REL_SETTING(); // => 2 in ems_broker_part_group
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_COBRKR_REL_ID.NEXTVAL FROM DUAL");
                sect16.COMPANYBROKERRELSETTINGID = key.FirstOrDefault();
                sect16.COMPANYBROKERID = companyBrokerId;
                sect16.BROKERPARTICIPANTGROUPID = 2;

                nonSect16 = new EMS_COMP_BROKER_REL_SETTING(); // => 1 in ems_broker_part_group
                key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_COBRKR_REL_ID.NEXTVAL FROM DUAL");
                nonSect16.COMPANYBROKERRELSETTINGID = key.FirstOrDefault();
                nonSect16.COMPANYBROKERID = companyBrokerId;
                nonSect16.BROKERPARTICIPANTGROUPID = 1;

                context.EMS_COMP_BROKER_REL_SETTINGS.Add(sect16);
                context.EMS_COMP_BROKER_REL_SETTINGS.Add(nonSect16);
            }
            else
            {
                sect16 = entity.FirstOrDefault(x => x.BROKERPARTICIPANTGROUPID == 2);
                nonSect16 = entity.FirstOrDefault(x => x.BROKERPARTICIPANTGROUPID == 1);
            }

            if (sect16 == null || nonSect16 == null)
                throw new Exception();

            sect16.DEFAULTBROKER = companyBroker.Section16DefaultBroker ? "Y" : "N";
            sect16.FIXTRANSACTIONBROKER = companyBroker.Section16DedicatedFixBroker ? "Y" : "N";
            sect16.FAFACILITATESSDSEXERCISE = companyBroker.Section16FAFacilitatesSDS ? "Y" : "N";
            sect16.FAFACILITATESNONSDSEXERCISE = companyBroker.Section16FAFacilitatesNonSDS ? "Y" : "N";
            sect16.CSRFACILITATESSDSEXERCISE = companyBroker.Section16BrokerSDS ? "Y" : "N";
            sect16.CSRFACILITATESNONSDSEXERCISE = companyBroker.Section16BrokerNonSDS ? "Y" : "N";

            nonSect16.DEFAULTBROKER = companyBroker.NonSection16DefaultBroker ? "Y" : "N";
            nonSect16.FIXTRANSACTIONBROKER = companyBroker.NonSection16DedicatedFixBroker ? "Y" : "N";
            nonSect16.FAFACILITATESSDSEXERCISE = companyBroker.NonSection16FAFacilitatesSDS ? "Y" : "N";
            nonSect16.FAFACILITATESNONSDSEXERCISE = companyBroker.NonSection16FAFacilitatesNonSDS ? "Y" : "N";
            nonSect16.CSRFACILITATESSDSEXERCISE = companyBroker.NonSection16BrokerSDS ? "Y" : "N";
            nonSect16.CSRFACILITATESNONSDSEXERCISE = companyBroker.NonSection16BrokerNonSDS ? "Y" : "N";
        }

        /// <summary>
        /// Updates currency for company
        /// </summary>
        /// <param name="company"></param>
        private void UpdateCurrency(Company company)
        {
            BS__LOOKUP_VALUE entity;
            if (company.Currency != null)
            {
                entity = context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.COMPANYID == company.Id && lv.LOOKUPCATEGORYID == 24);
                if (entity == null)
                {
                    entity = new BS__LOOKUP_VALUE();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NEXTVAL FROM DUAL");
                    entity.LOOKUPID = key.FirstOrDefault();
                    entity.COMPANYID = company.Id;
                    entity.LOOKUPCATEGORYID = 24;
                    context.BS__LOOKUP_VALUES.Add(entity);
                }
                entity.VALUE = company.Currency;
            }
            return;
        }
        /// <summary>
        /// creates or updates lookup value table for dateformat for specified company
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        private void UpdateDateFormat(Company company, bool createNew)
        {
            var entity = context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.COMPANYID == company.Id && lv.LOOKUPCATEGORYID == 25 && lv.VALUE == "DATE");
            if (entity == null)
            {
                entity = new BS__LOOKUP_VALUE();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NEXTVAL FROM DUAL");
                entity.LOOKUPID = key.FirstOrDefault();
                entity.COMPANYID = company.Id;
                entity.LOOKUPCATEGORYID = 25;
                entity.VALUE = "DATE";
                context.BS__LOOKUP_VALUES.Add(entity);
            }
            entity.DESCRIPTION = DateFormatTranslator.TranslateDateFormat(company.DateFormat);
        }
        /// <summary>
        /// Creates or updates Participant portal message for the current company
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        private void UpdateParticipantPortalMessage(Company company, bool createNew)
        {
            if (company.ParticipantPortalConfiguration.ParticipantPortalMessage != null)
            {
                EMS_PARTICIPANT_HOME_PAGE_MSG entity;
                entity = context.EMS_PARTICIPANT_HOME_PAGE_MSGS.FirstOrDefault(pm => pm.COMPANYID == company.Id);
                if (entity == null)
                {
                    entity = new EMS_PARTICIPANT_HOME_PAGE_MSG();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PART_HOME_PAGE_MSG.NEXTVAL FROM DUAL");
                    entity.PARTICIPANTHOMEPAGEMSGID = key.FirstOrDefault();
                    entity.COMPANYID = company.Id;
                    entity.PUBLICORPRIVATE = company.PubliclyTradedFlag ? "Y" : "N";
                    context.EMS_PARTICIPANT_HOME_PAGE_MSGS.Add(entity);
                }

                entity.MESSAGE = company.ParticipantPortalConfiguration.ParticipantPortalMessage ?? " ";
                entity.LASTMODDATETIME = DateTime.Now;
            }
        }
        /// <summary>
        /// Creates or updates Grant/Participant user defined labels 
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        private void UpdateUserDefinedLabels(Company company, bool createNew)
        {
            // Removed the records then adds it back with new or updated value 
            context.EMS_WEB_SITE_OBJECT_CTLS.RemoveRange(
                context.EMS_WEB_SITE_OBJECT_CTLS.Where(x => x.EMS_WEB_SITE_OBJECT.COMPANYID == company.Id 
                        && (x.EMS_WEB_SITE_OBJECT.OBJECTGROUP.Equals("ems_optionee_user_codes") || x.EMS_WEB_SITE_OBJECT.OBJECTGROUP.Equals("ems_award_grant_codes")) 
                        && x.EMS_WEB_SITE_OBJECT.OBJECTTYPE.Equals("F")));
            context.EMS_WEB_SITE_OBJECTS.RemoveRange(
                context.EMS_WEB_SITE_OBJECTS.Where(x => x.COMPANYID == company.Id
                        && (x.OBJECTGROUP.Equals("ems_optionee_user_codes") || x.OBJECTGROUP.Equals("ems_award_grant_codes"))
                        && x.OBJECTTYPE.Equals("F")));

            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE1", company.ParticipantLabelInfo.label1, company.ParticipantLabelInfo.labelFlag1);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE2", company.ParticipantLabelInfo.label2, company.ParticipantLabelInfo.labelFlag2);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE3", company.ParticipantLabelInfo.label3, company.ParticipantLabelInfo.labelFlag3);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE4", company.ParticipantLabelInfo.label4, company.ParticipantLabelInfo.labelFlag4);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE5", company.ParticipantLabelInfo.label5, company.ParticipantLabelInfo.labelFlag5);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE6", company.ParticipantLabelInfo.label6, company.ParticipantLabelInfo.labelFlag6);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE7", company.ParticipantLabelInfo.label7, company.ParticipantLabelInfo.labelFlag7);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE8", company.ParticipantLabelInfo.label8, company.ParticipantLabelInfo.labelFlag8);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE9", company.ParticipantLabelInfo.label9, company.ParticipantLabelInfo.labelFlag9);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE10", company.ParticipantLabelInfo.label10, company.ParticipantLabelInfo.labelFlag10);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE11", company.ParticipantLabelInfo.label11, company.ParticipantLabelInfo.labelFlag11);
            AddLabelObjects(company.Id, "ems_optionee_user_codes", "USERCODE12", company.ParticipantLabelInfo.label12, company.ParticipantLabelInfo.labelFlag12);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE1", company.GrantLabelInfo.label1, company.GrantLabelInfo.labelFlag1);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE2", company.GrantLabelInfo.label2, company.GrantLabelInfo.labelFlag2);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE3", company.GrantLabelInfo.label3, company.GrantLabelInfo.labelFlag3);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE4", company.GrantLabelInfo.label4, company.GrantLabelInfo.labelFlag4);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE5", company.GrantLabelInfo.label5, company.GrantLabelInfo.labelFlag5);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE6", company.GrantLabelInfo.label6, company.GrantLabelInfo.labelFlag6);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE7", company.GrantLabelInfo.label7, company.GrantLabelInfo.labelFlag7);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE8", company.GrantLabelInfo.label8, company.GrantLabelInfo.labelFlag8);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE9", company.GrantLabelInfo.label9, company.GrantLabelInfo.labelFlag9);
            AddLabelObjects(company.Id, "ems_award_grant_codes", "GRANTCODE10", company.GrantLabelInfo.label10, company.GrantLabelInfo.labelFlag10);
        }

        /// <summary>
        /// Adds user defined label to table
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="labelType"></param>
        /// <param name="labelValue"></param>
        /// <param name="labelLocation"></param>
        private void AddLabelObjects(int companyId, string labelType, string labelLocation, string labelValue, bool? labelCheckboxFlag)
        {
            if (!string.IsNullOrEmpty(labelValue))
            {
                var key = context.Database.SqlQuery<long>("SELECT seq_ems_web_site_object.NEXTVAL FROM DUAL").FirstOrDefault();
                context.EMS_WEB_SITE_OBJECTS.Add(new Workflow.EMS_WEB_SITE_OBJECT()
                {
                    OBJECTID = key,
                    COMPANYID = companyId,
                    OBJECTGROUP = labelType,
                    OBJECTTYPE = "F",
                    OBJECTKEY = labelLocation,
                    OBJECTVALUE = labelValue
                });
                context.EMS_WEB_SITE_OBJECT_CTLS.Add(new Workflow.EMS_WEB_SITE_OBJECT_CTL()
                {
                    OBJECTID = key,
                    CONTROLTYPE = (labelCheckboxFlag != null && labelCheckboxFlag == true) ? "C" : "T",
                    ISREQUIRED = "F",
                    ORIENTATION = "V",
                    CONTROLROWS = 0,
                    CONTROLCOLS = 0,
                    CONTROLWIDTH = 0,
                    TEXTTYPE = "S",
                    ISCHECKED = "F",
                    ISMULTISELECT = "F"
                });
            }
        }

        /// <summary>
        /// Creates or Updates FTP Profile for the current company.
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        private void UpdateFtpProfile(Company company, bool createNew)
        {
            if (string.IsNullOrEmpty(company.FtpProfile.FtpDomain) || string.IsNullOrEmpty(company.FtpProfile.PasswordDBI) || string.IsNullOrEmpty(company.FtpProfile.Username))
                return;

            EMS_AUTOEX_COMPANY_CONFIG entity = context.EMS_AUTOEX_COMPANY_CONFIGS.FirstOrDefault(cc => cc.COMPANYID == company.Id);
            if (entity == null)
            {
                entity = new EMS_AUTOEX_COMPANY_CONFIG();
                entity.COMPANYID = company.Id;
                entity.FTPSFLAG = "Y";
                context.EMS_AUTOEX_COMPANY_CONFIGS.Add(entity);
            }

            entity.FTPADDRESS = company.FtpProfile.FtpDomain;
            entity.FTPPASSWORD = company.FtpProfile.PasswordDBI;
            entity.FTPUSERNAME = company.FtpProfile.Username;
        }

        /// <summary>
        /// Create or update Contact Info based on primarycontactinfo
        /// </summary>
        /// <param name="contact"></param>
        /// <param name="createNew"></param>
        /// <param name="companyId"></param>
        /// <param name="newContactId"></param>
        private void UpdateContact(int companyId, ContactInfo contact, bool createNew, out decimal newContactId)
        {
            newContactId = 0;
            BS__EMS_CONTACT_INFO entity = context.BS__EMS_CONTACT_INFO.FirstOrDefault(x => x.COMPANYID == companyId && x.CONTACTINFOID == contact.Id);
            if (entity == null)
            {
                entity = new BS__EMS_CONTACT_INFO();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_BS__EMS_CONTACT_INFO.NEXTVAL FROM DUAL");
                entity.COMPANYID = companyId;
                entity.CONTACTINFOID = key.FirstOrDefault();
                newContactId = entity.CONTACTINFOID;
                context.BS__EMS_CONTACT_INFO.Add(entity);
            }

            entity.FIRSTNAME = contact.FirstName;
            entity.MIDDLEINITIAL = contact.MiddleInitial;
            entity.LASTNAME = contact.LastName;
            entity.EMAILADDRESS = contact.Email;
            entity.OFFICEPHONE = contact.OfficePhone;
            entity.ADDRESSLINE1 = contact.Address.AddressLine1;
            entity.ADDRESSLINE2 = contact.Address.AddressLine2;
            entity.CITY = contact.Address.City;
            entity.STATE = contact.Address.State;
            entity.ZIPCODE = contact.Address.PostalCode;
        }
        /// <summary>
        /// Creates or Updates Company Extended table based on received company object
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        private void UpdateCompanyExtended(Company company, bool createNew)
        {
            EMS_COMPANY_EXTENDED entity;
            if (createNew)
            {
                entity = new EMS_COMPANY_EXTENDED();
                entity.COMPANYID = company.Id;
                entity.PPTPORTALSECURITYPRICECHOICE = "Z";
                entity.EMDEFAULTREPORTTYPE = "html";
                entity.PASSWORDNEVEREXPIRES = "N";
                entity.PASSWORDCANNOTCHANGE = "N";
                entity.PASSWORDMUSTCHANGE = "N";
                context.EMS_COMPANY_EXTENDED.Add(entity);
            }
            else
            {
                entity = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == company.Id);
                if (entity == null)
                {
                    UpdateCompanyExtended(company, true);
                    return;
                }
            }
            // company level
            entity.DTC = company.DTCIdentifier ?? "";

            // accounting info
            entity.CUSIP = company.CUSIP ?? "";

            // executivecompdisclosureinfo
            entity.EXECCOMPDISCLOSUREGAINPRICE = company.ExecutiveCompDisclosureInfo.EXECCOMPDISCLOSUREGAINPRICE;
            entity.EXECCOMPDISCLOSUREBASIS = company.ExecutiveCompDisclosureInfo.FMVBasis.HasValue ? FMVBasisTranslator.TranslateFMVBasis(company.ExecutiveCompDisclosureInfo.FMVBasis.Value) : "";
            entity.EXECCOMPDISCLOSUREPRICEDAY = company.ExecutiveCompDisclosureInfo.PriceDay.HasValue ? PriceDayTranslator.TranslatePriceDay(company.ExecutiveCompDisclosureInfo.PriceDay.Value) : "";
            entity.EXECCOMPDISCLOSUREEXCLOSED = company.ExecutiveCompDisclosureInfo.ExchangeClosedRule.HasValue ? ExchangeClosedRuleTranslator.TranslateExchangeClosedRule(company.ExecutiveCompDisclosureInfo.ExchangeClosedRule.Value) : "";

            // portalconfiguration
            var ppc = company.ParticipantPortalConfiguration;
            entity.DISPLAYLINE1 = ppc.DisplayLine1;
            entity.DISPLAYLINE2 = ppc.DisplayLine2;
            entity.DISPLAYLINE3 = ppc.DisplayLine3;
            entity.PPT_LABELS = ppc.ParticipantPortalLabels?.Replace(@"\", "");

            //entity.PPTPORTALSECURITYPRICECHOICE = bci.ParticipantPortalSecurityPriceChoice;
            //entity.PPTPORTALMARKETPRICESECURITYID = bci.SecurityID;

            // legacyportaloptions
            var lpo = company.ParticipantPortalConfiguration.LegacyPortalOptions;
            entity.ZEROMARKETPRICE = lpo.SetMarketPriceToZeroOnPortfolio ? "Y" : "N";
            entity.PPTPORTSHOWSALESASNAONEXERCISE = lpo.ShowSalePriceAsNAOnExerciseDetail ? "Y" : "N";
            entity.PPTPORTALSHOWSECURITIESLIST = lpo.ShowSecuritiesListOnTransactionPage ? "Y" : "N";
            entity.SHOWRSTAXELECTIONWIZARD = lpo.ShowRSElectionsWizard ? "Y" : "N";
            entity.ALLOWPPTSALEPRICEENTRY = lpo.AllowSalePriceEntryOnModeling ? "Y" : "N";
            entity.PPT_LGCY_GRID_HDR_SHOW_FMV = lpo.ShowFMVOnGridIfSingle ? "Y" : "N";
            entity.PPT_LGCY_HDR_SHOW_COMPANY_NAME = lpo.ShowCompanyNameOnHeader ? "Y" : "N";
            entity.PPT_LGCY_GRID_SHOW_PLAN_COL = lpo.AlwaysShowPlanColumn ? "Y" : "N";
            entity.PPT_LGCY_HDR_SHOW_FMV = lpo.ShowFMVOnHeader ? "Y" : "N";
            entity.PPT_ENABLE_BROKER_INFO = lpo.ShowBrokerInfo ? "Y" : "N";

            // Dashboard Settings
            var npo = company.ParticipantPortalConfiguration.DashboardSettings;
            entity.SPLASHSCREENMESSAGE = npo.SplashScreenMessage;
            entity.PPT_DASH_SHOW_ACTIONS = npo.ShowActionsWidget ? "Y" : "N";
            entity.PPT_DASH_SHOW_NEWS = npo.ShowNewsAndUpdatesWidget ? "Y" : "N";
            entity.PPT_ACTIVITYSTARTDATE = npo.ActivityStartDate;
            entity.PPT_DASH_SHOW_ACTIVITY = npo.ShowActivityWidget ? "Y" : "N";
            entity.PPT_DASH_SHOW_CHART = npo.ShowChartWidget ? "Y" : "N";
            entity.ISDISPVALUE = npo.ShowEstimatedValueColumn ? "Y" : "N";
            entity.PPT_CHART_EST_VALUE_METHOD = EstimatedValueMethodTranslator.TranslateEstimatedValueMethod(npo.MethodForEstimatedValueColumn);
            entity.PPT_CHART_SHOW_FMV = npo.ShowFMVEstimatedValueColumnHeader ? "Y" : "N";
            entity.PPT_DASH_CHART_MODELER = npo.ShowFMVModeler ? "Y" : "N";

            // Other Settings 
            var os = company.ParticipantPortalConfiguration.OtherSettings;
            entity.PPT_GRANT_DETAILS_SHOW_FMV = os.ShowFMVPortfolioInDetailsSummary ? "Y" : "N";
            entity.PPT_GRNTDET_TERMDET = os.ShowTerminationDetailsOnGrantDetailsView ? "Y" : "N";
            entity.PPT_RSTAX_ELECT_WIZ = os.ShowRSTaxElectionWizard ? "Y" : "N";
            entity.EMPEXERCISEMESSAGE = os.PaymentInstructionsForEmployeeExercise;
            entity.PPT_ENBL_EXER = os.EnableExerciseVisibility ? "Y" : "N";
            entity.PPT_ENBL_EXER_FIXORDERS = os.EnablePublicCompanyExerciseWizard ? "Y" : "N";
            entity.PPT_ENBL_CASHDIV = os.EnableCashDivVisibility ? "Y" : "N";
            entity.PPTPORTALSECURITYPRICECHOICE = os.MarketPriceChoice;
            entity.PPTPORTALMARKETPRICESECURITYID = os.MarketPriceSecurityId == 0 ? null : os.MarketPriceSecurityId;

            // Tabs Settings
            var ts = company.ParticipantPortalConfiguration.TabsSettings;
            entity.PPT_SHOWDASHBOARD = ts.ShowDashboardTab ? "Y" : "N";
            entity.PPT_SHOWPORTFOLIO = ts.ShowPortfolioTab ? "Y" : "N";
            entity.PPT_SHOWTRANSACTIONS = ts.ShowTransactionsTab ? "Y" : "N";
            entity.PPT_SHOWSHAREISSUES = ts.ShowSharesIssuedTab ? "Y" : "N";
            entity.PPT_SHOWESPP = ts.ShowESPPTab ? "Y" : "N";
            entity.PPT_SHOWDOCUMENTS = ts.ShowDocumentsTab ? "Y" : "N";

            entity.PPT_TAB_DASHBOARD = ts.DashboardTabText;
            entity.PPT_TAB_PORTFOLIO = ts.PortfolioTabText;
            entity.PPT_TAB_TRANSACTIONS = ts.TransactionsTabText;
            entity.PPT_TAB_SHARESOWNED = ts.SharesOwnedTabText;
            entity.PPT_TAB_ESPP = ts.ESPPTabText;
            entity.PPT_TAB_DOCUMENTS = ts.DocumentsTabText;

            // Statements Settings 
            var ss = company.ParticipantPortalConfiguration.StatementsSettings;
            entity.PPT_REPORT_ENABLE_DATE_RANGE = ss.ShowCustomDatesForStatements ? "Y" : "N";
            entity.PPT_RPT_PORTFOLIOSTATEMENT = ss.ShowPortfolioStatement ? "Y" : "N";
            entity.PPT_RPT_HOLDINGSTATEMENT = ss.ShowParticipantHoldings ? "Y" : "N";
            entity.PPT_RPT_RSUSTATEMENT = ss.ShowRestrictedBasedAwardTransaction ? "Y" : "N";
            entity.PPT_RPT_EXERCISESTATEMENT = ss.ShowExerciseStatement ? "Y" : "N";
            entity.PPT_RPT_TAX_3921 = ss.ShowTaxForm6039Form3921ISOExercises ? "Y" : "N";
            entity.PPT_RPT_TAX_3922 = ss.ShowTaxForm6039Form3922ESPPTransactions ? "Y" : "N";
            entity.PPT_RPT_ESSPPARTSUMMARY = ss.ShowESSPPartSummary ? "Y" : "N";
            entity.PPT_RPT_OPTIONSAREXERCISE = ss.ShowOptionsSARExercise ? "Y" : "N";
            entity.PPT_RPT_OPTOUTSTANDINTHEMONEY = ss.ShowOptionsOutstandInTheMoney ? "Y" : "N";
            entity.PPT_RPT_RELEASESUMMARY = ss.ShowReleaseSummary ? "Y" : "N";

            // Portfolio Page Settings
            var pp = company.ParticipantPortalConfiguration.PortfolioPageSettings;
            entity.PPT_PRT_SHOWCANCELEDGRANTS = pp.ShowAllCanceledGrants ? "Y" : "N";
            entity.PPT_PRT_SHOWREPRICEDGRANTS = pp.ShowAllRepricedGrants ? "Y" : "N";

            // Portfolio Columns Settings
            // stock option
            var pc = company.ParticipantPortalConfiguration.PortfolioColumnsSettings;
            entity.PPT_PC_SOGRANTNUM = pc.SOGrantNumber  ? "Y" : "N";
            entity.PPT_PC_SOGRANTDATE = pc.SOGrantDate  ? "Y" : "N";
            entity.PPT_PC_SOGRANTTYPE = pc.SOGrantType  ? "Y" : "N";
            entity.PPT_PC_SOGRANTPRICE = pc.SOGrantPrice  ? "Y" : "N";
            entity.PPT_PC_SOPLAN = pc.SOPlan  ? "Y" : "N";
            entity.PPT_PC_SOGRANTED = pc.SOGranted  ? "Y" : "N";
            entity.PPT_PC_SOVESTED = pc.SOVested  ? "Y" : "N";
            entity.PPT_PC_SOEXERCISED = pc.SOExercised  ? "Y" : "N";
            entity.PPT_PC_SOCANCELLED = pc.SOCancelled  ? "Y" : "N";
            entity.PPT_PC_SOEXERCISABLE = pc.SOExercisable  ? "Y" : "N";
            entity.PPT_PC_SOUNVESTED = pc.SOUnvested  ? "Y" : "N";
            entity.PPT_PC_SOCURRMKTSHARE = pc.SOCurrMktShare  ? "Y" : "N";
            entity.PPT_PC_SOVESTEDVAL = pc.SOVestedValue  ? "Y" : "N";
            entity.PPT_PC_SOUNVESTEDVAL = pc.SOUnvestedValue  ? "Y" : "N";
            entity.PPT_PC_SOEXERCISABLEVAL = pc.SOExercisableValue ? "Y" : "N";
            entity.PPT_PC_SOEXERCISEPEND = pc.SOExercisePending ? "Y" : "N";
            // restricted award
            entity.PPT_PC_RAGRANTNUM = pc.RAGrantNumber  ? "Y" : "N";
            entity.PPT_PC_RAGRANTDATE = pc.RAGrantDate  ? "Y" : "N";
            entity.PPT_PC_RAGRANTTYPE = pc.RAGrantType  ? "Y" : "N";
            entity.PPT_PC_RAVALATGRANT = pc.RAValAtGrant  ? "Y" : "N";
            entity.PPT_PC_RAPLAN = pc.RAPlan  ? "Y" : "N";
            entity.PPT_PC_RAGRANTED = pc.RAGranted  ? "Y" : "N";
            entity.PPT_PC_RAVESTED = pc.RAVested  ? "Y" : "N";
            entity.PPT_PC_RARELEASED = pc.RAReleased  ? "Y" : "N";
            entity.PPT_PC_RACANCELLED = pc.RACancelled  ? "Y" : "N";
            entity.PPT_PC_RAUNVESTED = pc.RAUnvested  ? "Y" : "N";
            entity.PPT_PC_RACURRMKTSHARE = pc.RACurrMktShare  ? "Y" : "N";
            entity.PPT_PC_RAVESTEDVAL = pc.RAVestedValue  ? "Y" : "N";
            entity.PPT_PC_RAUNVESTEDVAL = pc.RAUnvestedValue  ? "Y" : "N";
            entity.PPT_PC_RARELEASABLE = pc.RAReleasable ? "Y" : "N";
            entity.PPT_PC_RADEFERREDVESTED = pc.RADeferredVested ? "Y" : "N";
            // performance award
            entity.PPT_PC_PAGRANTNUM = pc.PAGrantNumber ? "Y" : "N";
            entity.PPT_PC_PAGRANTDATE = pc.PAGrantDate ? "Y" : "N";
            entity.PPT_PC_PAGRANTTYPE = pc.PAGrantType ? "Y" : "N";
            entity.PPT_PC_PAVALATGRANT = pc.PAValAtGrant ? "Y" : "N";
            entity.PPT_PC_PAPLAN = pc.PAPlan ? "Y" : "N";
            entity.PPT_PC_PAGRANTED = pc.PAGranted ? "Y" : "N";
            entity.PPT_PC_PAVESTED = pc.PAVested ? "Y" : "N";
            entity.PPT_PC_PARELEASED = pc.PAReleased ? "Y" : "N";
            entity.PPT_PC_PACANCELLED = pc.PACancelled ? "Y" : "N";
            entity.PPT_PC_PAUNVESTED = pc.PAUnvested ? "Y" : "N";
            entity.PPT_PC_PACURRMKTSHARE = pc.PACurrMktShare ? "Y" : "N";
            entity.PPT_PC_PAVESTEDVAL = pc.PAVestedValue ? "Y" : "N";
            entity.PPT_PC_PAUNVESTEDVAL = pc.PAUnvestedValue ? "Y" : "N";
            entity.PPT_PC_PARELEASABLE = pc.PAReleasable ? "Y" : "N";
            entity.PPT_PC_PADEFERREDVESTED = pc.PADeferredVested ? "Y" : "N";
            //// convertible debt
            //entity.PPT_PC_CD_ID = pc.CDId ? "Y" : "N";
            //entity.PPT_PC_CD_ISSUEDATE = pc.CDIssueDate ? "Y" : "N";
            //entity.PPT_PC_CD_PRINCIPAL = pc.CDPrincipal ? "Y" : "N";
            //entity.PPT_PC_CD_INTERESTRATE = pc.CDInterestRate ? "Y" : "N";
            //entity.PPT_PC_CD_INTERESTACCRUED = pc.CDInterestAccrued ? "Y" : "N";
            //entity.PPT_PC_CD_CONVERSIONPRICE = pc.CDConversionPrice ? "Y" : "N";
            //entity.PPT_PC_CD_DISCOUNTPERCENT = pc.CDDiscountPercent ? "Y" : "N";
            //entity.PPT_PC_CD_DISCOUNTPRICE = pc.CDDiscountPrice ? "Y" : "N";
            //entity.PPT_PC_CD_ESTCONVERSIONSHRS = pc.CDEstimatedConversionShares ? "Y" : "N";
            //entity.PPT_PC_CD_CONVERSIONSECURITY = pc.CDConversionSecurity ? "Y" : "N";
            //entity.PPT_PC_CD_CONVERTED = pc.CDConverted ? "Y" : "N";
            //entity.PPT_PC_CD_CONVERSIONDATE = pc.CDConversionDate ? "Y" : "N";
            //entity.PPT_PC_CD_MATURITYDATE = pc.CDMaturityDate ? "Y" : "N";
            //// safe
            //entity.PPT_PC_SF_ID = pc.SFId ? "Y" : "N";
            //entity.PPT_PC_SF_ISSUEDATE = pc.SFIssueDate ? "Y" : "N";
            //entity.PPT_PC_SF_PRINCIPAL = pc.SFPrincipal ? "Y" : "N";
            //entity.PPT_PC_SF_CONVERSIONPRICE = pc.SFConversionPrice ? "Y" : "N";
            //entity.PPT_PC_SF_DISCOUNTPERCENT = pc.SFDiscountPercent ? "Y" : "N";
            //entity.PPT_PC_SF_DISCOUNTPRICE = pc.SFDiscountPrice ? "Y" : "N";
            //entity.PPT_PC_SF_ESTCONVERSIONSHRS = pc.SFEstimatedConversionShares ? "Y" : "N";
            //entity.PPT_PC_SF_CONVERSIONSECURITY = pc.SFConversionSecurity ? "Y" : "N";
            //entity.PPT_PC_SF_CONVERTED = pc.SFConverted ? "Y" : "N";
            //entity.PPT_PC_SF_CONVERSIONDATE = pc.SFConversionDate ? "Y" : "N";
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new Dashboard Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private DashboardSettings CreateDashboardSettings(dynamic entity)
        {
            return new DashboardSettings()
            {
                SplashScreenMessage = entity.DS_SplashScreenMessage,
                ShowActionsWidget = String.Equals(entity.DS_ShowActionsWidget, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowNewsAndUpdatesWidget = String.Equals(entity.DS_ShowNewsAndUpdatesWidget, "Y", StringComparison.InvariantCultureIgnoreCase),
                ActivityStartDate = (DateTime?)entity.DS_ActivityStartDate ?? new DateTime(0),
                ShowActivityWidget = String.Equals(entity.DS_ShowActivityWidget, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowChartWidget = String.Equals(entity.DS_ShowChartWidget, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowEstimatedValueColumn = String.Equals(entity.DS_ShowEstimatedValueColumn, "Y", StringComparison.InvariantCultureIgnoreCase),
                MethodForEstimatedValueColumn = entity.DS_MethodForEstimatedValueColumn != null ? EstimatedValueMethodTranslator.TranslateEstimatedValueMethod(entity.DS_MethodForEstimatedValueColumn) : EstimatedValueMethod.Market,
                ShowFMVEstimatedValueColumnHeader = String.Equals(entity.DS_ShowFMVEstimatedValueColumnHeader, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVModeler = String.Equals(entity.DS_ShowFMVModeler, "Y", StringComparison.InvariantCultureIgnoreCase),
                //ShowTerminationDetailsOnGrantDetails = String.Equals(entity.N_ShowTerminationDetailsOnGrantDetails, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new Other Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private OtherSettings CreateOtherSettings(dynamic entity)
        {
            return new OtherSettings()
            {
                ShowFMVPortfolioInDetailsSummary = String.Equals(entity.OS_ShowFMVPortfolioInDetailsSummary, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTerminationDetailsOnGrantDetailsView = String.Equals(entity.OS_ShowTerminationDetailsOnGrantDetailsView, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowRSTaxElectionWizard = String.Equals(entity.OS_ShowRSTaxElectionWizard, "Y", StringComparison.InvariantCultureIgnoreCase),
                PaymentInstructionsForEmployeeExercise = entity.OS_PaymentInstructionsForEmployeeExercise,
                EnableExerciseVisibility = String.Equals(entity.OS_EnableExerciseVisibility, "Y", StringComparison.InvariantCultureIgnoreCase),
                EnablePublicCompanyExerciseWizard = String.Equals(entity.OS_EnablePublicCompanyExerciseWizard, "Y", StringComparison.InvariantCultureIgnoreCase),
                EnableCashDivVisibility = String.Equals(entity.OS_EnableCashDivVisibility, "Y", StringComparison.InvariantCultureIgnoreCase),
                MarketPriceChoice = entity.OS_MarketPriceChoice,
                MarketPriceSecurityId = (int?)entity.OS_MarketPriceSecurityId
            };
        }
        /// <summary> 
        /// Receives an anonymous type entity and builds up a new Tab Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private TabsSettings CreateTabsSettings(dynamic entity)
        {
            return new TabsSettings()
            {
                ShowDashboardTab = String.Equals(entity.TS_ShowDashboardTab, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowPortfolioTab = String.Equals(entity.TS_ShowPortfolioTab, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTransactionsTab = String.Equals(entity.TS_ShowTransactionsTab, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSharesIssuedTab = String.Equals(entity.TS_ShowSharesIssuedTab, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowESPPTab = String.Equals(entity.TS_ShowESPPTab, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowDocumentsTab = String.Equals(entity.TS_ShowDocumentsTab, "Y", StringComparison.InvariantCultureIgnoreCase),

                DashboardTabText = entity.TS_DashboardTab,
                PortfolioTabText = entity.TS_PortfolioTab,
                TransactionsTabText = entity.TS_TransactionsTab,
                SharesOwnedTabText = entity.TS_SharesOwnedTab,
                ESPPTabText = entity.TS_ESPPTab,
                DocumentsTabText = entity.TS_DocumentsTab
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new Statements Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private StatementsSettings CreateStatementsSettings(dynamic entity)
        {
            return new StatementsSettings()
            {
                ShowCustomDatesForStatements = String.Equals(entity.SS_ShowCustomDatesForStatements, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowPortfolioStatement = String.Equals(entity.SS_ShowPortfolioStatement, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowParticipantHoldings = String.Equals(entity.SS_ShowParticipantHoldings, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowRestrictedBasedAwardTransaction = String.Equals(entity.SS_ShowRestrictedBasedAwardTransaction, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowExerciseStatement = String.Equals(entity.SS_ShowExerciseStatement, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTaxForm6039Form3921ISOExercises = String.Equals(entity.SS_ShowTaxForm6039Form3921ISOExercises, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTaxForm6039Form3922ESPPTransactions = String.Equals(entity.SS_ShowTaxForm6039Form3922ESPPTransactions, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowESSPPartSummary = String.Equals(entity.SS_ShowESSPPartSummary, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowOptionsSARExercise = String.Equals(entity.SS_ShowOptionsSARExercise, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowOptionsOutstandInTheMoney = String.Equals(entity.SS_ShowOptionsOutstandInTheMoney, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowReleaseSummary = String.Equals(entity.SS_ShowReleaseSummary, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new LegacyPortalOptions
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private LegacyPortalOptions CreateLegacyPortalOptions(dynamic entity)
        {
            return new LegacyPortalOptions()
            {
                SetMarketPriceToZeroOnPortfolio = String.Equals(entity.L_SetMarketPriceToZeroOnPortfolio, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSalePriceAsNAOnExerciseDetail = String.Equals(entity.L_ShowSalePriceAsNAOnExerciseDetail, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSecuritiesListOnTransactionPage = String.Equals(entity.L_ShowSecuritiesListOnTransactionPage, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowRSElectionsWizard = String.Equals(entity.L_ShowRSElectionsWizard, "Y", StringComparison.InvariantCultureIgnoreCase),
                AllowSalePriceEntryOnModeling = String.Equals(entity.L_AllowSalePriceEntryOnModeling, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVOnHeader = String.Equals(entity.L_ShowFMVOnHeader, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVOnGridIfSingle = String.Equals(entity.L_ShowFMVOnGridIfSingle, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowCompanyNameOnHeader = String.Equals(entity.L_ShowCompanyNameOnHeader, "Y", StringComparison.InvariantCultureIgnoreCase),
                AlwaysShowPlanColumn = String.Equals(entity.L_AlwaysShowPlanColumn, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowBrokerInfo = String.Equals(entity.L_ShowBrokerInfo, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        private PortfolioColumnsSettings CreatePortfolioSettings(dynamic entity)
        {
            return new PortfolioColumnsSettings()
            {
                //StockOptions
                SOGrantNumber = String.Equals(entity.PC_SOGrantNumber, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantDate = String.Equals(entity.PC_SOGrantDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantType = String.Equals(entity.PC_SOGrantType, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantPrice = String.Equals(entity.PC_SOGrantPrice, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOPlan = String.Equals(entity.PC_SOPlan, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGranted = String.Equals(entity.PC_SOGranted, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOVested = String.Equals(entity.PC_SOVested, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercised = String.Equals(entity.PC_SOExercised, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOCancelled = String.Equals(entity.PC_SOCancelled, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisable = String.Equals(entity.PC_SOExercisable, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOUnvested = String.Equals(entity.PC_SOUnvested, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOCurrMktShare = String.Equals(entity.PC_SOCurrMktShare, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOVestedValue = String.Equals(entity.PC_SOVestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOUnvestedValue = String.Equals(entity.PC_SOUnvestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisableValue = String.Equals(entity.PC_SOExercisableValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisePending = String.Equals(entity.PC_SOExercisePending, "Y", StringComparison.InvariantCultureIgnoreCase),
                //RestrictedAwards
                RAGrantNumber = String.Equals(entity.PC_RAGrantNumber, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGrantDate = String.Equals(entity.PC_RAGrantDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGrantType = String.Equals(entity.PC_RAGrantType, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAValAtGrant = String.Equals(entity.PC_RAValueAtGrant, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAPlan = String.Equals(entity.PC_RAPlan, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGranted = String.Equals(entity.PC_RAGranted, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAVested = String.Equals(entity.PC_RAVested, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAReleased = String.Equals(entity.PC_RAReleased, "Y", StringComparison.InvariantCultureIgnoreCase),
                RACancelled = String.Equals(entity.PC_RACancelled, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAUnvested = String.Equals(entity.PC_RAUnvested, "Y", StringComparison.InvariantCultureIgnoreCase),
                RACurrMktShare = String.Equals(entity.PC_RACurrMktShare, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAVestedValue = String.Equals(entity.PC_RAVestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAUnvestedValue = String.Equals(entity.PC_RAUnvestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAReleasable = String.Equals(entity.PC_RAReleasable, "Y", StringComparison.InvariantCultureIgnoreCase),
                RADeferredVested = String.Equals(entity.PC_RADeferredVested, "Y", StringComparison.InvariantCultureIgnoreCase),
                //PerformanceAwards
                PAGrantNumber = String.Equals(entity.PC_PAGrantNumber, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGrantDate = String.Equals(entity.PC_PAGrantDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGrantType = String.Equals(entity.PC_PAGrantType, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAValAtGrant = String.Equals(entity.PC_PAValueAtGrant, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAPlan = String.Equals(entity.PC_PAPlan, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGranted = String.Equals(entity.PC_PAGranted, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAVested = String.Equals(entity.PC_PAVested, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAReleased = String.Equals(entity.PC_PAReleased, "Y", StringComparison.InvariantCultureIgnoreCase),
                PACancelled = String.Equals(entity.PC_PACancelled, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAUnvested = String.Equals(entity.PC_PAUnvested, "Y", StringComparison.InvariantCultureIgnoreCase),
                PACurrMktShare = String.Equals(entity.PC_PACurrMktShare, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAVestedValue = String.Equals(entity.PC_PAVestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAUnvestedValue = String.Equals(entity.PC_PAUnvestedValue, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAReleasable = String.Equals(entity.PC_PAReleasable, "Y", StringComparison.InvariantCultureIgnoreCase),
                PADeferredVested = String.Equals(entity.PC_PADeferredVested, "Y", StringComparison.InvariantCultureIgnoreCase),
                //// Convertible Debt
                //CDId = String.Equals(entity.PC_CDID, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDIssueDate = String.Equals(entity.PC_CDIssueDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDPrincipal = String.Equals(entity.PC_CDPrincipal, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDInterestRate = String.Equals(entity.PC_CDInterestRate, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDInterestAccrued = String.Equals(entity.PC_CDInterestAccrued, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDConversionPrice = String.Equals(entity.PC_CDConversionPrice, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDDiscountPercent = String.Equals(entity.PC_CDDiscountPercent, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDDiscountPrice = String.Equals(entity.PC_CDDiscountPrice, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDEstimatedConversionShares = String.Equals(entity.PC_CDEstimatedConversionShares, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDConversionSecurity = String.Equals(entity.PC_CDConversionSecurity, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDConverted = String.Equals(entity.PC_CDConverted, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDConversionDate = String.Equals(entity.PC_CDConversionDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                //CDMaturityDate = String.Equals(entity.PC_CDMaturityDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                //// SAFE
                //SFId = String.Equals(entity.PC_SFID, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFIssueDate = String.Equals(entity.PC_SFIssueDate, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFPrincipal = String.Equals(entity.PC_SFPrincipal, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFConversionPrice = String.Equals(entity.PC_SFConversionPrice, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFDiscountPercent = String.Equals(entity.PC_SFDiscountPercent, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFDiscountPrice = String.Equals(entity.PC_SFDiscountPrice, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFEstimatedConversionShares = String.Equals(entity.PC_SFEstimatedConversionShares, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFConversionSecurity = String.Equals(entity.PC_SFConversionSecurity, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFConverted = String.Equals(entity.PC_SFConverted, "Y", StringComparison.InvariantCultureIgnoreCase),
                //SFConversionDate = String.Equals(entity.PC_SFConversionDate, "Y", StringComparison.InvariantCultureIgnoreCase)
                // Convertible Debt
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
                // SAFE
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
            };
        }

        private PortfolioPageSettings CreatePortfolioPageSettings(dynamic entity)
        {
            return new PortfolioPageSettings()
            {
                // Portfolio Page Settings
                ShowAllCanceledGrants = String.Equals(entity.PP_ShowAllCancelledGrants, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowAllRepricedGrants = String.Equals(entity.PP_ShowAllRepricedGrants, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new ExerciseTransactionInfo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private FtpProfile CreateFtpProfile(dynamic entity)
        {
            return new FtpProfile()
            {
                FtpDomain = entity.FtpDomain,
                ExpirationDate = entity.FtpExpirationDate?.ToString(),
                Password = entity.FtpPassword,
                PasswordDBI = entity.FtpPasswordDBI,
                Username = entity.FtpUserName,
                UseSFTP = String.Equals(entity.FtpUseSFTP, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new ExecutiveCompDisclouseInfo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private ExecutiveCompDisclosureInfo CreateExecutiveCompDisclosureInfo(dynamic entity)
        {
            return new ExecutiveCompDisclosureInfo()
            {
                UseTaxableGainFMVFromTransaction = String.Equals(entity.ExecComp_DisclosureGainPrice, "T", StringComparison.InvariantCultureIgnoreCase),
                FMVBasis = entity.ExecComp_FMVBasis != null ? FMVBasisTranslator.TranslateFMVBasis(entity.ExecComp_FMVBasis) : null,
                PriceDay = entity.ExecComp_PriceDay != null ? PriceDayTranslator.TranslatePriceDay(entity.ExecComp_PriceDay) : null,
                ExchangeClosedRule = entity.ExecComp_ExchangeClosedRule != null ? ExchangeClosedRuleTranslator.TranslateExchangeClosedRule(entity.ExecComp_ExchangeClosedRule) : null,
            };
        }

        private ParticipantPortalConfiguration CreateNewParticipantPortalConfiguration(dynamic entity)
        {
            return new ParticipantPortalConfiguration()
            {
                DisplayLine1 = entity.PPC_DisplayLine1,
                DisplayLine2 = entity.PPC_DisplayLine2,
                DisplayLine3 = entity.PPC_DisplayLine3,
                ParticipantPortalMessage = entity.PPC_ParticipantPortalMessage,
                ParticipantPortalLabels = entity.PPC_ParticipantPortalLabels,
                LegacyPortalOptions = CreateLegacyPortalOptions(entity),
                DashboardSettings = CreateDashboardSettings(entity),
                OtherSettings = CreateOtherSettings(entity),
                TabsSettings = CreateTabsSettings(entity),
                StatementsSettings = CreateStatementsSettings(entity),
                PortfolioColumnsSettings = CreatePortfolioSettings(entity),
                PortfolioPageSettings = CreatePortfolioPageSettings(entity)
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new Fix Exercise Settings object
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private FixExerciseSettings CreateFixExerciseSettings(dynamic entity)
        {
            return new FixExerciseSettings()
            {
                CompanyTransAttestationDate = entity.FixS_CompanyAttestation,
                CompanyAttestation = entity.FixS_CompanyAttestation != null,
                AllowElectionSDSFixOrdersWhenExchClosed = String.Equals("Y", entity.FixS_AllowElectionSDSFixOrdersWhenExchClosed),
                NonSale_RequireSOAReleaseForSettlement = String.Equals("Y", entity.FixS_NonSale_RequireSOARReleaseForSettlement),
                Sale_RequireSOAReleaseForSettlement = String.Equals("Y", entity.FixS_Sale_RequireSOARReleaseForSettlement),
                Sale_MinTransactionSpreadAmt = entity.FixS_Sale_MinTransactionSpreadAmt,
                Sale_MinSaleProceedsAmt = entity.FixS_Sale_MinSaleProceedsAmt,
                NonSale_MinTransactionSpreadAmt = entity.FixS_NonSale_MinTransactionSpreadAmt,
                ExerciseDateNonSaleMarketClosedRule = entity.FixS_ExerciseDateNonSaleMarketClosedRule != null ? ExerciseRuleTranslator.TranslateExerciseRule(entity.FixS_ExerciseDateNonSaleMarketClosedRule) : null,
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new FixSettings object
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private FixSettings CreateFixSettings(dynamic entity)
        {
            return new FixSettings()
            {

                //FixTickerSymbol = entity.Fix_FixTickerSymbol != null ? FixTickerSymbolTranslator.TranslateFixTickerSymbol(entity.Fix_FixTickerSymbol) : null,
                FixTickerSymbol = entity.Fix_FixTickerSymbol,
                ParticipantTaxLocation =
                    ParticipantTaxLocationTranslator.TranslateTaxLocation(entity.Fix_ParticipantTaxLocationCode),
                AutomaticDBIApprovalFlag =
                    String.Equals(entity.Fix_AutomaticDBIApprovalFlag, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an company ID and builds user defined labels list
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="labelGroup"></param>
        /// <returns></returns>
        private LabelInfo CreateLabelSettings(int companyId, string labelGroup)
        {
            LabelInfo userLables = new LabelInfo();
            var entities = (from obj in context.EMS_WEB_SITE_OBJECTS
                    .Where(x => x.COMPANYID == companyId && x.OBJECTGROUP.Equals(labelGroup))
                            join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                            select new
                            {
                                key = obj.OBJECTKEY,
                                value = obj.OBJECTVALUE,
                                controlType = control.CONTROLTYPE
                            });
            foreach(var entity in entities)
            {
                switch (entity.key.Replace("USER", "").Replace("GRANT", ""))
                {
                    case "CODE1":
                        userLables.label1 = entity.value;
                        userLables.labelFlag1 = entity.controlType == "C";
                        break;
                    case "CODE2":
                        userLables.label2 = entity.value;
                        userLables.labelFlag2 = entity.controlType == "C";
                        break;
                    case "CODE3":
                        userLables.label3 = entity.value;
                        userLables.labelFlag3 = entity.controlType == "C";
                        break;
                    case "CODE4":
                        userLables.label4 = entity.value;
                        userLables.labelFlag4 = entity.controlType == "C";
                        break;
                    case "CODE5":
                        userLables.label5 = entity.value;
                        userLables.labelFlag5 = entity.controlType == "C";
                        break;
                    case "CODE6":
                        userLables.label6 = entity.value;
                        userLables.labelFlag6 = entity.controlType == "C";
                        break;
                    case "CODE7":
                        userLables.label7 = entity.value;
                        userLables.labelFlag7 = entity.controlType == "C";
                        break;
                    case "CODE8":
                        userLables.label8 = entity.value;
                        userLables.labelFlag8 = entity.controlType == "C";
                        break;
                    case "CODE9":
                        userLables.label9 = entity.value;
                        userLables.labelFlag9 = entity.controlType == "C";
                        break;
                    case "CODE10":
                        userLables.label10 = entity.value;
                        userLables.labelFlag10 = entity.controlType == "C";
                        break;
                    case "CODE11":
                        userLables.label11 = entity.value;
                        userLables.labelFlag11 = entity.controlType == "C";
                        break;
                    case "CODE12":
                        userLables.label12 = entity.value;
                        userLables.labelFlag12 = entity.controlType == "C";
                        break;
                }
            }
            return userLables;
        }
        /// <summary>
        /// Receive an anonymous type entity and builds up a new Address
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Address CreateCompanyAddress(dynamic entity)
        {
            return new Address()
            {
                AddressLine1 = entity.C_AddressLine1,
                AddressLine2 = entity.C_AddressLine2,
                City = entity.C_City,
                State = entity.C_State,
                PostalCode = entity.C_ZipCode,
                Country = entity.C_Country
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new list of ContactInfos
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private ContactInfo CreatePrimaryContact(dynamic entity)
        {
            ContactInfo ci = new ContactInfo();
            foreach (var contact in entity)
            {
                ci.Id = Convert.ToInt32(contact.CONTACTINFOID);
                ci.CompanyId = Convert.ToInt32(contact.COMPANYID);
                ci.FirstName = contact.FIRSTNAME;
                ci.MiddleInitial = contact.MIDDLEINITIAL;
                ci.LastName = contact.LASTNAME;
                ci.Address = new Address()
                {
                    AddressLine1 = contact.ADDRESSLINE1,
                    AddressLine2 = contact.ADDRESSLINE2,
                    City = contact.CITY,
                    State = contact.STATE ?? " ",
                    PostalCode = contact.ZIPCODE,
                    Country = contact.COUNTRY,
                };
                ci.OfficePhone = contact.OFFICEPHONE;
                ci.HomePhone = contact.HOMEPHONE;
                ci.CellPhone = contact.CELLPHONE;
                ci.FaxPhone = contact.FAXPHONE;
                ci.Email = contact.EMAILADDRESS;
                ci.Title = contact.TITLE;
                ci.ProfessionalDesignation = contact.PROFESSIONALDESIGNATION;
            }
            return ci;
        }

        private bool GetShowBrokerJurisdictionFlag(int companyId)
        {
            bool showBrokerJurisdiction = false;
            int cnt = context.EMS_CONNECTOR_COMPANY.Count(x => x.COMPANYID == companyId &&
                                                          x.EMS_CONNECTOR.COMPANYID == 101846 &&
                                                          x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE.ToLower() == "broker" &&
                                                          x.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE.ToLower() == "bdbi");
            showBrokerJurisdiction = (cnt > 0);
            return showBrokerJurisdiction;

        }
        #endregion

        #endregion

    }
}

