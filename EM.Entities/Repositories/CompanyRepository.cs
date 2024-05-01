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
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Brokers.Enums;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Brokers;
using EM.DTO.Users;
using EM.Entities.Brokers;
using EM.Entities.Companies;
using EM.Entities.DataAccess;
using EM.Entities.Enums;
using EM.Entities.Extensions;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using Isopoh.Cryptography.Argon2;
using LinqKit;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CompanyRepository : SessionInfoRepository, ICompanyRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyRepository>();
        private readonly IBrokerRepository _brokerRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly IFeatureRepository _featureRepository;

        public CompanyRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository, ISchemaPropertiesRepository schemaPropertiesRepository, IFeatureRepository featureRepository)
            : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _featureRepository = featureRepository;
        }

        [Transaction]
        public Company GetCompanyById(int companyId)
        {
            var company = QueryCompanies(companyId).FirstOrDefault() ?? new Company();
            if (company.ParticipantPortalConfiguration.CompanyLogo == null)
            {
                var logo = context.EMS_COMPANY_FILES.Where(f => f.TYPEID == 3 && f.COMPANYID == companyId).Join(context.EMS_COMPANY_FILE_DATA, f => f.FILEID, fd => fd.FILEID,
                    (f, fd) => new { Logo = fd.DATA });

                company.ParticipantPortalConfiguration.CompanyLogo = logo.FirstOrDefault()?.Logo;
            }

            return company;
        }

        [Transaction]
        public Company GetBasicCompanyById(int companyId)
        {
            var isFxRatesEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnableForeignExchangeRate);
            var entity = context.BS__EMS_COMPANIES.AsExpandable().Where(x => x.COMPANYID == companyId).Select(c => new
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
                HideInteractive = c.EMS_COMPANY_EXTENDED.HIDEINTERACTIVE,
                HideInteractiveV1 = c.EMS_COMPANY_EXTENDED.HIDEINTERACTIVEV1,
                EnablePGV = c.PEERGROUPVOLATILITYENABLEDFLAG,
                FxRatesEnabled = isFxRatesEnabled.Invoke(c),
                ShowParametersOnReports = c.SHOWPARAMETERSONREPORTS,
                c.ALLOWMULTICURRENCY,
                c.EXCHANGERATEBASIS,
                CompanyCurrencies = c.EMS_COMPANY_CURRENCIES.Select(x => x.ISOCURRENCYSYMBOL).ToList(),
                CountryCurrency = c.BS__LOOKUP_VALUE
                            .Where(lv => lv.LOOKUPCATEGORYID == 21    // 21 -> CountryCurrency
                                        && c.BS__LOOKUP_VALUE
                                            .Any(innerLv => innerLv.LOOKUPCATEGORYID == 24    // 24 -> BaseCurrency
                                                    && lv.VALUE == innerLv.VALUE))
                            .Select(lv => lv.DESCRIPTION.Substring(2, 3))
                            .FirstOrDefault()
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
                CurrencySettings = entity.FxRatesEnabled ? new CurrencySettings()
                {
                    AllowMultiCurrency = entity.ALLOWMULTICURRENCY == "Y",
                    ExchangeRateBasis = entity.EXCHANGERATEBASIS,
                    Currencies = entity.CompanyCurrencies.Any() ? GetCurrencyInfos(companyId, entity.CompanyCurrencies).ToList() : new List<CurrencyInfo>(),
                    CompanyCurrency = entity.CountryCurrency
                } : null,
                HideInteractive = entity.HideInteractive,
                HideInteractiveV1 = entity.HideInteractiveV1,
                EnablePGV = entity.EnablePGV.Equals("y", StringComparison.InvariantCultureIgnoreCase),
                EnableLongShares = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled
            };
        }

        [Transaction]
        public List<Company> GetCompanies()
        {
            return QueryCompanies(null) ?? new List<Company>();
        }

        [Transaction]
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
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: 1", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds);
            return companyExtended;
        }

        [Trace]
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
                        MethodForEstimatedPIUValueColumn = raw.PPT_PIU_EST_VALUE_METHOD != null ? EstimatedPIUValueMethodTranslator.TranslateEstimatedPIUValueMethod(raw.PPT_PIU_EST_VALUE_METHOD) : EstimatedPIUValueMethod.Gross,
                        ShowActionsWidget = string.Equals(raw.PPT_DASH_SHOW_ACTIONS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowActivityWidget = string.Equals(raw.PPT_DASH_SHOW_ACTIVITY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowChartWidget = string.Equals(raw.PPT_DASH_SHOW_CHART ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowEstimatedValueColumn = string.Equals(raw.ISDISPVALUE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVEstimatedValueColumnHeader = string.Equals(raw.PPT_CHART_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVModeler = string.Equals(raw.PPT_DASH_CHART_MODELER ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowNewsAndUpdatesWidget = string.Equals(raw.PPT_DASH_SHOW_NEWS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        DisplayBlackoutPeriodBanner = string.Equals(raw.PPT_DASH_SHOW_BLACKOUT_PERIOD ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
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
                    ParticipantPortalSettings = new ParticipantPortalSettings()
                    {
                        MarketPriceChoice = raw.PPTPORTALSECURITYPRICECHOICE,
                        MarketPriceSecurityId = (int?)raw.PPTPORTALMARKETPRICESECURITYID,
                    },
                    OtherSettings = new OtherSettings()
                    {
                        EnableCashDivVisibility = string.Equals(raw.PPT_ENBL_CASHDIV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ApplyMaxPerfFactorToEarnableShares = string.Equals(raw.PPT_APPLY_MAXPERFFACTOR ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        EnableExerciseVisibility = string.Equals(raw.PPT_ENBL_EXER ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        EnablePublicCompanyExerciseWizard = string.Equals(raw.PPT_ENBL_EXER_FIXORDERS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PaymentInstructionsForEmployeeExercise = raw.EMPEXERCISEMESSAGE,
                        ShowRSTaxElectionWizard = string.Equals(raw.PPT_RSTAX_ELECT_WIZ ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        Decimalization = Newtonsoft.Json.JsonConvert.DeserializeObject<DecimalizationSettings>(raw.PPT_DECIMALIZATION ?? "{}"),
                        SignatureAgreementTextForPrivateCompany = raw.SIGNATUREAGREEMENTTEXT,
                        ExerciseAgreementType = raw.EXERCISEAGREEMENTTYPE,
                        EnableGrantAcceptance = string.Equals(raw.PPT_GRANT_ACCEPTANCE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    ParticipantPortalLabels = raw.PPT_LABELS,
                    PortfolioColumnsSettings = new PortfolioColumnsSettings()
                    {
                        PAAction = string.Equals(raw.PPT_PC_PAACTION ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAValueAtGrantPerShare = string.Equals(raw.PPT_PC_PAVALUEATGRANTPERSHARE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAEarnableShares = string.Equals(raw.PPT_PC_PAEARNABLESHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAEarnableSharesValue = string.Equals(raw.PPT_PC_PAEARNABLESHARESVALUE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PACurrentMarketPrice = string.Equals(raw.PPT_PC_PACURRENTMARKETPRICE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PATotal = string.Equals(raw.PPT_PC_PATOTAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PACancelled = string.Equals(raw.PPT_PC_PACANCELLED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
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
                        PAVested = string.Equals(raw.PPT_PC_PAVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAVestedValue = string.Equals(raw.PPT_PC_PAVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PAValueAtVest = string.Equals(raw.PPT_PC_PAVALUEATVEST ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PANetShares = string.Equals(raw.PPT_PC_PANETSHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PANetShareValues = string.Equals(raw.PPT_PC_PANETSHAREVALUES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PASharesWithheldForTaxes = string.Equals(raw.PPT_PC_PASHARESWTHELDFTAXES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PONetShares = string.Equals(raw.PPT_PC_PO_NETSHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PONetSharesValue = string.Equals(raw.PPT_PC_PO_NETSHARESVALUE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        PADeferredVestedValue = string.Equals(raw.PPT_PC_PA_DEFERRED_VESTED_VAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),

                        RAAction = string.Equals(raw.PPT_PC_RA_ACTION ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantNumber = string.Equals(raw.PPT_PC_RA_GRANTNUM ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantDate = string.Equals(raw.PPT_PC_RA_GRANTDATE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGrantType = string.Equals(raw.PPT_PC_RA_GRANTTYPE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAMarketPriceAtGrant = string.Equals(raw.PPT_PC_RA_MKPRICEGRANT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAPlan = string.Equals(raw.PPT_PC_RA_PLAN ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAGranted = string.Equals(raw.PPT_PC_RA_GRANTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAVested = string.Equals(raw.PPT_PC_RA_VESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAReleased = string.Equals(raw.PPT_PC_RA_RELEASED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RACancelled = string.Equals(raw.PPT_PC_RA_CANCELLED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAUnvested = string.Equals(raw.PPT_PC_RA_UNVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAReleasable = string.Equals(raw.PPT_PC_RA_RELEASABLE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RADeferredVested = string.Equals(raw.PPT_PC_RA_DEFERREDVESTED ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAValueAtVest = string.Equals(raw.PPT_PC_RA_VALUEATVEST ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RACurrentMarketPrice = string.Equals(raw.PPT_PC_RA_CURMKPRICE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAVestedValue = string.Equals(raw.PPT_PC_RA_VESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RAUnvestedValue = string.Equals(raw.PPT_PC_RA_UNVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RANetShares = string.Equals(raw.PPT_PC_RA_NETSHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RANetShareValues = string.Equals(raw.PPT_PC_RA_NETSHAREVALUES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RASharesWithheldForTaxes = string.Equals(raw.PPT_PC_RA_SHARESWTHELDFTAXES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RATotal = string.Equals(raw.PPT_PC_RA_TOTAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        RADeferredVestedValue = string.Equals(raw.PPT_PC_RA_DEFERRED_VESTED_VAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),

                        SOAction = string.Equals(raw.PPT_PC_SOACTION ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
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
                        SOVestedValue = string.Equals(raw.PPT_PC_SOVESTEDVAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SONetShares = string.Equals(raw.PPT_PC_SONETSHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SONetShareValues = string.Equals(raw.PPT_PC_SONETSHAREVALUES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOSharesWithheldForTaxes = string.Equals(raw.PPT_PC_SOSHARESWTHELDFTAXES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOGrantExpiration = string.Equals(raw.PPT_PC_SOGRANTEXPIRATION ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        SOTotal = string.Equals(raw.PPT_PC_SOTOTAL ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    PortfolioPageSettings = new PortfolioPageSettings()
                    {
                        ShowAllCanceledGrants = string.Equals(raw.PPT_PRT_SHOWCANCELEDGRANTS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowAllRepricedGrants = string.Equals(raw.PPT_PRT_SHOWREPRICEDGRANTS ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowLongShares = string.Equals(raw.PPT_PRT_SHOWLONGSHARES ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowFMVPortfolioInDetailsSummary = string.Equals(raw.PPT_GRANT_DETAILS_SHOW_FMV ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowTerminationDetailsOnGrantDetailsView = string.Equals(raw.PPT_GRNTDET_TERMDET ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase)
                    },
                    StatementsSettings = new StatementsSettings()
                    {
                        ShowCustomDatesForStatements = string.Equals(raw.PPT_REPORT_ENABLE_DATE_RANGE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowESSPPartSummary = string.Equals(raw.PPT_RPT_ESSPPARTSUMMARY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowExerciseStatement = string.Equals(raw.PPT_RPT_EXERCISESTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowOptionsOutstandInTheMoney = string.Equals(raw.PPT_RPT_OPTOUTSTANDINTHEMONEY ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowOptionsSARExercise = string.Equals(raw.PPT_RPT_OPTIONSAREXERCISE ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowParticipantHoldings = string.Equals(raw.PPT_RPT_HOLDINGSTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
                        ShowParticipantGrantStatus = string.Equals(raw.PPT_RPT_GRANTSTATUSSTATEMENT ?? string.Empty, "Y", StringComparison.InvariantCultureIgnoreCase),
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

        [Trace]
        private List<Company> QueryCompanies(int? companyId)
        {
            var isFxRatesEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnableForeignExchangeRate);
            try
            {
                var predicate = PredicateBuilder.True<BS__EMS_COMPANY>();
                if (companyId.HasValue) predicate = predicate.And(x => x.COMPANYID == companyId.Value);

                // refactored to include ems_company_extended to avoid the invalid program exception thrown in some environments (unknown reason why)
                // once we reached > 180 fields in the select some internal environments threw exception, while others still worked
                var entities = context.BS__EMS_COMPANIES.AsExpandable().Where(predicate)
                    .Include(x => x.EMS_COMPANY_EXTENDED)
                    .Select(x => new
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
                        x.EMS_COMPANY_EXTENDED,
                        UseBankingForIncremental = x.USEBANKINGFORINCREMENTAL,
                        RevertSSOonTerm = x.ONTERMINATIONDISABLESSO,
                        CreateZeroLimitReached = x.EMS_COMPANY_EXTENDED.CREATEZEROLIMITREACHED,
                        StateOfIncorporation = x.BS__LOOKUP_VALUE.Where(lv => lv.COMPANYID == x.COMPANYID && lv.LOOKUPID == x.INCORPSTATELOOKUPID).Max(lv => (decimal?)lv.LOOKUPID),
                        TaxId = x.TAXID,
                        BrokerId = x.BROKERID,
                        DefaultFixBrokerID = x.COMPANYDEDICATEDFIXBROKER,
                        FiscalYearEnd = x.FISCALYEAREND,
                        ChannelPartnerId = x.CHANNELPARTNERID,
                        SetupPeriodEndDate = x.SETUPPERIODENDDATE,
                        ReportParametersOnCSV = x.REPORTPARAMETERSONCSV,
                        ShowParametersOnReports = x.SHOWPARAMETERSONREPORTS,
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
                        IsCapTableAnalyticsCompany = x.CAPTABLEANALYTICSFLAG,
                        HasBoxApiKey = context.EMS_VENDOR_SERVICES
                                            .Where(s => s.SERVICETYPE == "BOXUPLOAD" && s.STATUS == "ACTIVE")
                                            .Join(context.EMS_VENDOR_COMPANY.Where(c => c.COMPANYID == x.COMPANYID && c.STATUS == "ACTIVE"),
                                                 svc => svc.ID,
                                                 cmpny => cmpny.VENDOR_SERVICE_ID,
                                                 (svc, cmpny) => new { ApiKey = cmpny.APIKEY }).Max(j => j.ApiKey),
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
                        PPC_ParticipantPortalMessage = context.EMS_PARTICIPANT_HOME_PAGE_MSGS.Where(pm => pm.COMPANYID == x.COMPANYID).Max(pm => pm.MESSAGE),
                        DS_ActivityStartDate = (DateTime?)x.EMS_COMPANY_EXTENDED.PPT_ACTIVITYSTARTDATE ?? null,
                        DS_TransactionsStartDate = (DateTime?)x.EMS_COMPANY_EXTENDED.PPT_TRANSACTIONSTARTDATE ?? null,
                        HideInteractive = x.EMS_COMPANY_EXTENDED.HIDEINTERACTIVE,
                        HideInteractiveV1 = x.EMS_COMPANY_EXTENDED.HIDEINTERACTIVEV1,
                        FxRatedEnabled = isFxRatesEnabled.Invoke(x),
                        x.ALLOWMULTICURRENCY,
                        x.EXCHANGERATEBASIS,
                        CompanyCurrencies = x.EMS_COMPANY_CURRENCIES.Select(c => c.ISOCURRENCYSYMBOL).ToList(),
                        x.DISPLAYBROKERACCOUNT
                    }).ToList();

                var companies = new List<Company>();
                foreach (var entity in entities)
                {
                    var companyBrokerInterface = context.EMS_COMPANY_BROKER_INTERFACES.AsNoTracking()
                        .FirstOrDefault(x => x.COMPANYID == entity.Id);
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
                        DTCIdentifier = entity.EMS_COMPANY_EXTENDED.DTC,
                        CUSIP = entity.EMS_COMPANY_EXTENDED.CUSIP,
                        DeuPrecision = entity.DeuPrecision.ToInt(),
                        UseBankingForIncremental = entity.UseBankingForIncremental == "Y",
                        RevertSSOonTermination = entity.RevertSSOonTerm == "Y",
                        CreateZeroLimitReached = entity.CreateZeroLimitReached == "Y",
                        StateOfIncorporation = entity.StateOfIncorporation,
                        TaxId = !string.IsNullOrEmpty(entity.TaxId) ? entity.TaxId.Trim().Length == 9 ? entity.TaxId.Insert(2, "-") : entity.TaxId.Trim() : "",
                        BrokerId = entity.BrokerId.ToInt(),
                        DedicatedFixBrokerId = entity.DefaultFixBrokerID.ToInt(),
                        ChannelPartnerId = entity.ChannelPartnerId.ToInt(),
                        SetupPeriodEndDate = (DateTime?)entity.SetupPeriodEndDate,
                        ClientCompanyId = entity.M_ClientCompanyID,
                        FiscalYearEnd = entity.FiscalYearEnd != null ? ((decimal)entity.FiscalYearEnd).ToDateString() : "12/31",
                        ParticipantPortalChoice = entity.EMS_COMPANY_EXTENDED.PPTPORTALCHOICE.ToInt(),
                        HasBoxApiKey = !string.IsNullOrEmpty(entity.HasBoxApiKey),
                        //IsProxyCompany = entity.ProxyCompany ???
                        ReportParametersOnCsv = entity.ReportParametersOnCSV,
                        ShowParametersOnReports = entity.ShowParametersOnReports == "Y",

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
                        ParticipantPortalConfiguration = CreateNewParticipantPortalConfiguration(entity),
                        EnableLongShares = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, entity.Id.ToInt()).Enabled,
                        CurrencySettings = entity.FxRatedEnabled ? new CurrencySettings()
                        {
                            AllowMultiCurrency = entity.ALLOWMULTICURRENCY == "Y",
                            ExchangeRateBasis = entity.EXCHANGERATEBASIS,
                            Currencies = entity.CompanyCurrencies.Any() ? GetCurrencyInfos(companyId.Value, entity.CompanyCurrencies).ToList() : new List<CurrencyInfo>()
                        } : null,
                        DisplayBrokerAccountNumberOnReports = entity.DISPLAYBROKERACCOUNT.Equals("Y")
                    };

                    companies.Add(c);
                }

                return companies.OrderBy(x => x.Id).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "QueryCompanies errored.");
                Log.Error(ex.InnerException, "QueryCompanies errored. Inner exception");
            }

            return new List<Company>();
        }


        [Transaction]
        public int GetCompanyIdByURL(string vanityUrl)
        {
            int companyId = 0;
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.EMS_COMPANY_EXTENDED.VANITYURLPREFIX == vanityUrl);
            if (entity != null) companyId = entity.COMPANYID.ToInt();
            return companyId;
        }

        [Transaction]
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

        [Transaction]
        public string GetCompanyStatus(int id)
        {
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == id);
            if (entity != null) return entity.STATUS;
            // default to active
            return "A";
        }

        [Obsolete]
        [Transaction]
        public string GetCompanyName(int companyId)
        {
            return context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                    .Select(x => x.COMPANYNAME)
                    .FirstOrDefault();
        }

        [Transaction]
        public string GetCompanyClientId(int companyId)
        {
            return context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                    .Select(x => x.CLIENTCOMPANYID)
                    .FirstOrDefault();
        }

        [Obsolete]
        [Transaction]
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

        [Transaction]
        public ISaveResult Create(Company company, int userId, int roleId)
        {
            var result = new SaveResult();
            try
            {
                result = PersistCompany(company, userId, roleId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to create company: {CompanyName}", company.CompanyName);
                result.Errors.Add("Database error during save operation");

                throw;
            }
            return result;
        }

        [Transaction]
        public ISaveResult Update(Company company, int userId, int roleId)
        {
            var result = new SaveResult();
            try
            {
                result = PersistCompany(company, userId, roleId, false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save company: {CompanyName}", company.CompanyName);
                result.Errors.Add("Database error during update operation");

                throw;
            }
            return result;
        }

        [Transaction]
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
                Log.Error(ex, "Error deleting company");
                result.AddError("Unable to delete company " + companyId);
            }

            return result;
        }

        [Transaction]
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

            file.TYPEID = (int)FileType.CompanyLogo;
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
                Log.Error(ex, "Error uploading company logo");
                result.AddError("Unable to upload company logo");
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteLogo(int companyId, int userID)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {

                var existing = context.EMS_COMPANY_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DESCR == "Company Logo");
                var fileId = existing.FILEID;
                if (existing != null)
                    context.EMS_COMPANY_FILES.Remove(existing);

                var fileData = context.EMS_COMPANY_FILE_DATA.FirstOrDefault(x => x.COMPANYID == companyId && x.FILEID == fileId);
                if (fileData != null)
                    context.EMS_COMPANY_FILE_DATA.Remove(fileData);

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to delete company logo");
                    result.Errors.Add("Database error during delete operation");

                    trans.Rollback();
                }
            }
            return result;
        }

        [Transaction]
        public CompanyOptions GetCompanyOptions(int companyId, bool hasSeedCapitalSetup, int? brokerId)
        {
            var options = new CompanyOptions();
            options.DateFormats = GetDateFormats();
            options.TransferAgents = GetTransferAgents(companyId);
            options.States = GetStates(companyId);
            options.StatesOfIncorporation = GetStatesOfIncorporation(companyId);
            options.CountriesOfIncorporation = GetCountries(companyId);
            options.Currencies = GetCurrencies(companyId);
            options.CurrencySymbols = GetCurrencySymbols(companyId);
            options.CurrencySymbolsInUse = GetCurrencySymbolsInUse(companyId);
            options.MultiCurrencyMessage = CanDeselectMultiCurrency(companyId);
            options.ExchangeCurrencies = GetCurrencyInfos(companyId);
            options.FMVBasis = GetFMVBasis();
            options.PriceDays = GetPriceDays();
            options.ExchangeClosedRules = GetExchangeClosedRules();
            options.FixTickers = GetFixTickers(companyId);
            options.ParticipantTaxLocations = GetParticipantTaxLocations();
            options.CompanyBrokers = _brokerRepository.GetAvailableBrokerSettings(companyId, brokerId);
            options.PossibleBrokers = GetPossibleBrokers(companyId);
            options.ExerciseRule = GetExerciseRules();
            options.HasSeedCapital = IsSeedCapitalEnabled(companyId, hasSeedCapitalSetup);
            options.PossibleMinPriceIncrement = GetPossibleMinPriceIncrement();
            return options;
        }

        [Transaction]
        public int UpdateCompanyDefaultLongShareSecurity(decimal securityId, bool isDefaultSecurity)
        {
            var companyExtended = context.BS__EMS_SECURITIES
               .Where(s => s.SECURITYID == securityId)
               .Select(s => s.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED)
               .FirstOrDefault();

            if (companyExtended == null)
            {
                return 0;
            }

            var lsFeature = this._featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyExtended.COMPANYID.ToInt());
            if (lsFeature == null || !lsFeature.Enabled)
            {
                return 0;
            }

            if (isDefaultSecurity)
            {
                companyExtended.DEFAULTLONGSHARESSECURITYID = securityId;
                return this.context.SaveChanges();
            }
            else if (companyExtended.DEFAULTLONGSHARESSECURITYID == securityId)
            {
                companyExtended.DEFAULTLONGSHARESSECURITYID = null;
                return this.context.SaveChanges();
            }
            return 0;
        }

        [Trace]
        private static Dictionary<string, string> GetPossibleMinPriceIncrement()
        {
            var data = new Dictionary<string, string>();
            data.Add("0.05", "0.05");
            data.Add("0.10", "0.10");
            data.Add("0.25", "0.25");
            return data;
        }

        [Obsolete]
        [Transaction]
        public int GetMaxPlanSharePrecision(int companyId)
        {
            var plans = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            return plans.Any() ? plans.Max(x => x.SHAREPRECISION).ToInt() : 0;
        }

        [Transaction]
        public bool IsPublicCompany(int companyId)
        {
            var ispublic = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.PUBLICLYTRADED).FirstOrDefault();
            return ispublic?.ToUpper() == "Y";
        }

        [Transaction]
        public bool IsExerciseAgreementTypeChanged(int companyId, string newExerciseAgreementType)
        {
            var currentExerciseAgreementType = context.EMS_COMPANY_EXTENDED.Where(x => x.COMPANYID == companyId).Select(x => x.EXERCISEAGREEMENTTYPE).FirstOrDefault();
            return currentExerciseAgreementType != newExerciseAgreementType;
        }

        [Trace]
        private bool IsCapTableAnalyticsCompany(int companyId)
        {
            var schemaValue = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_CAPS_CONTROL", "ON");
            if (!schemaValue.Equals("ON")) return false;
            var isCapTableAnalyticsCompany = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.CAPTABLEANALYTICSFLAG).FirstOrDefault();
            if (isCapTableAnalyticsCompany == "Y" && schemaValue == "ON")
            {
                return true;
            }
            return false;
        }

        [Transaction]
        public bool IsSeedCapitalEnabled(int companyId, bool hasSeedCapitalSetup)
        {
            var schemaValue = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_SEED_CAPITAL", "ON");
            if (schemaValue == "ON" && hasSeedCapitalSetup)
            {
                return true;
            }

            return false;
        }

        [Transaction]
        public async Task<UserProfileDTO> GetCompanyProfileInfoAsync(int companyId, int userId, CancellationToken token = default)
        {
            var isPrivateMarketSchemaPropEnabled = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET")
                .Equals("ON", StringComparison.OrdinalIgnoreCase);
            var isCapTableAnalyticsFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnableCapTableAnalytics);
            var isFasOrIrsfExpenseRewriteFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.FAS_IFRS_EXPENSE_REWRITE);
            var isForeignExchangeRateFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnableForeignExchangeRate);
            var isEsppTradeRestrictionsFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnablePreClearance);
            var isOnBoardingFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.Onboarding);
            var isPreClearanceFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.EnablePreClearance);
            var isPiuFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.ProfitInterestUnits);
            var isUtxFeatureEnabled = FeatureDal.IsCompanyFeatureEnabledSelector(FeatureCode.UniversalTransactionInterface);




            var result = await context.BS__EMS_COMPANIES.AsExpandable().AsNoTracking()
                .Where(c => c.COMPANYID == companyId)
                .Select(c => new UserProfileDTO
                {
                    BrokerPartner = context.PARTINT_ISSUERS
                        .Where(pi => pi.COMPANYID == c.COMPANYID && pi.PARTINT_PARTNER != null)
                        .Select(pi => new BrokerPartnerDTO
                            {
                                CompanyId = pi.PARTINT_PARTNER.COMPANYID,
                                CompanyName = pi.PARTINT_PARTNER.BS__EMS_COMPANY.COMPANYNAME
                            })
                        .FirstOrDefault(),
                    CapTableAnalyticsEnabled = isCapTableAnalyticsFeatureEnabled.Invoke(c),
                    CompanyCount = context.BS__EMS_COMPANY_ROLE_USERS
                        .Where(cru => cru.USERID == userId)
                        .Select(cru => cru.COMPANYID)
                        .Distinct()
                        .Count(),
                    EnableAuditUI = c.EMS_COMPANY_EXTENDED.ENABLEAUDITUI == "N",
                    EnableStatisticalVolatality = context.EMS_COMPANY_EXTENDED
                        .Where(ce => ce.COMPANYID == c.COMPANYID)
                        .Select(ce => ce.HIDESTATISTICALVOLATILITY)
                        .FirstOrDefault() == "N",
                    EsppTradeRestrictionsEnabled = isEsppTradeRestrictionsFeatureEnabled.Invoke(c),
                    ExerciseAgreementType = c.EMS_COMPANY_EXTENDED.EXERCISEAGREEMENTTYPE,
                    FasOrIrsfExpenseRewrite = isFasOrIrsfExpenseRewriteFeatureEnabled.Invoke(c),
                    ForeignExchangeRateEnabled = isForeignExchangeRateFeatureEnabled.Invoke(c),
                    OnBoardingEnabled = isOnBoardingFeatureEnabled.Invoke(c),
                    PreClearanceEnabled = isPreClearanceFeatureEnabled.Invoke(c),
                    SetFMVWithDBJob = c.SETFMVWITHDBJOB == "Y",
                    ShowPIU = isPiuFeatureEnabled.Invoke(c) && isPrivateMarketSchemaPropEnabled,
                    UtxEnabled = isUtxFeatureEnabled.Invoke(c)
                })
                .FirstOrDefaultAsync(token);

            return result;
        }

        [Transaction]
        public int GetAccessCount(int userId)
        {
            var count = context.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId).Select(x => x.COMPANYID).Distinct().Count();
            return count;
        }

        [Obsolete]
        [Transaction]
        public bool IsAuditUIEnabled(int companyId)
        {
            var enableAuditUI = context.EMS_COMPANY_EXTENDED.Where(x => x.COMPANYID == companyId).Select(x => x.ENABLEAUDITUI).FirstOrDefault();
            return enableAuditUI?.ToUpper() == "Y";
        }

        [Obsolete]
        [Transaction]
        public bool EnabledStatisticalVolatality(int companyId)
        {
            return context.EMS_COMPANY_EXTENDED.Where(x => x.COMPANYID == companyId)
                .Select(x => x.HIDESTATISTICALVOLATILITY).FirstOrDefault()?.ToUpper() == "N";
        }

        [Transaction]
        public bool IsPIUEnabled(int companyId)
        {
            var showPiu = _featureRepository.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId);
            var checkSchemaProperty = _schemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_PRIVATE_MARKET");
            return showPiu.Enabled && checkSchemaProperty?.ToUpper() == "ON";
        }

        [Transaction]
        public bool IsSetFMVWithDBJobEnabled(int companyid)
        {
            return context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyid)
                .Select(x => x.SETFMVWITHDBJOB).FirstOrDefault()?.ToUpper() == "Y";
        }

        [Transaction]
        public bool IsForeignExchangeRateEnable(int companyId)
        {
            var foreignExchangeRateFeature = _featureRepository.IsFeatureEnabled(FeatureCode.EnableForeignExchangeRate, companyId);
            return foreignExchangeRateFeature.Enabled;
        }

        [Obsolete]
        [Transaction]
        public bool IsEsppTradeRestrictionsEnabled(int companyId)
        {
            var feature = _featureRepository.IsFeatureEnabled(FeatureCode.EnableEsppTradeRestrictions, companyId);
            return feature.Enabled;
        }

        [Obsolete]
        [Transaction]
        public bool IsPreClearanceEnabled(int companyId)
        {
            var preClearanceFeature = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId);
            return preClearanceFeature.Enabled;
        }

        [Transaction]
        public bool IsCapTableAnalyticsEnabled(int companyId)
        {
            var feature = _featureRepository.IsFeatureEnabled(FeatureCode.EnableCapTableAnalytics, companyId);
            return feature.Enabled;
        }

        [Transaction]
        public BrokerPartner GetBrokerPartnerByCompanyId(int companyId)
        {
            return context.PARTINT_ISSUERS
                .Include(o => o.PARTINT_PARTNER)
                .Include(o => o.PARTINT_PARTNER.BS__EMS_COMPANY)
                .Where(o => o.COMPANYID == companyId)
                .Select(o => (o != null && o.PARTINT_PARTNER != null)
                    ? new BrokerPartner
                    {
                        CompanyId = o.PARTINT_PARTNER.COMPANYID,
                        CompanyName = o.PARTINT_PARTNER.BS__EMS_COMPANY.COMPANYNAME
                    } : null).FirstOrDefault();
        }

        [Obsolete]
        [Transaction]
        public string GetExerciseAgreementType(int companyId)
        {
            return context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == companyId)?.EXERCISEAGREEMENTTYPE;
        }

        /// <summary>
        /// Updates company extended and broker settings for the specified company.
        /// </summary>
        /// <param name="company">An instance of the <see cref="Company"/> business object containing data to update the
        /// database with.</param>
        /// <param name="userId">An <see cref="int"/> value representing the ID of the user that initiated the request.</param>
        /// <param name="roleId">An <see cref="int"/> value representing the ID of the role of the user who initiated the request.</param>
        /// <returns>An <see cref="ISaveResult"/> instance representing the result of the update operation.</returns>
        /// <remarks>This method should be called for updating company settings/properties accessible to the Advisor role only.</remarks>
        [Transaction]
        public ISaveResult UpdateCompanyAndBrokerSettings(Company company, int userId, int roleId)
        {
            if (roleId != (int)RoleEnum.NewAdvisor)
            {
                var result = new SaveResult();
                var message = $"Role ID '{roleId}' is not authorized to update advisor related " +
                              $"company and broker settings; user ID '{userId}', company ID '{company.Id}";
                Log.Error("Role ID {RoleId} is not authorized to update advisor related company and broker settings; user ID {UserId}, company ID {CompanyId}", roleId, userId, company.Id);
                result.Errors.Add(message);
                return result;
            }

            /* Update company broker settigns */
            ISaveResult brokerSettingsSaveResult = new SaveResult();

            try
            {
                //should have access to only one company broker which is self
                if (company.CompanyBrokers.Count == 1)
                {
                    brokerSettingsSaveResult = UpdateCompanyBrokerSetting(company.CompanyBrokers.First(), userId);
                }
            }
            catch (Exception ex)
            {
                brokerSettingsSaveResult.Errors.Add("Database error during broker settings update operation");
                Log.Error(ex, "Error updating company broker settings for company '{CompanyId}', user '{UserId}' and role '{RoleId}'", company.Id, userId, roleId);
            }

            /* Update misc company extended settings */
            var companyExtendedSaveResult = new SaveResult();

            try
            {
                var entity = context.EMS_COMPANY_EXTENDED.FirstOrDefault(ce => ce.COMPANYID == company.Id);

                if (entity == null)
                {
                    companyExtendedSaveResult.Warnings.Add($"No EMS_COMPANY_EXTEND record found for company ID '{company.Id}'");
                    return CombineSaveResults(brokerSettingsSaveResult, companyExtendedSaveResult);
                }

                entity.PPT_PRT_SHOWLONGSHARES = company.ParticipantPortalConfiguration.PortfolioPageSettings.ShowLongShares ? "Y" : "N";

                companyExtendedSaveResult.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                companyExtendedSaveResult.Errors.Add("Database error during company extended settings update operation");
                Log.Error(ex, "Error updating company extended settings for company ID '{CompanyId}', user '{UserId}' and role '{RoleId}'", company.Id, userId, roleId);
            }

            return CombineSaveResults(brokerSettingsSaveResult, companyExtendedSaveResult);
        }

        [Transaction]
        public string GetTickerSymbol(int companyId)
        {
            var lkp = this.GetTickerSymbols(companyId);
            return lkp.TryGetValue(companyId, out string tickerSymbol) ? tickerSymbol : null;
        }

        [Transaction]
        public IDictionary<decimal, string> GetTickerSymbols(params decimal[] companyId)
        {
            return context.BS__EMS_COMPANIES
                .Where(c => companyId.Contains(c.COMPANYID))
                .ToDictionary(c => c.COMPANYID, c => c.TICKERSYMBOL);
        }

        [Obsolete]
        [Transaction]
        public bool IsUtxEnabled(int companyId)
        {
            return _featureRepository.IsFeatureEnabled(FeatureCode.UniversalTransactionInterface, companyId).Enabled;
        }

        [Transaction]
        public bool IsCompanyCurrency(int companyId, string isoCurrencySymbol)
        {
            return context.BS__EMS_COMPANIES.Any(
                    x => x.COMPANYID == companyId
                    && x.EMS_COMPANY_CURRENCIES.Any(c => c.ISOCURRENCYSYMBOL == isoCurrencySymbol));
        }

        [Transaction]
        public bool IsMulticurrencyEnabled(int companyId)
        {
            return _featureRepository.IsMulticurrencyEnabled(companyId);
        }

        [Trace]
        private decimal GetBrokerTierIncrementCounter(string commissionBasis)
        {
            //setup translator
            ExerciseEnumTranslator translator = new ExerciseEnumTranslator();

            //DEVNOTE: Logic translated from pkg_ems_broker.get_broker_tier_incr_counter into diablo
            //For percentage
            decimal incrCounter = (decimal)0.01;
            string commissionBasisPerShareString = translator.TranslateCommissionBasis(CommissionBasis.PerShare);
            if (commissionBasis == commissionBasisPerShareString)
            {
                //for shares
                return 1;
            }
            return incrCounter;
        }

        [Trace]
        private SaveResult PersistCompany(Company company, int userId, int roleId, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_COMPANY entity;
                string oldClientCompanyId = null;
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
                    entity.ALLOWMULTICURRENCY = "N";
                    entity.DISPLAYBROKERACCOUNT = company.DisplayBrokerAccountNumberOnReports ? "Y" : "N";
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
                    oldClientCompanyId = entity.CLIENTCOMPANYID;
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
                entity.SHOWPARAMETERSONREPORTS = company.ShowParametersOnReports ? "Y" : "N";
                // fix settings
                entity.PARTICIPANTTAXLOCATIONCODE = ParticipantTaxLocationTranslator.TranslateTaxLocation(company.FixSettings.ParticipantTaxLocation);
                //entity.TICKERSYMBOL = company.FixSettings.FixTickerSymbol.HasValue ? FixTickerSymbolTranslator.TranslateFixTickerSymbol(company.FixSettings.FixTickerSymbol.Value) : null;
                entity.TICKERSYMBOL = company.FixSettings.FixTickerSymbol;
                //entity.TREASSTOCKACCTMETHOD = TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(company.AccountingInfo.TreasuryStockAcctMethod);

                // exercise transaction info
                if (company.FixExerciseSettings.CompanyTransAttestationDate == null && company.FixExerciseSettings.CompanyAttestation == true)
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

                if (company.CurrencySettings != null && (createNew || IsForeignExchangeRateEnable(company.Id)))
                {
                    entity.ALLOWMULTICURRENCY = company.CurrencySettings.AllowMultiCurrency ? "Y" : "N";
                    entity.EXCHANGERATEBASIS = company.CurrencySettings.ExchangeRateBasis;

                    var existingCurrencies = new List<string>();
                    if (entity.EMS_COMPANY_CURRENCIES != null)
                    {
                        // Remove deselected currencies
                        context.EMS_COMPANY_CURRENCIES.RemoveRange(
                            entity.EMS_COMPANY_CURRENCIES.Where(
                                x => !company.CurrencySettings.Currencies.Any(
                                    c => c.IsoSymbol == x.ISOCURRENCYSYMBOL)));

                        existingCurrencies = entity.EMS_COMPANY_CURRENCIES.Select(x => x.ISOCURRENCYSYMBOL).ToList();
                    }

                    // Add newly selected currencies
                    var newCurrencies = company.CurrencySettings.Currencies
                        .Where(x => !existingCurrencies.Contains(x.IsoSymbol))
                        .Select(x => new EMS_COMPANY_CURRENCY()
                        {
                            ISOCURRENCYSYMBOL = x.IsoSymbol,
                            LASTMODROLEID = roleId,
                            LASTMODUSERID = userId,
                        })
                        .ToList();
                    entity.EMS_COMPANY_CURRENCIES.AddRange(newCurrencies);
                }

                if (EntityAddedOrHasChanges(entity))
                {
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODROLEID = roleId;
                }
                // must save here before saving the contact to create the id for the FK
                result.RecordsChanged += context.SaveChanges();

                decimal newContactId = 0;
                UpdateContact(company.Id, company.PrimaryContactInfo, userId, createNew, out newContactId);
                if (newContactId != 0)
                {
                    entity.PRIMARYCONTACTID = newContactId;
                }
                if (EntityAddedOrHasChanges(entity))
                {
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODROLEID = roleId;
                }
                result.RecordsChanged += context.SaveChanges();

                UpdateCompanyExtended(company, userId, createNew);
                UpdateDateFormat(company, userId, createNew);
                UpdateCurrency(company, userId);
                UpdateFtpProfile(company, createNew);
                UpdateParticipantPortalMessage(company, userId, createNew);
                UpdateUserDefinedLabels(company, createNew);
                //UpdateBoxApiKey(company);
                UpdateBrokerList(company, userId);


                try
                {
                    // saves for methods called, those with lastmoddatetime updated in method
                    result.RecordsChanged += context.SaveChanges();

                    UpdateServUAccount(oldClientCompanyId, company, entity.OVERRIDEEXPIREFTPPASSWORD == "Y");

                    trans.Commit();
                    result.CreatedIds.Add(entity.COMPANYID.ToInt());
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save company");
                    result.Errors.Add("Database error during save operation");

                    trans.Rollback();
                }
            }
            return result;
        }

        [Transaction]
        public bool IsFeatureEnabled(FeatureCode featureCode, int companyId)
        {
            return _featureRepository.IsFeatureEnabled(featureCode, companyId).Enabled;
        }

        #region private custom methods

        [Trace]
        private static ISaveResult CombineSaveResults(ISaveResult one, ISaveResult two)
        {
            if (one == null && two == null)
            {
                return new SaveResult();
            }

            if (one == null)
            {
                return two;
            }

            if (two == null)
            {
                return one;
            }

            var result = new SaveResult();

            result.CreatedIds.AddRange(one.CreatedIds.Concat(two.CreatedIds));
            result.Errors.AddRange(one.Errors.Concat(two.Errors));
            result.Messages.AddRange(one.Messages.Concat(two.Messages));
            result.RecordsChanged = one.RecordsChanged + two.RecordsChanged;
            result.Warnings.AddRange(one.Warnings.Concat(two.Warnings));

            return result;
        }

        [Trace]
        private SaveResult UpdateCompanyBrokerSetting(CompanyBrokerSettings companyBrokerSettings, int userId)
        {
            var commissionBasisPerShareString = new ExerciseEnumTranslator().TranslateCommissionBasis(CommissionBasis.PerShare);
            var result = new SaveResult();

            //TODO(Dheeraj): Add validations
            if (companyBrokerSettings.CompanyBrokerTierSchedules.Any())
            {
                decimal previousTierUbound = 0;
                foreach (CompanyBrokerTierSchedule tier in companyBrokerSettings.CompanyBrokerTierSchedules)
                {
                    if (companyBrokerSettings.CommissionBasis == commissionBasisPerShareString && !(tier.TierLBound % 1 == 0) ||
                        !(tier.TierUBound % 1 == 0))
                    {
                        result.Errors.Add(
                            "Please correct the tier range. Range values should be whole numbers only for shared based tiers.");
                    }

                    if (tier.Cost == null)
                    {
                        result.Errors.Add("Cost Cannot be empty");
                    }

                    if (tier.TierLBound < 0 || tier.TierUBound <= 0 || tier.Cost <= 0)
                    {
                        result.Errors.Add("Tier ranges or the tier amount cannot be zero or a negative number.");
                    }

                    if (!(tier.TierLBound < tier.TierUBound))
                    {
                        result.Errors.Add("Tier Upper bound should be greater than lower bound.");
                    }

                    if (tier.TierLBound != previousTierUbound + GetBrokerTierIncrementCounter(companyBrokerSettings.CommissionBasis))
                    {
                        result.Errors.Add("Tier ranges are invalid. They should be sequential.");
                        if (companyBrokerSettings.CommissionBasis == commissionBasisPerShareString)
                        {
                            result.Errors.Add("Tiers are share based so the tier incrementer should be 1.");
                        }
                        else
                        {
                            result.Errors.Add("Tiers are currency based so the tier incrementer should be 0.01.");
                        }
                    }
                    previousTierUbound = tier.TierUBound;
                }
                if (result.Errors.Count > 0)
                {
                    return result;
                }
            }

            var commissionTierTypeString = new TierScheduleTypeEnumTranslator().TranslateTierScheduleType(TierScheduleType.Commission);
            var tierScheduleType = context.EMS_TIER_SCHEDULE_TYPES.FirstOrDefault(t => t.TIERTYPECODE == commissionTierTypeString);
            var tierTypeId = tierScheduleType?.TIERTYPEID.ToInt() ?? 0;

            using (var trans = context.Database.BeginTransaction())
            {
                EMS_COMPANY_BROKER entity = context.EMS_COMPANY_BROKERS
                    .FirstOrDefault(x => x.BROKERID == companyBrokerSettings.BrokerId &&
                                         x.COMPANYID == companyBrokerSettings.CompanyId);

                if (entity == null)
                {
                    Log.Error("No company Broker Found for companyId: {CompanyId}, brokerId: {BrokerId}", companyBrokerSettings.CompanyId, companyBrokerSettings.BrokerId);
                    throw new Exception();
                }

                entity.COMMISSIONBASIS = string.IsNullOrEmpty(companyBrokerSettings.CommissionBasis)
                    ? "A"
                    : companyBrokerSettings.CommissionBasis;

                entity.MINIMUMCOMMISSIONAMOUNT = companyBrokerSettings.MinimumCommissionAmount;
                entity.MAXIMUMCOMMISSIONAMOUNT = companyBrokerSettings.MaximumCommissionAmount;
                entity.PRORATECOMMISSIONONPARTIALFILL = (companyBrokerSettings.ProrateCommissionOnPartialFill == false) ? "N" : "Y";

                entity.MAXVALUEFIXTRANSACTION = companyBrokerSettings.MaxValueFixTransaction;
                entity.SHAREORDOLLARAMOUNTCODE = companyBrokerSettings.ShareOrDollarAmountCode;
                entity.DWACREQUESTTIMING = companyBrokerSettings.DWACRequestTiming.ToString();
                entity.DWACNUMBER = companyBrokerSettings.DWACNumber.ToString();
                entity.DWACELIGIBLEFLAG = companyBrokerSettings.DWACEligible ? "Y" : "N";
                entity.MINIMUMCOMMISSIONAMOUNT = companyBrokerSettings.MinimumCommissionAmount;
                entity.MAXIMUMCOMMISSIONAMOUNT = companyBrokerSettings.MaximumCommissionAmount;
                entity.SECFEEFLAG = companyBrokerSettings.CalculateSECSection31Fee ? "Y" : "N";
                entity.GTCLIMITORDERSUPPORTEDFLAG = companyBrokerSettings.GTCLimitOrderSupported ? "Y" : "N";
                entity.GTCDAYSUNTILEXPIRE = companyBrokerSettings.GTCDaysToExpire;
                entity.GTCMONTHSUNTILEXPIRE = companyBrokerSettings.GTCMonthsToExpire;
                entity.DAYLIMITORDERSUPPORTEDFLAG = companyBrokerSettings.DayLimitOrdersSupported ? "Y" : "N";
                entity.STOPFIXEXPIRELIMITCANCELORDMSG = companyBrokerSettings.StopFixExpireLimitCancelOrdMsg ? "Y" : "N";
                entity.SUPPORTMINPRICEINCREMENTFLAG = companyBrokerSettings.SupportMinPriceIncrementFlag ? "Y" : "N";
                entity.MINPRICEINCREMENT = companyBrokerSettings.MinPriceIncrement;
                entity.MINPRICEINCREMENTERRORMSG = companyBrokerSettings.MinPriceIncrementErrorMsg;
                entity.FACILITATIONACCOUNTNBR = string.IsNullOrWhiteSpace(companyBrokerSettings.FacilitationAccountNbr) ?
                    null :
                    Convert.FromBase64String(companyBrokerSettings.FacilitationAccountNbr + new string('+', 4 - companyBrokerSettings.FacilitationAccountNbr.Length % 4));
                entity.SUPPORTFIXSELLALLFLAG = companyBrokerSettings.SupportFixSellAll ? "Y" : "N";
                entity.CHGMARGININTERESTSALEFLAG = companyBrokerSettings.ChargeForSameDaySale ? "Y" : "N";
                entity.CHGMARGININTERESTNONSALEFLAG = companyBrokerSettings.ChgMarginInterestNonSale ? "Y" : "N";
                entity.STCBUFFERAMOUNT = companyBrokerSettings.StcBufferAmount;
                entity.REQUIRESAMEPAYMENTMETHOD = companyBrokerSettings.RequireSamePaymentMethod ? "Y" : "N";

                var brokercompanyfeeEntity = context.EMS_COMPANY_BROKER_FEES.Where(t => t.COMPANYBROKERID == entity.COMPANYBROKERID).ToList();
                if (brokercompanyfeeEntity != null)
                {
                    foreach (var record in brokercompanyfeeEntity)
                    {
                        foreach (var brokerfee in companyBrokerSettings.BrokerFees)
                        {
                            if (record.BROKERFEEID == brokerfee.BrokerFeeId)
                            {
                                record.FEEAMOUNT = brokerfee.FeeAmount;
                                record.CHARGEPARTICIPANTFLAG = brokerfee.ChargeParticipant ? "Y" : "N";
                                record.APPLIESTONONSDSORDER = brokerfee.AppliesToNonSameDaySale ? "Y" : "N";
                                record.APPLIESTOSDSORDER = brokerfee.AppliesToSameDaySale ? "Y" : "N";
                                record.LASTMODDATETIME = DateTime.Now;
                                record.LASTMODUSERID = userId;
                            };
                        }
                    }
                }
                else if (brokercompanyfeeEntity == null && companyBrokerSettings.BrokerFees.Any())
                {
                    var key = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_COBRKR_FEES_ID.NEXTVAL FROM DUAL").First();
                    foreach (var brokerFee in companyBrokerSettings.BrokerFees)
                    {
                        var brokerFeeEntity = new EMS_COMPANY_BROKER_FEE()
                        {
                            COMPANYBROKERFEEID = key,
                            COMPANYBROKERID = entity.COMPANYBROKERID,
                            BROKERFEEID = brokerFee.BrokerFeeId,
                            FEEAMOUNT = brokerFee.FeeAmount,
                            CHARGEPARTICIPANTFLAG = brokerFee.ChargeParticipant ? "Y" : "N",
                            APPLIESTONONSDSORDER = brokerFee.AppliesToNonSameDaySale ? "Y" : "N",
                            APPLIESTOSDSORDER = brokerFee.AppliesToSameDaySale ? "Y" : "N",
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = userId
                        };
                        context.EMS_COMPANY_BROKER_FEES.Add(brokerFeeEntity);
                    }
                }
                var existingTier = context.EMS_COMPANY_BROKER_TIERS.FirstOrDefault(t => t.COMPANYBROKERID == entity.COMPANYBROKERID);

                //Remove all tiers first
                if (existingTier != null)
                {
                    var existingTierSchedules = context.EMS_TIER_SCHEDULES.Where(t => t.TIERSCHEDULEID == existingTier.TIERSCHEDULEID);
                    context.EMS_TIER_SCHEDULES.RemoveRange(existingTierSchedules);

                    foreach (var tierSchedule in companyBrokerSettings.CompanyBrokerTierSchedules)
                    {
                        var EmsTierScheduleEntity = new EMS_TIER_SCHEDULE()
                        {
                            TIERSCHEDULEID = existingTier.TIERSCHEDULEID,
                            TIERLBOUND = tierSchedule.TierLBound,
                            COST = tierSchedule.Cost,
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = DateTime.Now
                        };
                        context.EMS_TIER_SCHEDULES.Add(EmsTierScheduleEntity);
                    }

                    if (companyBrokerSettings.CompanyBrokerTierSchedules.Any())
                    {
                        var EmsTierScheduleLastEntity = new EMS_TIER_SCHEDULE()
                        {
                            TIERSCHEDULEID = existingTier.TIERSCHEDULEID,
                            TIERLBOUND = companyBrokerSettings.CompanyBrokerTierSchedules.Last().TierUBound,
                            COST = null,
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = DateTime.Now
                        };
                        context.EMS_TIER_SCHEDULES.Add(EmsTierScheduleLastEntity);
                    }

                    if (EntityAddedOrHasChanges(existingTier))
                    {
                        entity.LASTMODDATETIME = DateTime.Now;
                        entity.LASTMODUSERID = userId;
                    }
                }
                else if (existingTier == null && companyBrokerSettings.CompanyBrokerTierSchedules.Any())
                {
                    var key = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_TIER_SCHEDULE.NEXTVAL FROM DUAL").First();
                    var companyBrokerTierEntity = new EMS_COMPANY_BROKER_TIER()
                    {
                        TIERSCHEDULEID = key,
                        COMPANYBROKERID = entity.COMPANYBROKERID,
                        TIERTYPEID = tierTypeId,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.EMS_COMPANY_BROKER_TIERS.Add(companyBrokerTierEntity);

                    foreach (var tierSchedule in companyBrokerSettings.CompanyBrokerTierSchedules)
                    {
                        var EmsTierScheduleEntity = new EMS_TIER_SCHEDULE()
                        {
                            TIERSCHEDULEID = key,
                            TIERLBOUND = tierSchedule.TierLBound,
                            COST = tierSchedule.Cost,
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = DateTime.Now
                        };
                        context.EMS_TIER_SCHEDULES.Add(EmsTierScheduleEntity);
                    }
                }
                this.UpdateLimitOrder(entity.COMPANYBROKERID, companyBrokerSettings);
                try
                {
                    // saves for methods called, those with lastmoddatetime updated in method
                    context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.Add(entity.COMPANYID.ToInt());
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save company");
                    result.Errors.Add("Database error during save operation");

                    trans.Rollback();
                }
            }
            return result;
        }

        #region company options methods

        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
        private Dictionary<string, string> GetFixTickers(int companyId)
        {
            var obj = (from c in context.BS__EMS_COMPANIES
                       where c.COMPANYID == companyId
                       select new { TickerSymbol = c.TICKERSYMBOL }).Distinct()
                .Concat(from s in context.BS__EMS_SECURITIES
                        where s.COMPANYID == companyId
                        && !string.IsNullOrEmpty(s.TICKERSYMBOL)
                        select new { TickerSymbol = s.TICKERSYMBOL })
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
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
        [Trace]
        private Dictionary<string, string> GetCurrencies(int companyId)
        {
            var data = (from co in context.BS__LOOKUP_VALUES
                        join curr in context.BS__LOOKUP_VALUES
                            on new { cid = co.COMPANYID, val = co.VALUE } equals new { cid = curr.COMPANYID, val = curr.VALUE }
                        where co.COMPANYID == companyId
                              && curr.LOOKUPCATEGORYID == 21 // 21 = CountryCurrency
                              && co.LOOKUPCATEGORYID == 6 // 6 = Country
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
                Value = $"{x.CurrencyDescription.Substring(2, 3)} ({x.CurrencyDescription.Substring(0, 1)}) - {x.Description} {x.CurrencyDescription.Substring(6)} "
            });

            var dict = currencies.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));
            dict.Add("USA", "USD ($) - United States Dollar");

            return dict;
        }

        [Trace]
        public IDictionary<string, string> GetCurrencySymbols(int companyId)
        {
            var query = context.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId)
                .Where(x => x.LOOKUPCATEGORYID == 21) // 21 = CountryCurrency
                .Where(x => x.DESCRIPTION != null)
                .Where(x => x.VALUE != "USA")
                .Select(x => new { x.VALUE, x.DESCRIPTION })
                .OrderBy(x => x.VALUE)
                .Distinct();

            var entities = query.AsEnumerable();

            var result = entities.ToSafeDictionary(x => x.VALUE, x =>
            {
                var currencyData = x.DESCRIPTION.Split('|');
                return currencyData.Length > 1 ? currencyData[1] : null;
            }, x => x.VALUE?.Length == 3);

            result.Add("USA", "USD");
            result = result.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);

            return result;
        }

        [Transaction]
        public ISet<string> GetCurrencySymbolsInUse(int companyId)
        {
            var companyQuery = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId);
            var securitiesQuery = companyQuery.SelectMany(x => x.BS__EMS_SECURITIES);

            var securityCurrencyQuery = securitiesQuery.Select(x => x.STOCKEXCHANGECURRENCY);
            var planCurrencyQuery = securitiesQuery.SelectMany(x => x.BS__EMS_STOCK_OPTION_PLAN).Select(x => x.PLANCURRENCY);
            var grantCurrenciesQuery = companyQuery.SelectMany(x => x.BS__EMS_OPTION_GRANT.Select(g => g.GRANTPRICEINPUTCURRENCY));

            var currencyQuery = securityCurrencyQuery
                .Union(planCurrencyQuery)
                .Union(grantCurrenciesQuery)
                .Where(x => x != null)
                .Distinct();

            var result = new HashSet<string>(currencyQuery);

            return result;
        }

        [Transaction]
        public string CanDeselectMultiCurrency(int companyId, string isoSymbol = "")
        {
            var errorMessage = string.Empty;
            var companyQuery = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId);
            var securitiesQuery = companyQuery.SelectMany(x => x.BS__EMS_SECURITIES);

            var securityCurrencyQuery = securitiesQuery.Select(x => new { IsoSymbol = x.STOCKEXCHANGECURRENCY, Name = x.SECURITYNAME ?? x.TICKERSYMBOL, OtherName = x.SERIES, Type = "Security" });
            var planCurrencyQuery = securitiesQuery.SelectMany(x => x.BS__EMS_STOCK_OPTION_PLAN).Select(x => new { IsoSymbol = x.PLANCURRENCY, Name = x.STOCKOPTIONPLANNAME, OtherName = "", Type = "Plan" });
            var grantCurrenciesQuery = companyQuery.SelectMany(x => x.BS__EMS_OPTION_GRANT.Select(g => new { IsoSymbol = g.GRANTPRICEINPUTCURRENCY, Name = g.GRANTNUMBER, OtherName = g.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME, Type = "Grant" }));
            if (string.IsNullOrWhiteSpace(isoSymbol))
            {
                var countryCode = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 24).Max(lv => lv.VALUE);
                if (!string.IsNullOrWhiteSpace(countryCode))
                {
                    GetCurrencySymbols(companyId).TryGetValue(countryCode.ToUpperInvariant(), out isoSymbol);
                }
                
            }
            var currencyQuery = securityCurrencyQuery
                .Union(planCurrencyQuery)
                .Union(grantCurrenciesQuery)
                .Where(x => x.IsoSymbol != null && x.IsoSymbol != isoSymbol);
            var item = currencyQuery.FirstOrDefault();
            if (item != null)
            {
                if (item.Type == "Security")
                {
                    var otherName = string.IsNullOrEmpty(item.OtherName) ? "" : " - " + item.OtherName;
                    errorMessage = $"Currency cannot be removed as there is {item.Type} ({item.Name}{otherName}) with currency({item.IsoSymbol}).";
                }
                else if (item.Type == "Grant")
                {
                    errorMessage = $"Currency cannot be removed as there is {item.Type} with Grant Number({item.Name}) and Plan({item.OtherName}) with currency({item.IsoSymbol}).";
                }
                else
                {
                    errorMessage = $"Currency cannot be removed as there is {item.Type} ({item.Name}) with currency({item.IsoSymbol}).";
                }
            }
            return errorMessage;

        }

        [Trace]
        private IList<CurrencyInfo> GetCurrencyInfos(int companyId, IEnumerable<string> isoCurrenySymbols = null)
        {
            var data = (from co in context.BS__LOOKUP_VALUES
                        join curr in context.BS__LOOKUP_VALUES
                            on new { cid = co.COMPANYID, val = co.VALUE } equals new { cid = curr.COMPANYID, val = curr.VALUE }
                        where co.COMPANYID == companyId
                              && curr.LOOKUPCATEGORYID == 21 // 21 = CountryCurrency
                              && co.LOOKUPCATEGORYID == 6 // 6 = Country
                              && curr.DESCRIPTION != null
                        orderby co.DESCRIPTION
                        select new
                        {
                            Value = co.VALUE,
                            Description = co.DESCRIPTION,
                            CurrencyDescription = curr.DESCRIPTION
                        }).AsEnumerable().Distinct();

            if (isoCurrenySymbols != null && isoCurrenySymbols.Any())
            {
                data = data.Where(x => isoCurrenySymbols.Contains(x.CurrencyDescription.Split('|')[1]));
            }

            // Getting all duplicate iso currency code. Eg: EUR
            var duplicateISOCurrencyCodes = data.GroupBy(x => x.CurrencyDescription.Split('|')[1]).Where(x => x.Count() > 1).Distinct().Select(x => x.Key).ToArray();

            // Remove all duplicate ISO Currency code and get currency info. it will create multiple entries. We will add it at the end.
            var currencies = data.Where(x => !duplicateISOCurrencyCodes.Contains(x.CurrencyDescription.Split('|')[1]))
                .Select(x => new CurrencyInfo
                {
                    IsoSymbol = x.CurrencyDescription.Split('|')[1],
                    Symbol = x.CurrencyDescription.Split('|')[0],
                    EnglishName = x.Description + " " + x.CurrencyDescription.Split('|')[2]
                }).ToList();

            // Adding distinct duplicate ISO currency code back.
            foreach (var item in duplicateISOCurrencyCodes)
            {
                var desc = data.Where(x => x.CurrencyDescription.Split('|')[1] == item).Select(x => x.CurrencyDescription).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(desc))
                {
                    currencies.Add(new CurrencyInfo
                    {
                        IsoSymbol = desc.Split('|')[1],
                        Symbol = desc.Split('|')[0],
                        EnglishName = desc.Split('|')[2]
                    });
                }
            }
            return currencies.OrderBy(x => x.IsoSymbol).ToList();
        }


        /// <summary>
        /// Returns a dictionary with all available brokers for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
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
                        && (c.COMPANYTYPEID == 13 && ci.COMPANYTYPEID == 5 || c.COMPANYTYPEID == 11 && ci.COMPANYTYPEID != 5)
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
        [Trace]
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
        [Trace]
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
        /// <param name="userId"></param>
        [Trace]
        private void UpdateBrokerList(Company company, int userId)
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
                        var ex = new Exception("No company extended for company: " + company.Id);
                        Log.Error(ex, "No company extended for company");
                        throw ex;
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
                entity.PRORATECOMMISSIONONPARTIALFILL = cb.ProrateCommissionOnPartialFill ? "Y" : "N";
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
                entity.SUPPORTMINPRICEINCREMENTFLAG = cb.SupportMinPriceIncrementFlag ? "Y" : "N";
                entity.STOPFIXEXPIRELIMITCANCELORDMSG = cb.StopFixExpireLimitCancelOrdMsg ? "Y" : "N";
                entity.FACILITATIONACCOUNTNBR = string.IsNullOrWhiteSpace(cb.FacilitationAccountNbr) ?
                    null : Convert.FromBase64String(cb.FacilitationAccountNbr + new string('+', 4 - cb.FacilitationAccountNbr.Length % 4));
                entity.MINPRICEINCREMENT = cb.MinPriceIncrement;
                entity.MINPRICEINCREMENTERRORMSG = cb.MinPriceIncrementErrorMsg;
                entity.STCBUFFERAMOUNT = cb.StcBufferAmount;
                entity.REQUIRESAMEPAYMENTMETHOD = cb.RequireSamePaymentMethod ? "Y" : "N";

                UpdateBrokerRelations(entity.COMPANYBROKERID, cb, userId);
                //UpdateLimitOrder(entity.COMPANYBROKERID, cb);
                if (EntityAddedOrHasChanges(entity))
                {
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                }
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
        [Trace]
        private void UpdateLimitOrder(decimal companyBrokerId, CompanyBrokerSettings companyBroker)
        {
            EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD entity =
                context.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.FirstOrDefault(x => x.COMPANYBROKERID == companyBrokerId);
            if (companyBroker.LimitPriceChange.ContainsKey(true) && entity == null)
            {
                entity = new EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD();
                entity.LIMITORDERCHANGETYPEID = 1;
                entity.COMPANYBROKERID = companyBrokerId;
                context.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.Add(entity);
            }
            else if (companyBroker.LimitPriceChange.ContainsKey(false) && entity != null)
            {
                context.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.Remove(entity);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="companyBrokerId"></param>
        /// <param name="companyBroker"></param>
        /// <param name="userId"></param>
        [Trace]
        private void UpdateBrokerRelations(decimal companyBrokerId, CompanyBrokerSettings companyBroker, int userId)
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

            if (EntityAddedOrHasChanges(sect16))
            {
                sect16.LASTMODDATETIME = DateTime.Now;
                sect16.LASTMODUSERID = userId;
            }
            if (EntityAddedOrHasChanges(nonSect16))
            {
                nonSect16.LASTMODDATETIME = DateTime.Now;
                nonSect16.LASTMODUSERID = userId;
            }
        }

        /// <summary>
        /// Updates currency for company
        /// </summary>
        /// <param name="company"></param>
        /// <param name="userId"></param>
        [Trace]
        private void UpdateCurrency(Company company, int userId)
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
                if (EntityAddedOrHasChanges(entity))
                {
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                }
            }
            return;
        }

        /// <summary>
        /// creates or updates lookup value table for date format for specified company
        /// </summary>
        /// <param name="company"></param>
        /// <param name="userId"></param>
        /// <param name="createNew"></param>
        [Trace]
        private void UpdateDateFormat(Company company, int userId, bool createNew)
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
            if (EntityAddedOrHasChanges(entity))
            {
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
            }
        }

        /// <summary>
        /// Creates or updates Participant portal message for the current company
        /// </summary>
        /// <param name="company"></param>
        /// <param name="userId"></param>
        /// <param name="createNew"></param>
        [Trace]
        private void UpdateParticipantPortalMessage(Company company, int userId, bool createNew)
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
                if (EntityAddedOrHasChanges(entity))
                {
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                }
            }
        }

        /// <summary>
        /// Creates or updates Grant/Participant user defined labels
        /// </summary>
        /// <param name="company"></param>
        /// <param name="createNew"></param>
        [Trace]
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
        [Trace]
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
        [Trace]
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
        /// Creates or Updates Serv-U account for the company
        /// </summary>
        [Trace]
        private void UpdateServUAccount(string oldClientCompanyId, Company company, bool passwordNeverExpires)
        {
            var passwordHash = HashPasswordForServU(company.FtpProfile.Password);

            var oracleParams = new[]
            {
                new OracleParameter("InOldLoginID", OracleDbType.Varchar2, oldClientCompanyId, ParameterDirection.Input),
                new OracleParameter("InNewLoginID", OracleDbType.Varchar2, company.ClientCompanyId, ParameterDirection.Input),
                new OracleParameter("InPasswordHash", OracleDbType.Varchar2, passwordHash, ParameterDirection.Input),
                new OracleParameter("InFullName", OracleDbType.Varchar2, company.CompanyName, ParameterDirection.Input),
                new OracleParameter("InPasswordNeverExpires", OracleDbType.Char, passwordNeverExpires ? "Y" : "N", ParameterDirection.Input)
            };

            context.Database.ExecuteSqlCommand("begin pkg_ems_serv_u.SyncUserAccount(:InOldLoginID, :InNewLoginID, :InPasswordHash, :InFullName, :InPasswordNeverExpires); end;", oracleParams);
        }

        /// <summary>
        /// Generates password hash according to Serv-U requirements
        /// </summary>
        private static string HashPasswordForServU(string password)
        {
            const int saltLength = 16;
            const int timeCost = 2;
            const int memoryCost = 16384;
            const int parallelismLevel = 1;
            const int hashLength = 32;

            var salt = new byte[saltLength];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            var config = new Argon2Config
            {
                Type = Argon2Type.HybridAddressing, // The Argon2id variant of the algorithm
                Version = Argon2Version.Nineteen,
                TimeCost = timeCost,
                MemoryCost = memoryCost,
                Lanes = parallelismLevel,
                Salt = salt,
                HashLength = hashLength,
                Password = Encoding.UTF8.GetBytes(password),
            };

            var argon = new Argon2(config);

            string passwordHash;
            using (var hashSecureArray = argon.Hash())
            {
                passwordHash = "00:" + string.Join("", salt.Concat(hashSecureArray.Buffer).Select(b => $"{b:X2}"));
            }

            return passwordHash;
        }

        /// <summary>
        /// Create or update Contact Info based on primary contact info
        /// </summary>
        /// <param name="contact"></param>
        /// <param name="userId"></param>
        /// <param name="createNew"></param>
        /// <param name="companyId"></param>
        /// <param name="newContactId"></param>
        [Trace]
        private void UpdateContact(int companyId, ContactInfo contact, int userId, bool createNew, out decimal newContactId)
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

            if (EntityAddedOrHasChanges(entity))
            {
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
            }
        }

        /// <summary>
        /// Creates or Updates Company Extended table based on received company object
        /// </summary>
        /// <param name="company"></param>
        /// <param name="userId"></param>
        /// <param name="createNew"></param>
        [Trace]
        private void UpdateCompanyExtended(Company company, int userId, bool createNew)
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
                entity.CREATEZEROLIMITREACHED = "N";
                context.EMS_COMPANY_EXTENDED.Add(entity);
            }
            else
            {
                entity = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == company.Id);
                if (entity == null)
                {
                    UpdateCompanyExtended(company, userId, true);
                    return;
                }
            }
            // company level
            entity.DTC = company.DTCIdentifier ?? "";
            entity.CREATEZEROLIMITREACHED = company.CreateZeroLimitReached ? "Y" : "N";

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
            entity.PPT_DASH_SHOW_BLACKOUT_PERIOD = npo.DisplayBlackoutPeriodBanner ? "Y" : "N";
            entity.PPT_ACTIVITYSTARTDATE = npo.ActivityStartDate;
            entity.PPT_DASH_SHOW_ACTIVITY = npo.ShowActivityWidget ? "Y" : "N";
            entity.PPT_DASH_SHOW_CHART = npo.ShowChartWidget ? "Y" : "N";
            entity.ISDISPVALUE = npo.ShowEstimatedValueColumn ? "Y" : "N";
            entity.PPT_CHART_EST_VALUE_METHOD = EstimatedValueMethodTranslator.TranslateEstimatedValueMethod(npo.MethodForEstimatedValueColumn);
            entity.PPT_PIU_EST_VALUE_METHOD = EstimatedPIUValueMethodTranslator.TranslateEstimatedPIUValueMethod(npo.MethodForEstimatedPIUValueColumn);
            entity.PPT_CHART_SHOW_FMV = npo.ShowFMVEstimatedValueColumnHeader ? "Y" : "N";
            entity.PPT_DASH_CHART_MODELER = npo.ShowFMVModeler ? "Y" : "N";

            entity.PPT_PCW_VESTEDEXERCISABLE = npo.PCWVestedExercisable ? "Y" : "N";
            entity.PPT_PCW_UNVESTEDEXERCISABLE = npo.PCWUnvestedExercisable ? "Y" : "N";
            entity.PPT_PCW_UNVESTEDOPTIONS = npo.PCWUnvestedOptions ? "Y" : "N";
            entity.PPT_PCW_EXERCISEPENDING = npo.PCWExercisePending ? "Y" : "N";
            entity.PPT_PCW_UNVESTEDAWARDS = npo.PCWUnvestedAwards ? "Y" : "N";
            entity.PPT_PCW_RELEASABLEAWARDS = npo.PCWReleasableAwards ? "Y" : "N";
            entity.PPT_PCW_AWARDSDEFERREDVESTED = npo.PCWAwardsDeferredVested ? "Y" : "N";
            entity.PPT_PCW_EARNABLEPERFAWARDS = npo.PCWEarnablePerfAwards ? "Y" : "N";
            entity.PPT_PCW_EARNABLEPERFGRANTS = npo.PCWEarnablePerfGrants ? "Y" : "N";
            entity.PPT_PCW_PERFGRANTSEXERCISABLE = npo.PCWPerfGrantsExercisable ? "Y" : "N";
            entity.PPT_PCW_RESTRICTEDSHAREAWARDS = npo.PCWRestrictedShareAwards ? "Y" : "N";
            entity.PPT_PCW_SHARESOWNED = npo.PCWSharesOwned ? "Y" : "N";
            entity.PPT_PCW_WARRANTS = npo.PCWWarrants ? "Y" : "N";
            entity.PPT_PCW_NET_SHARES = npo.PCWNetShares ? "Y" : "N";
            entity.PPT_PCW_SHARESWTHELDFTAXES = npo.PCWSharesWithheldForTaxes ? "Y" : "N";
            entity.PPT_PCW_ESPPSHARESHELD = npo.PCWEsppSharesHeld ? "Y" : "N";
            entity.PPT_PCW_PIU_GRANTED = npo.PCWPiuGranted ? "Y" : "N";
            entity.PPT_PCW_PIU_VESTED = npo.PCWPiuVested ? "Y" : "N";
            entity.PPT_PCW_PIU_UNVESTED = npo.PCWPiuUnvested ? "Y" : "N";
            entity.PPT_PCW_PIU_REPURCHASED = npo.PCWPiuRepurchased ? "Y" : "N";

            // Other Settings
            var os = company.ParticipantPortalConfiguration.OtherSettings;
            entity.PPT_RSTAX_ELECT_WIZ = os.ShowRSTaxElectionWizard ? "Y" : "N";
            entity.EMPEXERCISEMESSAGE = os.PaymentInstructionsForEmployeeExercise;
            entity.PPT_ENBL_EXER = os.EnableExerciseVisibility ? "Y" : "N";
            entity.PPT_ENBL_EXER_FIXORDERS = os.EnablePublicCompanyExerciseWizard ? "Y" : "N";
            entity.PPT_ENBL_CASHDIV = os.EnableCashDivVisibility ? "Y" : "N";
            entity.PPT_APPLY_MAXPERFFACTOR = os.ApplyMaxPerfFactorToEarnableShares ? "Y" : "N";
            entity.PPT_DECIMALIZATION = Newtonsoft.Json.JsonConvert.SerializeObject(os.Decimalization);
            entity.SIGNATUREAGREEMENTTEXT = os.SignatureAgreementTextForPrivateCompany;
            entity.PPT_GRANT_ACCEPTANCE = os.EnableGrantAcceptance ? "Y" : "N";
            entity.EXERCISEAGREEMENTTYPE = os.ExerciseAgreementType;


            // PPT Settings
            var ppts = company.ParticipantPortalConfiguration.ParticipantPortalSettings;
            entity.PPTPORTALSECURITYPRICECHOICE = ppts.MarketPriceChoice;
            entity.PPTPORTALMARKETPRICESECURITYID = ppts.MarketPriceSecurityId == 0 ? null : ppts.MarketPriceSecurityId;


            // Tabs Settings
            var ts = company.ParticipantPortalConfiguration.TabsSettings;
            entity.PPT_SHOWDASHBOARD = ts.ShowDashboardTab ? "Y" : "N";
            entity.PPT_SHOWPORTFOLIO = ts.ShowPortfolioTab ? "Y" : "N";
            entity.PPT_SHOWTRANSACTIONS = ts.ShowTransactionsTab ? "Y" : "N";
            entity.PPT_SHOWSHAREISSUES = ts.ShowSharesIssuedTab ? "Y" : "N";
            entity.PPT_SHOWESPP = ts.ShowESPPTab ? "Y" : "N";
            entity.PPT_SHOWDOCUMENTS = ts.ShowDocumentsTab ? "Y" : "N";
            entity.PPT_TRANSACTIONSTARTDATE = ts.TransactionsStartDate;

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
            entity.PPT_RPT_GRANTSTATUSSTATEMENT = ss.ShowParticipantGrantStatus ? "Y" : "N";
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
            entity.PPT_PRT_SHOWWARRANTS = pp.ShowWarrants ? "Y" : "N";
            entity.PPT_SHOWREVIEWESTIMATEDTAXES = pp.ShowReviewEstimatedTaxes ? "Y" : "N";
            entity.PPT_GRANT_DETAILS_SHOW_FMV = pp.ShowFMVPortfolioInDetailsSummary ? "Y" : "N";
            entity.PPT_GRNTDET_TERMDET = pp.ShowTerminationDetailsOnGrantDetailsView ? "Y" : "N";

            // Portfolio Columns Settings
            // stock option
            var pc = company.ParticipantPortalConfiguration.PortfolioColumnsSettings;
            entity.PPT_PC_SOACTION = pc.SOAction ? "Y" : "N";
            entity.PPT_PC_SOGRANTNUM = pc.SOGrantNumber ? "Y" : "N";
            entity.PPT_PC_SOGRANTDATE = pc.SOGrantDate ? "Y" : "N";
            entity.PPT_PC_SOGRANTTYPE = pc.SOGrantType ? "Y" : "N";
            entity.PPT_PC_SOGRANTPRICE = pc.SOGrantPrice ? "Y" : "N";
            entity.PPT_PC_SOPLAN = pc.SOPlan ? "Y" : "N";
            entity.PPT_PC_SOGRANTED = pc.SOGranted ? "Y" : "N";
            entity.PPT_PC_SOVESTED = pc.SOVested ? "Y" : "N";
            entity.PPT_PC_SOEXERCISED = pc.SOExercised ? "Y" : "N";
            entity.PPT_PC_SOCANCELLED = pc.SOCancelled ? "Y" : "N";
            entity.PPT_PC_SOEXERCISABLE = pc.SOExercisable ? "Y" : "N";
            entity.PPT_PC_SOUNVESTED = pc.SOUnvested ? "Y" : "N";
            entity.PPT_PC_SOCURRMKTSHARE = pc.SOCurrMktShare ? "Y" : "N";
            entity.PPT_PC_SOVESTEDVAL = pc.SOVestedValue ? "Y" : "N";
            entity.PPT_PC_SOUNVESTEDVAL = pc.SOUnvestedValue ? "Y" : "N";
            entity.PPT_PC_SOEXERCISABLEVAL = pc.SOExercisableValue ? "Y" : "N";
            entity.PPT_PC_SOEXERCISEPEND = pc.SOExercisePending ? "Y" : "N";
            entity.PPT_PC_SONETSHARES = pc.SONetShares ? "Y" : "N";
            entity.PPT_PC_SONETSHAREVALUES = pc.SONetShareValues ? "Y" : "N";
            entity.PPT_PC_SOSHARESWTHELDFTAXES = pc.SOSharesWithheldForTaxes ? "Y" : "N";
            entity.PPT_PC_SOGRANTEXPIRATION = pc.SOGrantExpiration ? "Y" : "N";
            entity.PPT_PC_SOTOTAL = pc.SOTotal ? "Y" : "N";

            // restricted award
            entity.PPT_PC_RA_ACTION = pc.RAAction ? "Y" : "N";
            entity.PPT_PC_RA_GRANTNUM = pc.RAGrantNumber ? "Y" : "N";
            entity.PPT_PC_RA_GRANTDATE = pc.RAGrantDate ? "Y" : "N";
            entity.PPT_PC_RA_GRANTTYPE = pc.RAGrantType ? "Y" : "N";
            entity.PPT_PC_RA_MKPRICEGRANT = pc.RAMarketPriceAtGrant ? "Y" : "N";
            entity.PPT_PC_RA_PLAN = pc.RAPlan ? "Y" : "N";
            entity.PPT_PC_RA_GRANTED = pc.RAGranted ? "Y" : "N";
            entity.PPT_PC_RA_VESTED = pc.RAVested ? "Y" : "N";
            entity.PPT_PC_RA_RELEASED = pc.RAReleased ? "Y" : "N";
            entity.PPT_PC_RA_CANCELLED = pc.RACancelled ? "Y" : "N";
            entity.PPT_PC_RA_UNVESTED = pc.RAUnvested ? "Y" : "N";
            entity.PPT_PC_RA_RELEASABLE = pc.RAReleasable ? "Y" : "N";
            entity.PPT_PC_RA_DEFERREDVESTED = pc.RADeferredVested ? "Y" : "N";
            entity.PPT_PC_RA_VALUEATVEST = pc.RAValueAtVest ? "Y" : "N";
            entity.PPT_PC_RA_CURMKPRICE = pc.RACurrentMarketPrice ? "Y" : "N";
            entity.PPT_PC_RA_VESTEDVAL = pc.RAVestedValue ? "Y" : "N";
            entity.PPT_PC_RA_UNVESTEDVAL = pc.RAUnvestedValue ? "Y" : "N";
            entity.PPT_PC_RA_NETSHARES = pc.RANetShares ? "Y" : "N";
            entity.PPT_PC_RA_NETSHAREVALUES = pc.RANetShareValues ? "Y" : "N";
            entity.PPT_PC_RA_SHARESWTHELDFTAXES = pc.RASharesWithheldForTaxes ? "Y" : "N";
            entity.PPT_PC_RA_TOTAL = pc.RATotal ? "Y" : "N";
            entity.PPT_PC_RA_DEFERRED_VESTED_VAL = pc.RADeferredVestedValue ? "Y" : "N";

            // performance award
            entity.PPT_PC_PAACTION = pc.PAAction ? "Y" : "N";
            entity.PPT_PC_PAGRANTNUM = pc.PAGrantNumber ? "Y" : "N";
            entity.PPT_PC_PAGRANTDATE = pc.PAGrantDate ? "Y" : "N";
            entity.PPT_PC_PAGRANTTYPE = pc.PAGrantType ? "Y" : "N";
            entity.PPT_PC_PAVALUEATGRANTPERSHARE = pc.PAValueAtGrantPerShare ? "Y" : "N";
            entity.PPT_PC_PAPLAN = pc.PAPlan ? "Y" : "N";
            entity.PPT_PC_PAGRANTED = pc.PAGranted ? "Y" : "N";
            entity.PPT_PC_PAEARNABLESHARES = pc.PAEarnableShares ? "Y" : "N";
            entity.PPT_PC_PAEARNABLESHARESVALUE = pc.PAEarnableSharesValue ? "Y" : "N";
            entity.PPT_PC_PAVESTED = pc.PAVested ? "Y" : "N";
            entity.PPT_PC_PARELEASED = pc.PAReleased ? "Y" : "N";
            entity.PPT_PC_PACANCELLED = pc.PACancelled ? "Y" : "N";
            entity.PPT_PC_PAUNVESTED = pc.PAUnvested ? "Y" : "N";
            entity.PPT_PC_PAVALUEATVEST = pc.PAValueAtVest ? "Y" : "N";
            entity.PPT_PC_PARELEASABLE = pc.PAReleasable ? "Y" : "N";
            entity.PPT_PC_PADEFERREDVESTED = pc.PADeferredVested ? "Y" : "N";
            entity.PPT_PC_PACURRENTMARKETPRICE = pc.PACurrentMarketPrice ? "Y" : "N";
            entity.PPT_PC_PAVESTEDVAL = pc.PAVestedValue ? "Y" : "N";
            entity.PPT_PC_PAUNVESTEDVAL = pc.PAUnvestedValue ? "Y" : "N";
            entity.PPT_PC_PANETSHARES = pc.PANetShares ? "Y" : "N";
            entity.PPT_PC_PANETSHAREVALUES = pc.PANetShareValues ? "Y" : "N";
            entity.PPT_PC_PASHARESWTHELDFTAXES = pc.PASharesWithheldForTaxes ? "Y" : "N";
            entity.PPT_PC_PATOTAL = pc.PATotal ? "Y" : "N";
            entity.PPT_PC_PA_DEFERRED_VESTED_VAL = pc.PADeferredVestedValue ? "Y" : "N";
            // convertible debt
            entity.PPT_PC_CD_ACTION = pc.CDAction ? "Y" : "N";
            entity.PPT_PC_CD_ID = pc.CDId ? "Y" : "N";
            entity.PPT_PC_CD_ISSUEDATE = pc.CDIssueDate ? "Y" : "N";
            entity.PPT_PC_CD_PRINCIPAL = pc.CDPrincipal ? "Y" : "N";
            entity.PPT_PC_CD_INTERESTRATE = pc.CDInterestRate ? "Y" : "N";
            entity.PPT_PC_CD_INTERESTACCRUED = pc.CDInterestAccrued ? "Y" : "N";
            entity.PPT_PC_CD_CONVERSIONPRICE = pc.CDConversionPrice ? "Y" : "N";
            entity.PPT_PC_CD_DISCOUNTPERCENT = pc.CDDiscountPercent ? "Y" : "N";
            entity.PPT_PC_CD_DISCOUNTPRICE = pc.CDDiscountPrice ? "Y" : "N";
            entity.PPT_PC_CD_ESTCONVERSIONSHRS = pc.CDEstimatedConversionShares ? "Y" : "N";
            entity.PPT_PC_CD_CONVERSIONSECURITY = pc.CDConversionSecurity ? "Y" : "N";
            entity.PPT_PC_CD_CONVERTED = pc.CDConverted ? "Y" : "N";
            entity.PPT_PC_CD_CONVERSIONDATE = pc.CDConversionDate ? "Y" : "N";
            entity.PPT_PC_CD_MATURITYDATE = pc.CDMaturityDate ? "Y" : "N";
            entity.PPT_PC_CD_TOTAL = pc.CDTotal ? "Y" : "N";

            // safe
            entity.PPT_PC_SF_ACTION = pc.SFAction ? "Y" : "N";
            entity.PPT_PC_SF_ID = pc.SFId ? "Y" : "N";
            entity.PPT_PC_SF_ISSUEDATE = pc.SFIssueDate ? "Y" : "N";
            entity.PPT_PC_SF_PRINCIPAL = pc.SFPrincipal ? "Y" : "N";
            entity.PPT_PC_SF_CONVERSIONPRICE = pc.SFConversionPrice ? "Y" : "N";
            entity.PPT_PC_SF_DISCOUNT = pc.SFDiscount ? "Y" : "N";
            entity.PPT_PC_SF_DISCOUNTPRICE = pc.SFDiscountPrice ? "Y" : "N";
            entity.PPT_PC_SF_ESTCONVERSIONSHRS = pc.SFEstimatedConversionShares ? "Y" : "N";
            entity.PPT_PC_SF_CONVERSIONSECURITY = pc.SFConversionSecurity ? "Y" : "N";
            entity.PPT_PC_SF_CONVERTED = pc.SFConverted ? "Y" : "N";
            entity.PPT_PC_SF_CONVERSIONDATE = pc.SFConversionDate ? "Y" : "N";
            entity.PPT_PC_SF_TOTAL = pc.SFTotal ? "Y" : "N";

            // performance option
            entity.PPT_PC_PO_ACTION = pc.POAction ? "Y" : "N";
            entity.PPT_PC_PO_GRANTNUMBER = pc.POGrantNumber ? "Y" : "N";
            entity.PPT_PC_PO_GRANTDATE = pc.POGrantDate ? "Y" : "N";
            entity.PPT_PC_PO_GRANTEXPIRATION = pc.POGrantExpiration ? "Y" : "N";
            entity.PPT_PC_PO_GRANTTYPE = pc.POGrantType ? "Y" : "N";
            entity.PPT_PC_PO_GRANTPRICE = pc.POGrantPrice ? "Y" : "N";
            entity.PPT_PC_PO_PLAN = pc.POPlan ? "Y" : "N";
            entity.PPT_PC_PO_GRANTED = pc.POGranted ? "Y" : "N";
            entity.PPT_PC_PO_EARNABLESHARES = pc.POEarnableShares ? "Y" : "N";
            entity.PPT_PC_PO_EARNABLESHARESVALUE = pc.POEarnableSharesValue ? "Y" : "N";
            entity.PPT_PC_PO_VESTED = pc.POVestedExercisable ? "Y" : "N";
            entity.PPT_PC_PO_EXCERCISED = pc.POExcercised ? "Y" : "N";
            entity.PPT_PC_PO_EXCERCISEPENDING = pc.POExcercisePending ? "Y" : "N";
            entity.PPT_PC_PO_CANCELLED = pc.POCancelled ? "Y" : "N";
            entity.PPT_PC_PO_EXCERCISABLE = pc.POExcercisable ? "Y" : "N";
            entity.PPT_PC_PO_UNVESTED = pc.POUnvested ? "Y" : "N";
            entity.PPT_PC_PO_CURMKPRICE = pc.POCurrentMarketPrice ? "Y" : "N";
            entity.PPT_PC_PO_VESTEDVALUE = pc.POVestedValue ? "Y" : "N";
            entity.PPT_PC_PO_UNVESTEDVALUE = pc.POUnvestedValue ? "Y" : "N";
            entity.PPT_PC_PO_EXCERCISABLEVALUE = pc.POExercisableValue ? "Y" : "N";
            entity.PPT_PC_PO_NETSHARES = pc.PONetShares ? "Y" : "N";
            entity.PPT_PC_PO_NETSHARESVALUE = pc.PONetSharesValue ? "Y" : "N";
            entity.PPT_PC_PO_SHARESWTHELDFTAXES = pc.POSharesWithheldForTaxes ? "Y" : "N";
            entity.PPT_PC_PO_TOTAL = pc.POTotal ? "Y" : "N";

            // cash dividends
            entity.PPT_PC_DIDIVID = pc.DIDivId ? "Y" : "N";
            entity.PPT_PC_DITRANSACTIONID = pc.DITransactionId ? "Y" : "N";
            entity.PPT_PC_DISEQUENCENUMBER = pc.DISequenceNumber ? "Y" : "N";
            entity.PPT_PC_DIRECORDDATE = pc.DIRecordDate ? "Y" : "N";
            entity.PPT_PC_DIPAYMENTDATE = pc.DIPaymentDate ? "Y" : "N";
            entity.PPT_PC_DISECURITYAWARDTYPE = pc.DISecurityAwardType ? "Y" : "N";
            entity.PPT_PC_DICASHPERSHAREUNIT = pc.DICashPerShareUnit ? "Y" : "N";
            entity.PPT_PC_DISHARESUNITSHELD = pc.DISharesUnitsHeld ? "Y" : "N";
            entity.PPT_PC_DICASHVALUE = pc.DICashValue ? "Y" : "N";
            entity.PPT_PC_DITOTAL = pc.DITotal ? "Y" : "N";

            //Warrants
            entity.PPT_PC_WR_WARRANTNUMBER = pc.WRWarrantNumber ? "Y" : "N";
            entity.PPT_PC_WR_ISSUEDATE = pc.WRIssueDate ? "Y" : "N";
            entity.PPT_PC_WR_EXPIRATIONDATE = pc.WRExpirationDate ? "Y" : "N";
            entity.PPT_PC_WR_SHAREPRICE = pc.WRSharePrice ? "Y" : "N";
            entity.PPT_PC_WR_SHARES = pc.WRShares ? "Y" : "N";
            entity.PPT_PC_WR_STATUS = pc.WRStatus ? "Y" : "N";
            entity.PPT_PC_WR_CLASS = pc.WRClass ? "Y" : "N";
            entity.PPT_PC_WR_CANCELLATIONDATE = pc.WRCancellationDate ? "Y" : "N";
            entity.PPT_PC_WR_TOTAL = pc.WRTotal ? "Y" : "N";

            // holdings
            entity.PPT_PC_HDACQUIREDDATE = pc.HDAcquiredDate ? "Y" : "N";
            entity.PPT_PC_HDAVAILABLESALEDATE = pc.HDAvailableSaleDate ? "Y" : "N";
            entity.PPT_PC_HDSOURCE = pc.HDSource ? "Y" : "N";
            entity.PPT_PC_HDCOSTBASIS = pc.HDCostBasis ? "Y" : "N";
            entity.PPT_PC_HDQUANTITY = pc.HDQuantity ? "Y" : "N";
            entity.PPT_PC_HDTRANSFERRED = pc.HDTransferred ? "Y" : "N";
            entity.PPT_PC_HDPENDINGSALE = pc.HDPendingSale ? "Y" : "N";
            entity.PPT_PC_HDAVAILABLE = pc.HDAvailable ? "Y" : "N";
            entity.PPT_PC_HDESTGAIN = pc.HDEstimatedGain ? "Y" : "N";
            entity.PPT_PC_HDESTPROCEED = pc.HDEstimatedProceed ? "Y" : "N";
            // Profit Interest
            entity.PPT_PC_PIGRANTAGREEMENTACTION = pc.PIGrantAgreementAction ? "Y" : "N";
            entity.PPT_PC_PIGRANTNUMBER = pc.PIGrantNumber ? "Y" : "N";
            entity.PPT_PC_PIGRANTDATE = pc.PIGrantDate ? "Y" : "N";
            entity.PPT_PC_PIGRANTTYPE = pc.PIGrantType ? "Y" : "N";
            entity.PPT_PC_PIGRANTPRICE = pc.PIGrantPrice ? "Y" : "N";
            entity.PPT_PC_PIVALUEATGRANT = pc.PIValueAtGrant ? "Y" : "N";
            entity.PPT_PC_PIPLAN = pc.PIPlan ? "Y" : "N";
            entity.PPT_PC_PIGRANTED = pc.PIGranted ? "Y" : "N";
            entity.PPT_PC_PIVESTED = pc.PIVested ? "Y" : "N";
            entity.PPT_PC_PIUNVESTED = pc.PIUnvested ? "Y" : "N";
            entity.PPT_PC_PIRELEASED = pc.PIReleased ? "Y" : "N";
            entity.PPT_PC_PICANCELLED = pc.PICancelled ? "Y" : "N";
            entity.PPT_PC_PICURRENTFAIRVALUE = pc.PICurrentFairValue ? "Y" : "N";
            entity.PPT_PC_PIVESTEDVALUE = pc.PIVestedValue ? "Y" : "N";
            entity.PPT_PC_PIUNVESTEDVALUE = pc.PIUnvestedValue ? "Y" : "N";
            entity.PPT_PC_PITOTALROW = pc.PITotalRow ? "Y" : "N";

            // ESPP columns
            var ec = company.ParticipantPortalConfiguration.EsppColumnsSettings;

            //Enrollment
            entity.PPT_EC_EMOFFERINGNUMBER = ec.EMOfferingNumber ? "Y" : "N";
            entity.PPT_EC_EMOFFERINGPERIOD = ec.EMOfferingPeriod ? "Y" : "N";
            entity.PPT_EC_EMPERIOD = ec.EMPeriod ? "Y" : "N";
            entity.PPT_EC_EMPERIODSTATUS = ec.EMPeriodStatus ? "Y" : "N";
            entity.PPT_EC_EMPURCHASEDATE = ec.EMPurchaseDate ? "Y" : "N";
            entity.PPT_EC_EMPURCHASEPERIOD = ec.EMPurchasePeriod ? "Y" : "N";
            entity.PPT_EC_EMSTATUS = ec.EMStatus ? "Y" : "N";
            entity.PPT_EC_EMSTATUSCHANGEDATE = ec.EMStatusChangeDate ? "Y" : "N";
            entity.PPT_EC_EMCONTRIBELECTION = ec.EMContributionElection ? "Y" : "N";
            entity.PPT_EC_EMCONTRIBBALDATE = ec.EMContributionBalanceDate ? "Y" : "N";
            entity.PPT_EC_EMACTION = ec.EMAction ? "Y" : "N";

            //Purchase History
            entity.PPT_EC_PHOFFERINGPERIOD = ec.PHOfferingPeriod ? "Y" : "N";
            entity.PPT_EC_PHPURCHASEDATE = ec.PHPurchaseDate ? "Y" : "N";
            entity.PPT_EC_PHCONTRIBUTIONSUSED = ec.PHContributionsUsed ? "Y" : "N";
            entity.PPT_EC_PHSHARESPURCHASED = ec.PHSharesPurchased ? "Y" : "N";
            entity.PPT_EC_PHPURCHASEPRICE = ec.PHPurchasePrice ? "Y" : "N";
            entity.PPT_EC_PHAVAILABLESHARES = ec.PHAvailableShares ? "Y" : "N";
            entity.PPT_EC_PHSOLDDISPOSITE = ec.PHSoldDisposite ? "Y" : "N";
            entity.PPT_EC_PHESTIMATEDVALUE = ec.PHEstimatedValue ? "Y" : "N";
            entity.PPT_EC_PHTOTAL = ec.PHTotal ? "Y" : "N";

            //Holdings
            entity.PPT_EC_HDACQUIREDDATE = ec.HDAcquiredDate ? "Y" : "N";
            entity.PPT_EC_HDAVAILABLESALEDATE = ec.HDAvailableSaleDate ? "Y" : "N";
            entity.PPT_EC_HDSOURCE = ec.HDSource ? "Y" : "N";
            entity.PPT_EC_HDCOSTBASIS = ec.HDCostBasis ? "Y" : "N";
            entity.PPT_EC_HDQUANTITY = ec.HDQuantity ? "Y" : "N";
            entity.PPT_EC_HDTRANSFERRED = ec.HDTransferred ? "Y" : "N";
            entity.PPT_EC_HDPENDINGSALE = ec.HDPendingSale ? "Y" : "N";
            entity.PPT_EC_HDAVAILABLE = ec.HDAvailable ? "Y" : "N";
            entity.PPT_EC_HDESTGAIN = ec.HDEstimatedGain ? "Y" : "N";
            entity.PPT_EC_HDESTPROCEED = ec.HDEstimatedProceed ? "Y" : "N";

            if (EntityAddedOrHasChanges(entity))
            {
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
            }
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new Dashboard Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        private DashboardSettings CreateDashboardSettings(dynamic entity)
        {
            return new DashboardSettings()
            {
                SplashScreenMessage = entity.EMS_COMPANY_EXTENDED.SPLASHSCREENMESSAGE,
                ShowActionsWidget = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_ACTIONS, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowNewsAndUpdatesWidget = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_NEWS, "Y", StringComparison.InvariantCultureIgnoreCase),
                DisplayBlackoutPeriodBanner = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_BLACKOUT_PERIOD, "Y", StringComparison.InvariantCultureIgnoreCase),
                ActivityStartDate = (DateTime?)entity.DS_ActivityStartDate ?? new DateTime(0),
                ShowActivityWidget = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_ACTIVITY, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowChartWidget = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_SHOW_CHART, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowEstimatedValueColumn = String.Equals(entity.EMS_COMPANY_EXTENDED.ISDISPVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                MethodForEstimatedValueColumn = entity.EMS_COMPANY_EXTENDED.PPT_CHART_EST_VALUE_METHOD != null ? EstimatedValueMethodTranslator.TranslateEstimatedValueMethod(entity.EMS_COMPANY_EXTENDED.PPT_CHART_EST_VALUE_METHOD)
                    : EstimatedValueMethod.Market,
                MethodForEstimatedPIUValueColumn = entity.EMS_COMPANY_EXTENDED.PPT_PIU_EST_VALUE_METHOD != null ? EstimatedPIUValueMethodTranslator.TranslateEstimatedPIUValueMethod(entity.EMS_COMPANY_EXTENDED.PPT_PIU_EST_VALUE_METHOD)
                    : EstimatedPIUValueMethod.Gross,
                ShowFMVEstimatedValueColumnHeader = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_CHART_SHOW_FMV, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVModeler = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_DASH_CHART_MODELER, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWVestedExercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_VESTEDEXERCISABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWUnvestedExercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_UNVESTEDEXERCISABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWUnvestedOptions = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_UNVESTEDOPTIONS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWExercisePending = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_EXERCISEPENDING, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWUnvestedAwards = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_UNVESTEDAWARDS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWReleasableAwards = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_RELEASABLEAWARDS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWAwardsDeferredVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_AWARDSDEFERREDVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWEarnablePerfAwards = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_EARNABLEPERFAWARDS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWEarnablePerfGrants = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_EARNABLEPERFGRANTS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWPerfGrantsExercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_PERFGRANTSEXERCISABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWRestrictedShareAwards = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_RESTRICTEDSHAREAWARDS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWSharesOwned = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_SHARESOWNED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWWarrants = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_WARRANTS, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWNetShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_NET_SHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWSharesWithheldForTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_SHARESWTHELDFTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWEsppSharesHeld = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_ESPPSHARESHELD, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWPiuGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_PIU_GRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWPiuVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_PIU_VESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWPiuUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_PIU_UNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PCWPiuRepurchased = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PCW_PIU_REPURCHASED, "Y", StringComparison.InvariantCultureIgnoreCase)
                //ShowTerminationDetailsOnGrantDetails = String.Equals(entity.N_ShowTerminationDetailsOnGrantDetails, "Y", StringComparison.InvariantCultureIgnoreCase)

            };
        }

        [Trace]
        private ParticipantPortalSettings CreateParticipantPortalSettings(dynamic entity)
        {
            return new ParticipantPortalSettings()
            {
                MarketPriceChoice = entity.EMS_COMPANY_EXTENDED.PPTPORTALSECURITYPRICECHOICE,
                MarketPriceSecurityId = (int?)entity.EMS_COMPANY_EXTENDED.PPTPORTALMARKETPRICESECURITYID
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new Other Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        private OtherSettings CreateOtherSettings(dynamic entity)
        {
            return new OtherSettings()
            {
                ShowRSTaxElectionWizard = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RSTAX_ELECT_WIZ, "Y", StringComparison.InvariantCultureIgnoreCase),
                PaymentInstructionsForEmployeeExercise = entity.EMS_COMPANY_EXTENDED.EMPEXERCISEMESSAGE,
                EnableExerciseVisibility = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_ENBL_EXER, "Y", StringComparison.InvariantCultureIgnoreCase),
                EnablePublicCompanyExerciseWizard = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_ENBL_EXER_FIXORDERS, "Y", StringComparison.InvariantCultureIgnoreCase),
                EnableCashDivVisibility = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_ENBL_CASHDIV, "Y", StringComparison.InvariantCultureIgnoreCase),
                ApplyMaxPerfFactorToEarnableShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_APPLY_MAXPERFFACTOR, "Y", StringComparison.InvariantCultureIgnoreCase),
                Decimalization = Newtonsoft.Json.JsonConvert.DeserializeObject<DecimalizationSettings>(entity.EMS_COMPANY_EXTENDED.PPT_DECIMALIZATION ?? "{}"),
                SignatureAgreementTextForPrivateCompany = entity.EMS_COMPANY_EXTENDED.SIGNATUREAGREEMENTTEXT,
                ExerciseAgreementType = entity.EMS_COMPANY_EXTENDED.EXERCISEAGREEMENTTYPE,
                EnableGrantAcceptance = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_GRANT_ACCEPTANCE, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new Tab Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        private TabsSettings CreateTabsSettings(dynamic entity)
        {
            return new TabsSettings()
            {
                ShowDashboardTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWDASHBOARD, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowPortfolioTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWPORTFOLIO, "Y", StringComparison.InvariantCultureIgnoreCase),

                TransactionsStartDate = (DateTime?)entity.DS_TransactionsStartDate ?? new DateTime(0),
                ShowTransactionsTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWTRANSACTIONS, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSharesIssuedTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWSHAREISSUES, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowESPPTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWESPP, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowDocumentsTab = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWDOCUMENTS, "Y", StringComparison.InvariantCultureIgnoreCase),

                DashboardTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_DASHBOARD,
                PortfolioTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_PORTFOLIO,
                TransactionsTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_TRANSACTIONS,
                SharesOwnedTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_SHARESOWNED,
                ESPPTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_ESPP,
                DocumentsTabText = entity.EMS_COMPANY_EXTENDED.PPT_TAB_DOCUMENTS
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new Statements Settings
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        private StatementsSettings CreateStatementsSettings(dynamic entity)
        {
            return new StatementsSettings()
            {
                ShowCustomDatesForStatements = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_REPORT_ENABLE_DATE_RANGE, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowPortfolioStatement = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_PORTFOLIOSTATEMENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowParticipantHoldings = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_HOLDINGSTATEMENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowParticipantGrantStatus = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_GRANTSTATUSSTATEMENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowRestrictedBasedAwardTransaction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_RSUSTATEMENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowExerciseStatement = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_EXERCISESTATEMENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTaxForm6039Form3921ISOExercises = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_TAX_3921, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTaxForm6039Form3922ESPPTransactions = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_TAX_3922, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowESSPPartSummary = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_ESSPPARTSUMMARY, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowOptionsSARExercise = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_OPTIONSAREXERCISE, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowOptionsOutstandInTheMoney = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_OPTOUTSTANDINTHEMONEY, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowReleaseSummary = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_RPT_RELEASESUMMARY, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new LegacyPortalOptions
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        private LegacyPortalOptions CreateLegacyPortalOptions(dynamic entity)
        {
            return new LegacyPortalOptions()
            {
                SetMarketPriceToZeroOnPortfolio = String.Equals(entity.EMS_COMPANY_EXTENDED.ZEROMARKETPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSalePriceAsNAOnExerciseDetail = String.Equals(entity.EMS_COMPANY_EXTENDED.PPTPORTSHOWSALESASNAONEXERCISE, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowSecuritiesListOnTransactionPage = String.Equals(entity.EMS_COMPANY_EXTENDED.PPTPORTALSHOWSECURITIESLIST, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowRSElectionsWizard = String.Equals(entity.EMS_COMPANY_EXTENDED.SHOWRSTAXELECTIONWIZARD, "Y", StringComparison.InvariantCultureIgnoreCase),
                AllowSalePriceEntryOnModeling = String.Equals(entity.EMS_COMPANY_EXTENDED.ALLOWPPTSALEPRICEENTRY, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVOnHeader = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_LGCY_HDR_SHOW_FMV, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVOnGridIfSingle = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_LGCY_GRID_HDR_SHOW_FMV, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowCompanyNameOnHeader = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_LGCY_HDR_SHOW_COMPANY_NAME, "Y", StringComparison.InvariantCultureIgnoreCase),
                AlwaysShowPlanColumn = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_LGCY_GRID_SHOW_PLAN_COL, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowBrokerInfo = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_ENABLE_BROKER_INFO, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        [Trace]
        private PortfolioColumnsSettings CreatePortfolioSettings(dynamic entity)
        {
            return new PortfolioColumnsSettings()
            {
                //StockOptions
                SOAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTNUM, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOPlan = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOPLAN, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercised = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOCancelled = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOCANCELLED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOUNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOCurrMktShare = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOCURRMKTSHARE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOVESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOUnvestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOUNVESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisableValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISABLEVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOExercisePending = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOEXERCISEPEND, "Y", StringComparison.InvariantCultureIgnoreCase),
                SONetShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SONETSHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                SONetShareValues = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SONETSHAREVALUES, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOSharesWithheldForTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOSHARESWTHELDFTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOGrantExpiration = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOGRANTEXPIRATION, "Y", StringComparison.InvariantCultureIgnoreCase),
                SOTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SOTOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                //RestrictedAwards
                RAAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_ACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_GRANTNUM, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGrantDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_GRANTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGrantType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_GRANTTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAMarketPriceAtGrant = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_MKPRICEGRANT, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAPlan = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_PLAN, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_GRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_VESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAReleased = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_RELEASED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RACancelled = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_CANCELLED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_UNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAReleasable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_RELEASABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                RADeferredVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_DEFERREDVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAValueAtVest = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_VALUEATVEST, "Y", StringComparison.InvariantCultureIgnoreCase),
                RACurrentMarketPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_CURMKPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_VESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                RAUnvestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_UNVESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                RANetShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_NETSHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                RANetShareValues = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_NETSHAREVALUES, "Y", StringComparison.InvariantCultureIgnoreCase),
                RASharesWithheldForTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_SHARESWTHELDFTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                RATotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_TOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                RADeferredVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_RA_DEFERRED_VESTED_VAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                //PerformanceAwards
                PAAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTNUM, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGrantDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGrantType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAValueAtGrantPerShare = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAVALUEATGRANTPERSHARE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAPlan = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAPLAN, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAGRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAEarnableShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAEARNABLESHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAEarnableSharesValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAEARNABLESHARESVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAReleased = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PARELEASED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PACancelled = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PACANCELLED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAUNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAValueAtVest = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAVALUEATVEST, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAReleasable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PARELEASABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PADeferredVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PADEFERREDVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PACurrentMarketPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PACURRENTMARKETPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAVESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                PAUnvestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PAUNVESTEDVAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                PANetShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PANETSHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PANetShareValues = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PANETSHAREVALUES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PASharesWithheldForTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PASHARESWTHELDFTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PATotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PATOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                PADeferredVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PA_DEFERRED_VESTED_VAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                // Convertible Debt
                CDAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_ACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDId = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_ID, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDIssueDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_ISSUEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDPrincipal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_PRINCIPAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDInterestRate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_INTERESTRATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDInterestAccrued = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_INTERESTACCRUED, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDConversionPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDDiscountPercent = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_DISCOUNTPERCENT, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDDiscountPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_DISCOUNTPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDEstimatedConversionShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_ESTCONVERSIONSHRS, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDConversionSecurity = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONSECURITY, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDConverted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDConversionDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_CONVERSIONDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDMaturityDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_MATURITYDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                CDTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_CD_TOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                // SAFE
                SFAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_ACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFId = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_ID, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFIssueDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_ISSUEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFPrincipal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_PRINCIPAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFConversionPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFDiscount = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_DISCOUNT, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFDiscountPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_DISCOUNTPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFEstimatedConversionShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_ESTCONVERSIONSHRS, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFConversionSecurity = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONSECURITY, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFConverted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFConversionDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_CONVERSIONDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                SFTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_SF_TOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                // Performance Option
                POAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_ACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTNUMBER, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGrantDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGrantExpiration = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTEXPIRATION, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGrantType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGrantPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POPlan = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_PLAN, "Y", StringComparison.InvariantCultureIgnoreCase),
                POGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_GRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                POEarnableShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EARNABLESHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                POEarnableSharesValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EARNABLESHARESVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POVestedExercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_VESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                POExcercised = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EXCERCISED, "Y", StringComparison.InvariantCultureIgnoreCase),
                POExcercisePending = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EXCERCISEPENDING, "Y", StringComparison.InvariantCultureIgnoreCase),
                POCancelled = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_CANCELLED, "Y", StringComparison.InvariantCultureIgnoreCase),
                POExcercisable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EXCERCISABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_UNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                POCurrentMarketPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_CURMKPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_VESTEDVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POUnvestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_UNVESTEDVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POExercisableValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_EXCERCISABLEVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PONetShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_NETSHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PONetSharesValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_NETSHARESVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                POSharesWithheldForTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_SHARESWTHELDFTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                POTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PO_TOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                // Holdings
                HDAcquiredDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDACQUIREDDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDSource = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDSOURCE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDCostBasis = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDCOSTBASIS, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDQuantity = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDQUANTITY, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDTransferred = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDTRANSFERRED, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDPendingSale = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDPENDINGSALE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDAvailable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDAVAILABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDEstimatedGain = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDESTGAIN, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDEstimatedProceed = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDESTPROCEED, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDAvailableSaleDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_HDAVAILABLESALEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),

                // Cash Dividends
                DIDivId = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DIDIVID, "Y", StringComparison.InvariantCultureIgnoreCase),
                DITransactionId = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DITRANSACTIONID, "Y", StringComparison.InvariantCultureIgnoreCase),
                DISequenceNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DISEQUENCENUMBER, "Y", StringComparison.InvariantCultureIgnoreCase),
                DIRecordDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DIRECORDDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                DIPaymentDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DIPAYMENTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                DISecurityAwardType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DISECURITYAWARDTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                DICashPerShareUnit = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DICASHPERSHAREUNIT, "Y", StringComparison.InvariantCultureIgnoreCase),
                DISharesUnitsHeld = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DISHARESUNITSHELD, "Y", StringComparison.InvariantCultureIgnoreCase),
                DICashValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DICASHVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                DITotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_DITOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),
                // Profit Interest
                PIGrantAgreementAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTAGREEMENTACTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIGrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTNUMBER, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIGrantDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIGrantType = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTTYPE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIGrantPrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIValueAtGrant = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIVALUEATGRANT, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIPlan = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIPLAN, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIGranted = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIGRANTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIVested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIUnvested = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIUNVESTED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIReleased = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIRELEASED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PICancelled = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PICANCELLED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PICurrentFairValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PICURRENTFAIRVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIVestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIVESTEDVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PIUnvestedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PIUNVESTEDVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PITotalRow = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_PITOTALROW, "Y", StringComparison.InvariantCultureIgnoreCase),

                //Warrants
                WRWarrantNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_WARRANTNUMBER, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRIssueDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_ISSUEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRExpirationDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_EXPIRATIONDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRSharePrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_SHAREPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_SHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRStatus = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_STATUS, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRClass = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_CLASS, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRCancellationDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_CANCELLATIONDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                WRTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PC_WR_TOTAL, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        [Trace]
        private EsppColumnsSettings CreateEsppColumnsSettings(dynamic entity)
        {
            return new EsppColumnsSettings
            {
                // Enrollment
                EMOfferingNumber = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMOFFERINGNUMBER, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMOfferingPeriod = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMOFFERINGPERIOD, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMPeriod = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMPERIOD, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMPeriodStatus = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMPERIODSTATUS, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMPurchasePeriod = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMPURCHASEPERIOD, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMPurchaseDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMPURCHASEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMStatus = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMSTATUS, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMStatusChangeDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMSTATUSCHANGEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMContributionElection = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMCONTRIBELECTION, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMContributionBalanceDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMCONTRIBBALDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                EMAction = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_EMACTION, "Y", StringComparison.InvariantCultureIgnoreCase),

                // Purchase History
                PHOfferingPeriod = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHOFFERINGPERIOD, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHPurchaseDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHPURCHASEDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHContributionsUsed = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHCONTRIBUTIONSUSED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHSharesPurchased = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHSHARESPURCHASED, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHPurchasePrice = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHPURCHASEPRICE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHAvailableShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHAVAILABLESHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHSoldDisposite = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHSOLDDISPOSITE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHEstimatedValue = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHESTIMATEDVALUE, "Y", StringComparison.InvariantCultureIgnoreCase),
                PHTotal = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_PHTOTAL, "Y", StringComparison.InvariantCultureIgnoreCase),

                // Holdings
                HDAcquiredDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDACQUIREDDATE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDSource = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDSOURCE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDCostBasis = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDCOSTBASIS, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDQuantity = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDQUANTITY, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDTransferred = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDTRANSFERRED, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDPendingSale = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDPENDINGSALE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDAvailable = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDAVAILABLE, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDEstimatedGain = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDESTGAIN, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDEstimatedProceed = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDESTPROCEED, "Y", StringComparison.InvariantCultureIgnoreCase),
                HDAvailableSaleDate = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_EC_HDAVAILABLESALEDATE, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }

        [Trace]
        private PortfolioPageSettings CreatePortfolioPageSettings(dynamic entity)
        {
            return new PortfolioPageSettings()
            {
                // Portfolio Page Settings
                ShowAllCanceledGrants = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWCANCELEDGRANTS, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowAllRepricedGrants = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWREPRICEDGRANTS, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowLongShares = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWLONGSHARES, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowWarrants = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_PRT_SHOWWARRANTS, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowReviewEstimatedTaxes = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_SHOWREVIEWESTIMATEDTAXES, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowFMVPortfolioInDetailsSummary = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_GRANT_DETAILS_SHOW_FMV, "Y", StringComparison.InvariantCultureIgnoreCase),
                ShowTerminationDetailsOnGrantDetailsView = String.Equals(entity.EMS_COMPANY_EXTENDED.PPT_GRNTDET_TERMDET, "Y", StringComparison.InvariantCultureIgnoreCase)
            };
        }
        /// <summary>
        /// Receives an anonymous type entity and builds up a new ExerciseTransactionInfo
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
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
        [Trace]
        private ExecutiveCompDisclosureInfo CreateExecutiveCompDisclosureInfo(dynamic entity)
        {
            return new ExecutiveCompDisclosureInfo()
            {
                UseTaxableGainFMVFromTransaction = String.Equals(entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREGAINPRICE, "T", StringComparison.InvariantCultureIgnoreCase),
                FMVBasis = entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREBASIS != null
                    ? FMVBasisTranslator.TranslateFMVBasis(entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREBASIS) : null,
                PriceDay = entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREPRICEDAY != null
                    ? PriceDayTranslator.TranslatePriceDay(entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREPRICEDAY) : null,
                ExchangeClosedRule = entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREEXCLOSED != null
                    ? ExchangeClosedRuleTranslator.TranslateExchangeClosedRule(entity.EMS_COMPANY_EXTENDED.EXECCOMPDISCLOSUREEXCLOSED) : null,
            };
        }

        [Trace]
        private ParticipantPortalConfiguration CreateNewParticipantPortalConfiguration(dynamic entity)
        {
            return new ParticipantPortalConfiguration()
            {
                DisplayLine1 = entity.EMS_COMPANY_EXTENDED.DISPLAYLINE1,
                DisplayLine2 = entity.EMS_COMPANY_EXTENDED.DISPLAYLINE2,
                DisplayLine3 = entity.EMS_COMPANY_EXTENDED.DISPLAYLINE3,
                ParticipantPortalMessage = entity.PPC_ParticipantPortalMessage,
                ParticipantPortalLabels = entity.EMS_COMPANY_EXTENDED.PPT_LABELS,
                LegacyPortalOptions = CreateLegacyPortalOptions(entity),
                DashboardSettings = CreateDashboardSettings(entity),
                OtherSettings = CreateOtherSettings(entity),
                TabsSettings = CreateTabsSettings(entity),
                StatementsSettings = CreateStatementsSettings(entity),
                PortfolioColumnsSettings = CreatePortfolioSettings(entity),
                PortfolioPageSettings = CreatePortfolioPageSettings(entity),
                ParticipantPortalSettings = CreateParticipantPortalSettings(entity),
                EsppColumnsSettings = CreateEsppColumnsSettings(entity)
            };
        }

        /// <summary>
        /// Receives an anonymous type entity and builds up a new Fix Exercise Settings object
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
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
        [Trace]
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
        [Trace]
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
            foreach (var entity in entities)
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
        [Trace]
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
        [Trace]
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

        [Trace]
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
