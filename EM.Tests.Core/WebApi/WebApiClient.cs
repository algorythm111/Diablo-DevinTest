using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Workflow;
using EM.DTO;
using EM.DTO.Accounting.PerformanceFactors;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.DTO.Awards;
using EM.DTO.Common;
using EM.DTO.Communications;
using EM.DTO.Companies;
using EM.DTO.Connectors;
using EM.DTO.Dividend;
using EM.DTO.Equityholders;
using EM.DTO.ESPP;
using EM.DTO.Lookup;
using EM.DTO.Plans;
using EM.DTO.Reports;
using EM.DTO.Securities;
using EM.DTO.Taxes;
using EM.DTO.Transactions;
using EM.DTO.Users;
using EM.DTO.Workflow;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Users;
using EM.Services.Mappings.ToDTO.Users;
using EM.Tests.Core.Configuration;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Home;

namespace EM.Tests.Core.WebApi
{
    public class WebApiClient : IDisposable
    {
        public Version Version { get; private set; }
        public string AccessToken => client.DefaultRequestHeaders.Authorization.Parameter;
        public string SUID { get; private set; }
        public CookieCollection Cookies { get; private set; }

        private static readonly ILog log = LogManager.GetLogger(typeof(WebApiClient));

        private HttpClient client;
        private HttpClientHandler httpClientHandler;
        private DelegatingHandler loggingHandler;
        private CookieContainer cookies;
        private JsonSerializerSettings jsonSerializerSettings;

        private WebApiClient()
        {
            cookies = new CookieContainer();

            jsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            httpClientHandler = new HttpClientHandler()
            {
                AllowAutoRedirect = false,
                CookieContainer = cookies,
            };

            loggingHandler = new LoggingHandler(httpClientHandler);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            client = new HttpClient(loggingHandler)
            {
                BaseAddress = new Uri(EnvironmentManager.Instance.BaseApiUrl),
                Timeout = TimeSpan.FromMinutes(2),
            };
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            AutoMapperConfigurationFixture.Configure();
        }

        public static WebApiClient Login(string userName, string password, int roleId, int companyId)
        {
            var webApiClient = new WebApiClient();
            webApiClient.Authorize(userName, password);
            webApiClient.SetRoleAndCompany(roleId, companyId);
            return webApiClient;
        }

        public static WebApiClient LoginToPortal(string userName, string password)
        {
            var webApiClient = new WebApiClient();
            webApiClient.Authorize(userName, password);
            return webApiClient;
        }

        public static WebApiClient LoginToPortal(string userName, string password, int roleId, decimal companyId, decimal proxyCompanyId, decimal proxyEquityHolderId)
        {
            var webApiClient = new WebApiClient();
            webApiClient.Authorize(userName, password);
            webApiClient.ChooseRole(roleId);
            webApiClient.ChooseCompany(companyId);
            webApiClient.ChooseProxyCompany(proxyCompanyId);
            webApiClient.ChooseProxyEquityHolder(proxyEquityHolderId);

            var accountUi = webApiClient.GetAccountUI();
            webApiClient.SUID = accountUi.Data.SUID;

            return webApiClient;
        }

        public void Relogin(string userName, string password, int roleId, int companyId)
        {
            Authorize(userName, password);
            SetRoleAndCompany(roleId, companyId);
        }

        #region AccountController

        public List<Role> GetRoles()
        {
            const string path = "/EM/api/account/role";
            var roleDtos = MakeRawApiCall<MetaData<List<RoleDTO>>>(HttpMethod.Get, path).Data;
            return new List<Role>(roleDtos.Select(dto => Mapper.Map<RoleDTO, Role>(dto, new Role(null))));
        }

        public Dictionary<int, string> GetCompanyNames(int roleID = 0)
        {
            string path = $"/EM/api/account/company";
            if (roleID != 0)
                path += $"?roleID={roleID}";
            return MakeApiCall<Dictionary<int, string>, Dictionary<int, string>>(HttpMethod.Get, path);
        }

        public SaveResult ChangeUserPassword(string loginId, string oldPassword, string newPassword)
        {
            string path = $"/EM/api/account/password";
            var dto = new ChangePasswordDTO
            {
                LoginId = loginId,
                OldPassword = oldPassword,
                NewPassword = newPassword,
                ConfirmPassword = newPassword
            };
            return MakeApiCall<SaveResult, SaveResult, ChangePasswordDTO, ChangePasswordDTO>(HttpMethod.Put, path, dto);
        }

        public MetaData<UserSessionUIDetailDTO> GetAccountUI()
        {
            string path = "/EM/api/account/ui";
            return MakeApiCall<MetaData<UserSessionUIDetailDTO>, MetaData<UserSessionUIDetailDTO>>(HttpMethod.Get, path);
        }

        public bool ChooseCompany(decimal companyId)
        {
            string path = "/EM/api/account/company";
            return MakeApiCall<bool>(HttpMethod.Post, path, companyId.ToString());
        }

        public bool ChooseRole(int roleID)
        {
            string path = "/EM/api/account/role";
            return MakeApiCall<bool>(HttpMethod.Post, path, roleID.ToString());
        }

        public void ChooseProxyCompany(decimal companyId)
        {
            string path = "/EM/api/account/proxy/company";
            MakeApiCall<string>(HttpMethod.Post, path, companyId.ToString());
        }

        public void ChooseProxyEquityHolder(decimal equityHolderId)
        {
            string path = "/EM/api/account/proxy/equityholder";
            MakeApiCall<string>(HttpMethod.Post, path, equityHolderId.ToString());
        }

        #endregion

        #region AccountingController

        public List<FiscalPeriod> GetFiscalPeriods()
        {
            string path = $"/EM/api/accounting/fiscalperiods";
            return MakeApiCall<List<FiscalPeriod>, List<FiscalPeriodDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateFiscalPeriod(FiscalPeriod fiscalPeriod)
        {
            string path = $"/EM/api/accounting/fiscalperiods";
            return MakeApiCall<SaveResult, SaveResult, FiscalPeriod, FiscalPeriodDTO>(HttpMethod.Post, path, fiscalPeriod);
        }

        public SaveResult DeleteFiscalPeriod(int id)
        {
            string path = $"/EM/api/accounting/fiscalperiods/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateTaxEntity(TaxEntity model)
        {
            string path = "/EM/api/accounting/taxentities";
            return MakeApiCall<SaveResult, SaveResult, TaxEntity, TaxEntityDTO>(HttpMethod.Post, path, model);
        }

        public List<TaxEntity> GetTaxEntities()
        {
            string path = "/EM/api/accounting/taxentities";
            return MakeApiCall<List<TaxEntity>, List<TaxEntityDTO>>(HttpMethod.Get, path);
        }

        public SaveResult DeleteTaxEntity(int id)
        {
            string path = $"/EM/api/accounting/taxentities/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateForfeiturePercentage(ForfeiturePercentage model)
        {
            string path = "/EM/api/accounting/forfeiturepercentages";
            return MakeApiCall<SaveResult, SaveResult, ForfeiturePercentage, ForfeiturePercentageDTO>(HttpMethod.Post, path, model);
        }

        public List<ForfeiturePercentage> GetForfeiturePercentages()
        {
            string path = "/EM/api/accounting/forfeiturepercentages";
            return MakeApiCall<List<ForfeiturePercentage>, List<ForfeiturePercentageDTO>>(HttpMethod.Get, path);
        }

        public ForfeiturePercentage GetForfeiturePercentage(int id)
        {
            string path = $"/EM/api/accounting/forfeiturepercentages/{id}";
            return MakeApiCall<ForfeiturePercentage, ForfeiturePercentageDTO>(HttpMethod.Get, path);
        }

        public SaveResult DeleteForfeiturePercentage(int id)
        {
            string path = $"/EM/api/accounting/forfeiturepercentages/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }


        public List<PricingTermExpectedLife> GetExpectedLives()
        {
            string path = $"/EM/api/accounting/expectedlives";
            return MakeApiCall<List<PricingTermExpectedLife>, List<PricingTermExpectedLifeDTO>>(HttpMethod.Get, path);
        }

        public PricingTermExpectedLife GetExpectedLife(int id)
        {
            string path = $"/EM/api/accounting/expectedlives/{id}";
            return MakeApiCall<PricingTermExpectedLife, PricingTermExpectedLifeDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateExpectedLife(PricingTermExpectedLife expectedLife)
        {
            string path = $"/EM/api/accounting/expectedlives";
            return MakeApiCall<SaveResult, SaveResult, PricingTermExpectedLife, PricingTermExpectedLifeDTO>(HttpMethod.Post, path, expectedLife);
        }

        public SaveResult UpdateExpectedLife(int id, PricingTermExpectedLife expectedLife)
        {
            string path = $"/EM/api/accounting/expectedlives/{id}";
            return MakeApiCall<SaveResult, SaveResult, PricingTermExpectedLife, PricingTermExpectedLifeDTO>(HttpMethod.Put, path, expectedLife);
        }

        public SaveResult DeleteExpectedLife(int id)
        {
            string path = $"/EM/api/accounting/expectedlives/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<VolatilityRate> GetVolatilityRates()
        {
            string path = $"/EM/api/accounting/volatilityrates";
            return MakeApiCall<List<VolatilityRate>, List<VolatilityRateDTO>>(HttpMethod.Get, path);
        }

        public VolatilityRate GetVolatilityRate(int companyId, DateTime asOfDate)
        {
            string path = $"/EM/api/accounting/volatilityrates/0?securityId={companyId}&asOfDate={asOfDate:yyyy-MM-ddTHH:mm:ssZ}";
            return MakeApiCall<VolatilityRate, VolatilityRateDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateVolatilityRate(VolatilityRate volatilityRate)
        {
            string path = $"/EM/api/accounting/volatilityrates";
            return MakeApiCall<SaveResult, SaveResult, VolatilityRate, VolatilityRateDTO>(HttpMethod.Post, path, volatilityRate);
        }

        public SaveResult UpdateVolatilityRate(VolatilityRate volatilityRate)
        {
            string path = $"/EM/api/accounting/volatilityrates/{volatilityRate.Id}";
            return MakeApiCall<SaveResult, SaveResult, VolatilityRate, VolatilityRateDTO>(HttpMethod.Put, path, volatilityRate);
        }

        public SaveResult DeleteVolatilityRate(int id)
        {
            string path = $"/EM/api/accounting/volatilityrates/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<PeerGroupVolatility> GetPeerGroupVolatilityRates()
        {
            string path = $"/EM/api/accounting/peergroupvolatilities";
            return MakeApiCall<List<PeerGroupVolatility>, List<PeerGroupVolatilityDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreatePeerGroupVolatility(PeerGroupVolatility peerGroupVolatility)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities";
            return MakeApiCall<SaveResult, SaveResult, PeerGroupVolatility, PeerGroupVolatilityDTO>(HttpMethod.Post, path, peerGroupVolatility);
        }

        public SaveResult UpdatePeerGroupVolatility(PeerGroupVolatility peerGroupVolatility)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities";
            return MakeApiCall<SaveResult, SaveResult, PeerGroupVolatility, PeerGroupVolatilityDTO>(HttpMethod.Put, path, peerGroupVolatility);
        }

        public SaveResult DeletePeerGroupVolatility(int id)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<PeerGroupProfile> GetPeerGroupProfile()
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/peergroupprofile";
            return MakeApiCall<List<PeerGroupProfile>, List<PeerGroupProfileDTO>>(HttpMethod.Get, path);
        }

        public SaveResult UpdatePeerGroupProfile(PeerGroupProfile peerGroupProfile)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/peergroupprofile";
            return MakeApiCall<SaveResult, SaveResult, PeerGroupProfile, PeerGroupProfileDTO>(HttpMethod.Put, path, peerGroupProfile);
        }

        public SaveResult UpdatePeerGroupProfile(int peerGroupProfileId, decimal tickerWeightingPercent)
        {
            var profile = new PeerGroupProfile
            {
                Id = peerGroupProfileId,
                PeerGroupCalcTicker = new PeerGroupCalcTicker
                {
                    TickerWeightingPercent = tickerWeightingPercent
                }
            };
            return UpdatePeerGroupProfile(profile);
        }

        public SaveResult AddProfileTicker(PeerGroupCalcTicker peerGroupCalcTicker)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/peergroupprofile/addticker";
            return MakeApiCall<SaveResult, SaveResult, PeerGroupCalcTicker, PeerGroupCalcTickerDTO>(HttpMethod.Post, path, peerGroupCalcTicker);
        }

        public SaveResult AddProfileTicker(string stockExchange, string tickerSymbol)
        {
            PeerGroupCalcTicker ticker = new PeerGroupCalcTicker()
            {
                StockExchange = stockExchange,
                TickerSymbol = tickerSymbol
            };
            return AddProfileTicker(ticker);
        }

        public SaveResult DeletePeerGroupProfileTicker(int id)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/peergroupprofile/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<PeerGroupTickerPrice> GetPeerGroupVolatilityTickerPrices(int id)
        {
            string path = $"/EM/api/accounting/peergroupvolatilities/{id}/prices";
            return MakeApiCall<List<PeerGroupTickerPrice>, List<PeerGroupTickerPriceDTO>>(HttpMethod.Get, path);
        }

        public List<ExpectedPerformanceFactor> GetExpectedVestPerformanceFactors()
        {
            string path = "/EM/api/accounting/expectedperformancefactors";
            return MakeApiCall<List<ExpectedPerformanceFactor>, List<ExpectedPerformanceFactorDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateExpectedPerformanceFactor(ExpectedPerformanceFactor model)
        {
            string path = "/EM/api/accounting/expectedperformancefactors";
            return MakeApiCall<SaveResult, SaveResult, ExpectedPerformanceFactor, ExpectedPerformanceFactorDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteExpectedPerformanceFactor(int id)
        {
            string path = $"/EM/api/accounting/expectedperformancefactors/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public List<EVFPerformanceFactor> GetEvfPerformanceFactors()
        {
            string path = "/EM/api/accounting/expectedvestfactors";
            return MakeApiCall<List<EVFPerformanceFactor>, List<EVFPerformanceFactorDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateEvfPerformanceFactor(EVFPerformanceFactor model)
        {
            string path = "/EM/api/accounting/expectedvestfactors";
            return MakeApiCall<SaveResult, SaveResult, EVFPerformanceFactor, EVFPerformanceFactorDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEvfPerformanceFactor(int id)
        {
            string path = $"/EM/api/accounting/expectedvestfactors/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        #endregion // AccountingController

        #region AwardController

        public List<PerformanceCycleParameter> GetPerformanceCycleParameters()
        {
            string path = "/EM/api/award/perfcycles";
            return MakeApiCall<List<PerformanceCycleParameter>, List<PerformanceCycleParameterDTO>>(HttpMethod.Get, path);
        }

        public PerformanceCycleParameter GetPerformanceCycleParameter(int id)
        {
            string path = $"/EM/api/award/perfcycles/{id}";
            return MakeApiCall<PerformanceCycleParameter, PerformanceCycleParameterDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreatePerformanceCycleParameter(PerformanceCycleParameter performanceCycle)
        {
            string path = "/EM/api/award/perfcycles";
            return MakeApiCall<SaveResult, SaveResult, PerformanceCycleParameter, PerformanceCycleParameterDTO>(HttpMethod.Post, path, performanceCycle);
        }

        public SaveResult UpdatePerformanceCycleParameter(PerformanceCycleParameter performanceCycle)
        {
            string path = $"/EM/api/award/perfcycles/{performanceCycle.Id}/detail";
            return MakeApiCall<SaveResult, SaveResult, PerformanceCycleParameter, PerformanceCycleParameterDTO>(HttpMethod.Put, path, performanceCycle);
        }

        public SaveResult DeletePerformanceCycleParameter(int id)
        {
            string path = "/EM/api/award/perfcycles/" + id;
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public VestingTemplate GetVestingTemplate(int id)
        {
            string path = $"/EM/api/award/vestingtemplates/detail/{id}";
            var dto = MakeRawApiCall<MetaData<VestingTemplateDTO>>(HttpMethod.Get, path);
            return Mapper.Map<VestingTemplate>(dto.Data);
        }

        public List<VestingTemplate> GetVestingTemplates()
        {
            string path = "/EM/api/award/vestingtemplates";
            return MakeApiCall<List<VestingTemplate>, List<VestingTemplateDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SaveVestingTemplate(VestingTemplate vestingTemplate, bool recalculate)
        {
            string path = $"/EM/api/award/vestingtemplates/save?recalculate={recalculate}";
            return MakeApiCall<SaveResult, SaveResult, VestingTemplate, VestingTemplateDTO>(HttpMethod.Post, path, vestingTemplate);
        }

        public SaveResult DeleteVestingTemplate(int id)
        {
            string path = $"/EM/api/award/vestingtemplates/{id}/vestingtemplate";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }


        public List<BaseAward> GetAllAwards(Dictionary<string, List<string>> filters = null)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            string path = $"/EM/api/awards?filters={filtersUriParameter}&page=1&pageSize={int.MaxValue}&awardsLoaded=0&grantsLoaded=0&loadAll=true";
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, path);
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            var awardsString = response.Content.ReadAsStringAsync().Result;
            var awardsJson = (JArray)JObject.Parse(awardsString).Property("data").Value;
            return awardsJson.Select(t => (BaseAward)Mapper.Map<BaseAwardSlice>(t.ToObject<BaseAwardDTO>())).ToList();
        }

        private EntityType GetAward<EntityType, EntityDTOType>(int id, string subpath)
            where EntityType : class
            where EntityDTOType : BaseAwardDTO
        {
            string path = $"/EM/api/award/{subpath}/{id}";
            return MakeApiCall<EntityType, EntityDTOType>(HttpMethod.Get, path);
        }

        private SaveResult CreateAward<EntityType, EntityDTOType>(EntityType award, string subpath)
            where EntityType : BaseAward
            where EntityDTOType : BaseAwardDTO
        {
            string path = $"/EM/api/award/{subpath}";
            var result = MakeApiCall<SaveResult, SaveResult, List<EntityType>, List<EntityDTOType>>(HttpMethod.Post, path, new List<EntityType> { award });
            if (result.Successful)
            {
                award.Id = Enumerable.First<int>(result.CreatedIds);
            }
            return result;
        }

        private SaveResult UpdateAward<EntityType, EntityDTOType>(EntityType award, string subpath)
            where EntityType : BaseAward
            where EntityDTOType : BaseAwardDTO
        {
            string path = $"/EM/api/award/{subpath}/{award.Id}";
            return MakeApiCall<SaveResult, SaveResult, EntityType, EntityDTOType>(HttpMethod.Put, path, award);
        }

        public EntityType GetAward<EntityType>(int id)
            where EntityType : BaseAward
        {
            if (typeof(EntityType) == typeof(ISO))
                return GetAward<ISO, ISODTO>(id, "options") as EntityType;
            else if (typeof(EntityType) == typeof(NQSO))
                return GetAward<NQSO, NQSODTO>(id, "options") as EntityType;
            else if (typeof(EntityType) == typeof(SSAR))
                return GetAward<SSAR, SSARDTO>(id, "options") as EntityType;
            else if (typeof(EntityType) == typeof(CSAR))
                return GetAward<CSAR, CSARDTO>(id, "options") as EntityType;
            else if (typeof(EntityType) == typeof(PNQ))
                return GetAward<PNQ, PNQDTO>(id, "perfoptions") as EntityType;
            else if (typeof(EntityType) == typeof(RSU))
                return GetAward<RSU, RSUDTO>(id, "rs") as EntityType;
            else if (typeof(EntityType) == typeof(RSA))
                return GetAward<RSA, RSADTO>(id, "rs") as EntityType;
            else if (typeof(EntityType) == typeof(RSP))
                return GetAward<RSP, RSPDTO>(id, "rs") as EntityType;
            else if (typeof(EntityType) == typeof(CRSU))
                return GetAward<CRSU, CRSUDTO>(id, "rs") as EntityType;
            else if (typeof(EntityType) == typeof(CPSUB))
                return GetAward<CPSUB, CPSUBDTO>(id, "perfrs") as EntityType;
            else if (typeof(EntityType) == typeof(CPSUM))
                return GetAward<CPSUM, CPSUMDTO>(id, "perfrs") as EntityType;
            else if (typeof(EntityType) == typeof(PSSB))
                return GetAward<PSSB, PSSBDTO>(id, "perfrs") as EntityType;
            else if (typeof(EntityType) == typeof(PSSM))
                return GetAward<PSSM, PSSMDTO>(id, "perfrs") as EntityType;
            else if (typeof(EntityType) == typeof(PSUB))
                return GetAward<PSUB, PSUBDTO>(id, "perfrs") as EntityType;
            else if (typeof(EntityType) == typeof(PSUM))
                return GetAward<PSUM, PSUMDTO>(id, "perfrs") as EntityType;

            throw new ArgumentException("Unsupported award type: " + typeof(EntityType).FullName);
        }

        // TODO: Rewrite the following three methods to make only one request to the server.

        public StockOption GetStockOption(int id)
        {
            var dto = GetAward<StockOptionDTO, StockOptionDTO>(id, "options");
            switch (ReverseAwardEnumMapping.MapAwardType(dto.AwardType))
            {
                case AwardType.ISO:
                    return GetAward<ISO>(id);
                case AwardType.NQSO:
                    return GetAward<NQSO>(id);
                case AwardType.SSAR:
                    return GetAward<SSAR>(id);
                case AwardType.CSAR:
                    return GetAward<CSAR>(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + dto.AwardType);
            }
        }

        public PerformanceStockOption GetPerformanceStockOption(int id)
        {
            var dto = GetAward<PerformanceStockOptionDTO, PerformanceStockOptionDTO>(id, "perfoptions");
            switch (ReverseAwardEnumMapping.MapAwardType(dto.AwardType))
            {
                case AwardType.PNQ:
                    return GetAward<PNQ>(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + dto.AwardType);
            }
        }

        public RestrictedAward GetRestrictedAward(int id)
        {
            var dto = GetAward<RestrictedAwardDTO, RestrictedAwardDTO>(id, "rs");
            switch (ReverseAwardEnumMapping.MapAwardType(dto.AwardType))
            {
                case AwardType.RSU:
                    return GetAward<RSU>(id);
                case AwardType.RSP:
                    return GetAward<RSP>(id);
                case AwardType.RSA:
                    return GetAward<RSA>(id);
                case AwardType.CRSU:
                    return GetAward<CRSU>(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + dto.AwardType);
            }
        }

        public PerformanceRestrictedAward GetPerformanceRestrictedAward(int id)
        {
            var dto = GetAward<PerformanceRestrictedAwardDTO, PerformanceRestrictedAwardDTO>(id, "perfrs");
            switch (ReverseAwardEnumMapping.MapAwardType(dto.AwardType))
            {
                case AwardType.CPSUB:
                    return GetAward<CPSUB>(id);
                case AwardType.CPSUM:
                    return GetAward<CPSUM>(id);
                case AwardType.PSSB:
                    return GetAward<PSSB>(id);
                case AwardType.PSSM:
                    return GetAward<PSSM>(id);
                case AwardType.PSUB:
                    return GetAward<PSUB>(id);
                case AwardType.PSUM:
                    return GetAward<PSUM>(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + dto.AwardType);
            }
        }

        public IAward GetAward(AwardType awardType, int id)
        {
            switch (awardType)
            {
                case AwardType.ISO:
                    return GetAward<ISO>(id);
                case AwardType.NQSO:
                    return GetAward<NQSO>(id);
                case AwardType.SSAR:
                    return GetAward<SSAR>(id);
                case AwardType.CSAR:
                    return GetAward<CSAR>(id);
                case AwardType.PNQ:
                    return GetAward<PNQ>(id);
                case AwardType.RSU:
                    return GetAward<RSU>(id);
                case AwardType.RSP:
                    return GetAward<RSP>(id);
                case AwardType.RSA:
                    return GetAward<RSA>(id);
                case AwardType.CRSU:
                    return GetAward<CRSU>(id);
                case AwardType.CPSUB:
                    return GetAward<CPSUB>(id);
                case AwardType.CPSUM:
                    return GetAward<CPSUM>(id);
                case AwardType.PSSB:
                    return GetAward<PSSB>(id);
                case AwardType.PSSM:
                    return GetAward<PSSM>(id);
                case AwardType.PSUB:
                    return GetAward<PSUB>(id);
                case AwardType.PSUM:
                    return GetAward<PSUM>(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + awardType.GetDescription());
            }
        }

        public SaveResult CreateAwardWithAutoNumber(IAward award)
        {
            switch (award.AwardType)
            {
                case AwardType.ISO:
                    return CreateAward<ISO, ISODTO>((ISO)award, "options/iso");
                case AwardType.NQSO:
                    return CreateAward<NQSO, NQSODTO>((NQSO)award, "options/nqso");
                case AwardType.SSAR:
                    return CreateAward<SSAR, SSARDTO>((SSAR)award, "options/ssar");
                case AwardType.CSAR:
                    return CreateAward<CSAR, CSARDTO>((CSAR)award, "options/csar");
                case AwardType.PNQ:
                    return CreateAward<PNQ, PNQDTO>((PNQ)award, "perfoptions/pnq");
                case AwardType.RSU:
                    return CreateAward<RSU, RSUDTO>((RSU)award, "rs/rsu");
                case AwardType.RSA:
                    return CreateAward<RSA, RSADTO>((RSA)award, "rs/rsa");
                case AwardType.RSP:
                    return CreateAward<RSP, RSPDTO>((RSP)award, "rs/rsp");
                case AwardType.CRSU:
                    return CreateAward<CRSU, CRSUDTO>((CRSU)award, "rs/crsu");
                case AwardType.CPSUB:
                    return CreateAward<CPSUB, CPSUBDTO>((CPSUB)award, "perfrs/cpsub");
                case AwardType.CPSUM:
                    return CreateAward<CPSUM, CPSUMDTO>((CPSUM)award, "perfrs/cpsum");
                case AwardType.PSSB:
                    return CreateAward<PSSB, PSSBDTO>((PSSB)award, "perfrs/pssb");
                case AwardType.PSSM:
                    return CreateAward<PSSM, PSSMDTO>((PSSM)award, "perfrs/pssm");
                case AwardType.PSUB:
                    return CreateAward<PSUB, PSUBDTO>((PSUB)award, "perfrs/psub");
                case AwardType.PSUM:
                    return CreateAward<PSUM, PSUMDTO>((PSUM)award, "perfrs/psum");
                default:
                    throw new ArgumentException("Unsupported award type: " + award.AwardType.GetDescription());
            }
        }

        public EntityType CreateAndGetAward<EntityType>(EntityType award, bool activate = false)
            where EntityType : IAward
        {
            SaveResult result = CreateAwardWithAutoNumber(award);
            result.CheckSuccess();

            var awardNumber = award.AwardNumber;
            if (!string.IsNullOrEmpty(awardNumber))
            {
                award = (EntityType)GetAward(award.AwardType, Enumerable.Single<int>(result.CreatedIds));
                award.AwardNumber = awardNumber;
                UpdateAward(award).CheckSuccess();
            }

            if (activate)
            {
                ActivatePendingAward(award.AwardType, award.Id).CheckSuccess();
            }

            return (EntityType)GetAward(award.AwardType, Enumerable.Single<int>(result.CreatedIds));
        }

        public SaveResult UpdateAward(IAward award)
        {
            switch (award.AwardType)
            {
                case AwardType.ISO:
                    return UpdateAward<ISO, ISODTO>((ISO)award, "options/iso");
                case AwardType.NQSO:
                    return UpdateAward<NQSO, NQSODTO>((NQSO)award, "options/nqso");
                case AwardType.SSAR:
                    return UpdateAward<SSAR, SSARDTO>((SSAR)award, "options/ssar");
                case AwardType.CSAR:
                    return UpdateAward<CSAR, CSARDTO>((CSAR)award, "options/csar");
                case AwardType.PNQ:
                    return UpdateAward<PNQ, PNQDTO>((PNQ)award, "perfoptions/pnq");
                case AwardType.RSU:
                    return UpdateAward<RSU, RSUDTO>((RSU)award, "rs/rsu");
                case AwardType.RSA:
                    return UpdateAward<RSA, RSADTO>((RSA)award, "rs/rsa");
                case AwardType.RSP:
                    return UpdateAward<RSP, RSPDTO>((RSP)award, "rs/rsp");
                case AwardType.CRSU:
                    return UpdateAward<CRSU, CRSUDTO>((CRSU)award, "rs/crsu");
                case AwardType.CPSUB:
                    return UpdateAward<CPSUB, CPSUBDTO>((CPSUB)award, "perfrs/cpsub");
                case AwardType.CPSUM:
                    return UpdateAward<CPSUM, CPSUMDTO>((CPSUM)award, "perfrs/cpsum");
                case AwardType.PSSB:
                    return UpdateAward<PSSB, PSSBDTO>((PSSB)award, "perfrs/pssb");
                case AwardType.PSSM:
                    return UpdateAward<PSSM, PSSMDTO>((PSSM)award, "perfrs/pssm");
                case AwardType.PSUB:
                    return UpdateAward<PSUB, PSUBDTO>((PSUB)award, "perfrs/psub");
                case AwardType.PSUM:
                    return UpdateAward<PSUM, PSUMDTO>((PSUM)award, "perfrs/psum");
                default:
                    throw new ArgumentException("Unsupported award type: " + award.AwardType.GetDescription());
            }
        }

        public SaveResult DeleteStockOption(int id)
        {
            string path = $"/EM/api/award/options/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeletePerformanceStockOption(int id)
        {
            string path = $"/EM/api/award/perfoptions/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeleteRestrictedAward(int id)
        {
            string path = $"/EM/api/award/rs/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeletePerformanceRestrictedAward(int id)
        {
            string path = $"/EM/api/award/perfrs/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeleteAward(AwardType awardType, int id)
        {
            string awardTypeRoute;
            switch (awardType)
            {
                case AwardType.ISO:
                case AwardType.NQSO:
                case AwardType.SSAR:
                case AwardType.CSAR:
                    awardTypeRoute = "options";
                    break;
                case AwardType.PNQ:
                    awardTypeRoute = "perfoptions";
                    break;
                case AwardType.RSU:
                case AwardType.RSA:
                case AwardType.RSP:
                case AwardType.CRSU:
                    awardTypeRoute = "rs";
                    break;
                case AwardType.CPSUB:
                case AwardType.CPSUM:
                case AwardType.PSSB:
                case AwardType.PSSM:
                case AwardType.PSUB:
                case AwardType.PSUM:
                    awardTypeRoute = "perfrs";
                    break;
                default:
                    throw new ArgumentException("Unsupported award type: " + awardType.GetDescription());
            }

            string path = $"/EM/api/award/{awardTypeRoute}/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }


        public SaveResult ActivatePendingOption(int id)
        {
            string path = $"/EM/api/award/options/{id}/activate";
            return MakeApiCall<SaveResult>(HttpMethod.Put, path);
        }

        public SaveResult ActivatePendingRS(int id)
        {
            string path = $"/EM/api/award/rs/{id}/activate";
            return MakeApiCall<SaveResult>(HttpMethod.Put, path);
        }

        public SaveResult ActivatePendingAward(AwardType awardType, int id)
        {
            switch (awardType)
            {
                case AwardType.ISO:
                case AwardType.NQSO:
                case AwardType.SSAR:
                case AwardType.CSAR:
                case AwardType.PNQ:
                    return ActivatePendingOption(id);
                case AwardType.RSU:
                case AwardType.RSA:
                case AwardType.RSP:
                case AwardType.CRSU:
                case AwardType.CPSUB:
                case AwardType.CPSUM:
                case AwardType.PSSB:
                case AwardType.PSSM:
                case AwardType.PSUB:
                case AwardType.PSUM:
                    return ActivatePendingRS(id);
                default:
                    throw new ArgumentException("Unsupported award type: " + awardType.GetDescription());
            }
        }

        public string AdjustISO422(int id)
        {
            string path = $"/EM/api/award/options/{id}/iso422adjust";
            return (string)MakeApiCall<PrimitiveDTO>(HttpMethod.Put, path).Value;
        }

        public SaveResult ModifyVestingSchedule(VestingSchedule schedule)
        {
            string path = "/EM/api/award/vestingschedules/modify";
            return MakeApiCall<SaveResult, SaveResult, VestingSchedule, VestingScheduleDTO>(HttpMethod.Post, path, schedule);
        }

        public SaveResult ModifyVestingSegments(AwardType awardType, int awardId, IEnumerable<VestingScheduleSegment> segments)
        {
            var award = GetAward(awardType, awardId);
            var schedule = award.VestingSchedules.Last();
            schedule.VestingSegments = segments.ToList();
            return ModifyVestingSchedule(schedule);
        }

        public SaveResult CancelStockOption(int id, DateTime date)
        {
            string path = $"/EM/api/award/options/{id}/cancel";
            return MakeApiCall<SaveResult>(HttpMethod.Put, path, $"\"{date:yyyy-MM-ddTHH:mm:ssZ}\"");
        }


        public List<OptionExercise> GetExercisesForOption(int optionId)
        {
            string path = $"/EM/api/award/options/{optionId}/exercises";
            return MakeApiCall<List<OptionExercise>, List<OptionExerciseDTO>>(HttpMethod.Get, path);
        }

        /// <summary>
        /// Gets security transactions for a given award
        /// </summary>
        public List<SecurityTransaction> GetSecurityTransactions(int id)
        {
            string path = $"/em/api/award/rs/{id}/securitytransactions";
            return MakeApiCall<List<SecurityTransaction>, List<SecurityTransactionDTO>>(HttpMethod.Get, path);
        }

        #endregion

        #region BrokerController
        #endregion

        #region CommunicationController

        public List<Notification> GetNotificationMessages()
        {
            string path = $"/em/api/communication/notificationcenter/notifications";
            return MakeApiCall<List<Notification>, List<NotificationDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SaveNotificationMessage(Notification notification)
        {
            string path = $"/em/api/communication/notificationcenter/notification";
            return MakeApiCall<SaveResult, SaveResult, Notification, NotificationDTO>(HttpMethod.Post, path, notification);
        }

        public SaveResult DeleteNotificationMessagee(int notificationListId)
        {
            string path = $"/em/api/communication/notificationcenter/notification/{notificationListId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public GrantPackage GetGrantPackageDetails(int id)
        {
            string path = $"/EM/api/communication/ogc/grantpackagedetails/{id}";
            var dto = MakeRawApiCall<MetaData<GrantPackageDTO>>(HttpMethod.Get, path);
            return Mapper.Map<GrantPackage>(dto.Data);
        }

        public GrantPackageCodeOption GetGrantPackageCodes()
        {
            string path = $"/EM/api/communication/ogc/options";
            return MakeApiCall<GrantPackageCodeOption, GrantPackageCodeOptionDTO>(HttpMethod.Get, path);
        }

        public byte[] GetOgcDocument(int documentId, AwardType awardType, int grantId, bool viewGrantPackage)
        {
            string path = $"/EM/api/communication/ogc/{documentId}/file?grantType={awardType.GetDescription()}&grantId={grantId}&viewGrantPackage={viewGrantPackage}";
            return DownloadFile(path);
        }

        public SaveResult UpdateGrantActionStatusForOption(int grantId, GrantActionStatus status, SpecialInstructions specialInstructions)
        {
            string path = $"/EM/api/communication/ogc/option/actionStatus/{grantId}?statusCode={(int)status}";
            var payload = new Dictionary<string, string> { { "specialInstructionsCode", specialInstructions.GetDescription() } };
            return MakeApiCall<SaveResult, SaveResult, Dictionary<string, string>, Dictionary<string, string>>(HttpMethod.Put, path, payload);
        }

        public SaveResult ReleaseGrantPackageToParticipants(int id)
        {
            string path = $"/EM/api/communication/ogc/grantpackagecode/release/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Put, path);
        }

        public SaveResult UnreleaseGrantPackageToParticipants(int id)
        {
            string path = $"/EM/api/communication/ogc/grantpackagecode/unrelease/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Put, path);
        }

        #endregion // CommunicationController

        #region CompanyController

        public SaveResult CreateCompany(Company company)
        {
            string path = "/EM/api/company";
            return MakeApiCall<MetaData<SaveResult>, MetaData<SaveResult>, Company, CompanyDTO>(HttpMethod.Post, path, company).Data;
        }

        public SaveResult DeleteCompany(int companyId)
        {
            string path = $"/EM/api/company/{companyId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public Company GetCompany(int id)
        {
            string path = $"/EM/api/company/{id}";
            return MakeApiCall<Company, CompanyDTO>(HttpMethod.Get, path);
        }

        public CompanyOptions GetCompanyOptions(int id)
        {
            string path = $"/EM/api/company/{id}/options";
            return MakeApiCall<CompanyOptions, CompanyOptionsDTO>(HttpMethod.Get, path);
        }

        public SaveResult UpdateCompany(Company company)
        {
            string path = $"/EM/api/company";
            return MakeApiCall<SaveResult, SaveResult, Company, CompanyDTO>(HttpMethod.Put, path, company);
        }

        #endregion

        #region ConnectorController

        public List<FilterConfigurationDTO> EsppGetExportFilter(int connectorId)
        {
            string path = $"/em/api/connector/espp/{connectorId}/exportfilter/list";
            return MakeApiCall<List<FilterConfigurationDTO>, List<FilterConfigurationDTO>>(HttpMethod.Get, path);
        }

        /// <summary>
        /// Deletes the file filters from the company connector 
        /// </summary>
        /// <param name="connectorId">broker id</param>
        /// <param name="filterIds">IDs to delete</param>
        /// <returns></returns>
        public SaveResult EsppDeleteExportFilter(int connectorId, params int[] filterIds)
        {
            var query = string.Join("&", filterIds.Select((id, index) => $"{index}={id}"));
            string path = $"/em/api/connector/espp/{connectorId}/exportfilter/delete?{query}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        #endregion

        #region DividendController

        public SaveResult CreateDividendEquivalent(DEU deu)
        {
            string path = $"/EM/api/dividends/dividendequivalent";
            return MakeApiCall<SaveResult, SaveResult, DEU, DEUDTO>(HttpMethod.Post, path, deu);
        }

        public SaveResult DeleteDividendEquivalent(int id)
        {
            string path = $"/EM/api/dividends/{id}/dividendequivalent";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<DividendTransaction> GetDividendEquivalentPreview(DEU deu)
        {
            string path = $"/EM/api/dividends/dividendequivalents/preview";
            return MakeApiCall<List<DividendTransaction>, List<DividendTransactionDTO>, DEU, DEUDTO>(HttpMethod.Post, path, deu);
        }

        public DEU GetDividendEquivalent(int id)
        {
            string path = $"/EM/api/dividends/{id}/dividendequivalent";
            return MakeApiCall<DEU, DEUDTO>(HttpMethod.Get, path);
        }

        public List<DEU> GetDividendEquivalents()
        {
            string path = $"/EM/api/dividends/dividendequivalents";
            return MakeApiCall<List<DEU>, List<DEUDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateDividend(Dividend deu)
        {
            string path = $"/EM/api/dividends/dividend";
            return MakeApiCall<SaveResult, SaveResult, Dividend, DividendDTO>(HttpMethod.Post, path, deu);
        }

        public SaveResult DeleteDividend(int id)
        {
            string path = $"/EM/api/dividends/{id}/dividend";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<DividendTransaction> GetDividendPreview(Dividend deu)
        {
            string path = $"/EM/api/dividends/preview";
            return MakeApiCall<List<DividendTransaction>, List<DividendTransactionDTO>, Dividend, DividendDTO>(HttpMethod.Post, path, deu);
        }

        public Dividend GetDividend(int id)
        {
            string path = $"/EM/api/dividends/{id}/dividend";
            return MakeApiCall<Dividend, DividendDTO>(HttpMethod.Get, path);
        }

        public List<Dividend> GetDividends()
        {
            string path = $"/EM/api/dividends";
            return MakeApiCall<List<Dividend>, List<DividendDTO>>(HttpMethod.Get, path);
        }

        #endregion // DividendController

        #region DocumentController

        public List<Document> GetAllDocuments()
        {
            string path = "/EM/api/documents";
            return MakeApiCall<List<Document>, List<DocumentDTO>>(HttpMethod.Get, path);
        }

        public Document GetDocumentDetails(int documentId)
        {
            string path = $"/EM/api/documents/{documentId}";
            var dto = MakeRawApiCall<MetaData<DocumentDTO>>(HttpMethod.Get, path);
            return Mapper.Map<Document>(dto.Data);
        }

        public SaveResult DeleteDocument(int documentId)
        {
            string path = $"/EM/api/documents/{documentId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateDocument(Document document, string pathToFile, string contentType)
        {
            return UpdateDocument(document, pathToFile, contentType, true);
        }

        public SaveResult UpdateDocument(Document document, string pathToFile, string contentType)
        {
            return UpdateDocument(document, pathToFile, contentType, false);
        }

        private SaveResult UpdateDocument(Document document, string pathToFile, string contentType, bool isNew)
        {
            int documentId = isNew ? 0 : document.Id;
            string path = $"/EM/api/documents/{documentId}/upload";
            var request = new HttpRequestMessage(HttpMethod.Post, path);
            var content = new MultipartFormDataContent();

            var json = JsonConvert.SerializeObject(Mapper.Map<DocumentDTO>(document), jsonSerializerSettings);
            var modelContent = new StringContent(json, Encoding.UTF8, "application/json");
            modelContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "model"
            };
            content.Add(modelContent);

            var fileContent = new ByteArrayContent(File.ReadAllBytes(pathToFile));
            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "file",
                FileName = Path.GetFileName(pathToFile)
            };
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            content.Add(fileContent);

            request.Content = content;
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsAsync<SaveResult>().Result;
        }

        public Dictionary<string, Dictionary<int, string>> GetAvailableDocumentOptions()
        {
            string path = $"/EM/api/documents/options";
            return MakeApiCall<Dictionary<string, Dictionary<int, string>>, Dictionary<string, Dictionary<int, string>>>(HttpMethod.Get, path);
        }

        public Dictionary<int, string> GetAvailableDocumentCategories()
        {
            return GetAvailableDocumentOptions()["categories"];
        }

        #endregion // DocumentController

        #region EquityHolderController

        public List<EquityHolder> GetEquityHolders()
        {
            int pageSize = 100;
            string asOfDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            var result = new List<EquityHolder>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/equityholders?asOfDate={asOfDate}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<EquityHolder>, List<EquityHolderDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public EquityHolder GetEquityHolderByCode(string equityHolderCode)
        {
            int pageSize = 999999;
            string asOfDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            string filtersUriParameter = Uri.EscapeDataString($"{{equityHolderCode:['{equityHolderCode}']}}");
            string path = $"/EM/api/equityholders?asOfDate={asOfDate}&page=1&pageSize={pageSize}&filters={filtersUriParameter}";

            var pageData = MakeApiCall<List<EquityHolder>, List<EquityHolderDTO>>(HttpMethod.Get, path);
            return pageData.Single(eh => eh.EquityHolderCode == equityHolderCode);
        }

        public EquityHolder GetEquityHolder(int id)
        {
            string asOfDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            string path = $"/EM/api/equityholder/{id}?asOfDate={asOfDate}";
            return MakeApiCall<EquityHolder, EquityHolderDTO>(HttpMethod.Get, path);
        }

        public SaveEquityHolderResult CreateEquityHolder(EquityHolder equityHolder)
        {
            string path = $"/EM/api/equityholder";
            return MakeApiCall<SaveEquityHolderResult, SaveEquityHolderResult, EquityHolder, EquityHolderDTO>(HttpMethod.Post, path, equityHolder);
        }

        public SaveEquityHolderResult UpdateEquityHolder(EquityHolder equityHolder)
        {
            string path = $"/EM/api/equityholder/{equityHolder.Id}";
            return MakeApiCall<SaveEquityHolderResult, SaveEquityHolderResult, EquityHolder, EquityHolderDTO>(HttpMethod.Put, path, equityHolder);
        }

        public SaveEquityHolderResult DeleteEquityHolder(int id)
        {
            string path = $"/EM/api/equityholder/{id}";
            return MakeApiCall<SaveEquityHolderResult>(HttpMethod.Delete, path);
        }

        public List<TaxWithholding> GetTaxWithholdingHistory(int id)
        {
            string path = $"/EM/api/equityholder/{id}/taxwithholding";
            return MakeApiCall<List<TaxWithholding>, List<TaxWithholdingDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SetTaxWithholdingHistory(int id, TaxWithholding withholding)
        {
            string path = $"/EM/api/equityholder/{id}/taxwithholding";
            return MakeApiCall<SaveResult, SaveResult, TaxWithholding, TaxWithholdingDTO>(HttpMethod.Post, path, withholding);
        }

        public SaveEquityHolderResult DeleteTaxWithholdingHistory(int withholdingId)
        {
            string path = $"/EM/api/equityholder/{withholdingId}/taxwithholding";
            return MakeApiCall<SaveEquityHolderResult>(HttpMethod.Delete, path);
        }

        public List<StockOption> GetExerciseableOptions(int equityHolderId)
        {
            string path = $"/EM/api/equityholder/{equityHolderId}/exercisableoptions";
            return MakeApiCall<List<StockOption>, List<StockOptionDTO>>(HttpMethod.Get, path);
        }

        #endregion

        #region ESPPController

        public List<ESPPPlan> GetEsppPlanList()
        {
            const string path = "/EM/api/espp/planslist";
            return MakeApiCall<List<ESPPPlanDTO>, List<ESPPPlanDTO>>(HttpMethod.Get, path).Select(x => new ESPPPlan
            {
                Id = x.Id,
                PlanNumber = x.PlanNumber,
                PlanName = x.PlanName
            }).ToList();
        }

        public ESPPPlan GetEsppPlan(int id)
        {
            string path = $"/EM/api/espp/planslist/detail/{id}";
            string reserveSharesPath = $"/EM/api/espp/planslist/detail/{id}/ReserveShares";
            string fmvDefinitionsPath = $"/EM/api/espp/planslist/detail/{id}/FMV";
            var plan = MakeApiCall<ESPPPlan, ESPPPlanDTO>(HttpMethod.Get, path);
            plan.PlanReserves = MakeApiCall<List<ESPPPlanReserve>, List<ESPPPlanReserveDTO>>(HttpMethod.Get, reserveSharesPath);
            plan.PlanFMVDefinitions = MakeApiCall<List<ESPPPlanFMVDefinition>, List<ESPPPlanFMVDefinitionDTO>>(HttpMethod.Get, fmvDefinitionsPath);
            return plan;
        }

        public SaveResult CreateEsppPlan(ESPPPlan plan)
        {
            const string path = "/EM/api/espp/planslist";
            return MakeApiCall<SaveResult, SaveResult, ESPPPlan, ESPPPlanDTO>(HttpMethod.Post, path, plan);
        }

        public SaveResult DeleteEsppPlan(int planId)
        {
            string path = $"/EM/api/espp/planslist/detail/{planId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult UpdateEsppPlan(int planId, ESPPPlan plan)
        {
            string path = $"/EM/api/espp/planslist/detail/{planId}";
            return MakeApiCall<SaveResult, SaveResult, ESPPPlan, ESPPPlanDTO>(HttpMethod.Put, path, plan);
        }

        public List<ESPPOfferingPeriod> GetOfferingPeriods()
        {
            var path = $"/EM/api/espp/offeringperiods";
            return MakeApiCall<List<ESPPOfferingPeriod>, List<ESPPOfferingPeriodDTO>>(HttpMethod.Get, path);
        }

        public List<ESPPOfferingPeriod> GetOfferingPeriodsByPlan(int planId)
        {
            var path = $"/EM/api/espp/offeringperiodsbyplan/{planId}";
            return MakeApiCall<List<ESPPOfferingPeriod>, List<ESPPOfferingPeriodDTO>>(HttpMethod.Get, path);
        }

        public ESPPOfferingPeriod GetOfferingPeriod(int id)
        {
            var path = $"/EM/api/espp/offeringperiods/{id}";
            var dto = MakeRawApiCall<MetaData<ESPPOfferingPeriodDTO>>(HttpMethod.Get, path);
            return Mapper.Map<ESPPOfferingPeriod>(dto.Data);
        }

        public ESPPOfferingPeriod GetOfferingPeriodByNumber(string number)
        {
            var path = $"/EM/api/espp/offeringperiods/bynumber?offeringPeriodNumber={Uri.EscapeDataString(number)}";
            return MakeApiCall<ESPPOfferingPeriod, ESPPOfferingPeriodDTO>(HttpMethod.Get, path);
        }

        public int? FindOfferingPeriodByNumber(string number)
        {
            var path = $"/EM/api/espp/offeringperiods";
            var offeringPeriods = MakeApiCall<List<ESPPOfferingPeriodDTO>, List<ESPPOfferingPeriodDTO>>(HttpMethod.Get, path);
            return offeringPeriods.FirstOrDefault(x => x.OfferingPeriodNumber == number)?.Id;
        }

        public SaveResult CreateOfferingPeriod(ESPPOfferingPeriod model)
        {
            var path = "/em/api/espp/offeringperiods";
            return MakeApiCall<SaveResult, SaveResult, ESPPOfferingPeriod, ESPPOfferingPeriodDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult UpdateOfferingPeriod(ESPPOfferingPeriod model)
        {
            var path = $"/em/api/espp/offeringperiods/{model.Id}";
            return MakeApiCall<SaveResult, SaveResult, ESPPOfferingPeriod, ESPPOfferingPeriodDTO>(HttpMethod.Put, path, model);
        }

        public SaveResult DeleteOfferingPeriod(int offeringPeriodId)
        {
            var path = $"/em/api/espp/offeringperiods/{offeringPeriodId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateEnrollmentPeriod(int offeringPeriodId, ESPPEnrollmentPeriod model)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollmentperiods";
            return MakeApiCall<SaveResult, SaveResult, ESPPEnrollmentPeriod, ESPPEnrollmentPeriodsDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEnrollmentPeriod(int offeringPeriodId, int enrollmentPeriodId)
        {
            var path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollmentperiods/{enrollmentPeriodId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<ESPPPurchasePeriod> GetPurchasePeriodsByOfferingPeriod(int offeringPeriodId)
        {
            var path = $"/EM/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods";
            return MakeApiCall<List<ESPPPurchasePeriod>, List<ESPPPurchasePeriodDTO>>(HttpMethod.Get, path);
        }

        public List<ESPPEnrollmentPeriod> GetEnrollmentPeriodsByOfferingPeriod(int offeringPeriodId)
        {
            var path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollmentperiods";
            return MakeApiCall<List<ESPPEnrollmentPeriod>, List<ESPPEnrollmentPeriodsDTO>>(HttpMethod.Get, path);
        }

        public ESPPEligibility GetEsppEligibility(int id)
        {
            var path = $"/em/api/espp/offeringperiods/esppeligibility/{id}";
            return MakeApiCall<ESPPEligibility, ESPPEligibilityDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateEligibility(ESPPEligibility model)
        {
            var path = "/em/api/espp/offeringperiods/esppeligibility";
            return MakeApiCall<SaveResult, SaveResult, ESPPEligibility, ESPPEligibilityDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEligibility(int id)
        {
            var path = $"/em/api/espp/offeringperiods/esppeligibility/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<ESPPElectionDTO> GetOfferingPeriodEnrollmentHistory(int offeringPeriodId, int enrollmentId)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollments/{enrollmentId}/history?filters=%7B%7D&pageNum=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<ESPPElectionDTO>, List<ESPPElectionDTO>>(HttpMethod.Get, path);
        }

        public ESPPEnrollment GetEnrollment(int offeringPeriodId, int id)
        {
            var path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollments?enrollmentId={id}&filters=%7B%7D&pageNum=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<ESPPEnrollment>, List<ESPPEnrollmentDTO>>(HttpMethod.Get, path).Single();
        }

        public SaveResult CreateEnrollment(int offeringPeriodId, ESPPEnrollment model)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollments";
            return MakeApiCall<SaveResult, SaveResult, ESPPEnrollment, ESPPEnrollmentDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEnrollment(int offeringPeriodId, int enrollmentId)
        {
            string path = $"/em/api/espp/offeringperiods/delete/enrollments";
            string payload = $"[\"{enrollmentId}\"]";
            return MakeApiCall<SaveResult>(HttpMethod.Post, path, payload);
        }

        public SaveResult AddMidcycleElection(int offeringPeriodId, int enrollmentId, ESPPElection model, string type = "midcycle", bool isDateChanged = true)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollments/{enrollmentId}/midcycleelection?isDateChanged={isDateChanged}&type={type}";
            return MakeApiCall<SaveResult, SaveResult, ESPPElection, ESPPElectionDTO>(HttpMethod.Post, path, model);
        }

        public List<EquityHolder> GetEnrollmentParticipantList(int offeringPeriodId, int enrollmentPeriodId)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollments/participantlist?enrollmentPeriodId={enrollmentPeriodId}";
            return MakeApiCall<List<EquityHolder>, List<EquityHolderDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SavePurchasePeriod(int offeringPeriodId, ESPPPurchasePeriod model)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{model.Id}";
            return MakeApiCall<SaveResult, SaveResult, ESPPPurchasePeriod, ESPPPurchasePeriodDTO>(HttpMethod.Put, path, model);
        }

        public List<ESPPContribution> GetPurchasePeriodContributions(int offeringPeriodId, int purchasePeriodId, Dictionary<string, List<string>> filters = null, string sort = "")
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            var result = new List<ESPPContribution>();
            int page = 1;
            while (true)
            {
                string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/contributions?filters={filtersUriParameter}&sort={sort}&pageNum={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<ESPPContribution>, List<ESPPContributionDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public SaveResult CreateContribution(int offeringPeriodId, int purchasePeriodId, ESPPContribution model)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/contributions";
            return MakeApiCall<SaveResult, SaveResult, ESPPContribution, ESPPContributionDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteContribution(int offeringPeriodId, int purchasePeriodId, int contributionId)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/contributions/{contributionId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<TempEnrollments> GetOfferingPeriodEnrollmentsList(int offeringPeriodId, Dictionary<string, List<string>> filters = null)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/enrollmentslist?filters={filtersUriParameter}&pageNum=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<TempEnrollments>, List<TempEnrollmentsDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateEspPayrollData(ESPPEquityholderPayrollData model)
        {
            string path = $"/EM/api/espp/salaries/detail";
            return MakeApiCall<SaveResult, SaveResult, ESPPEquityholderPayrollData, ESPPEquityholderPayrollDataDTO>(HttpMethod.Post, path, model);
        }

        public List<ESPPEquityholderPayrollData> GetEsppPayrollDataList(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<ESPPEquityholderPayrollData>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/espp/salaries?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<ESPPEquityholderPayrollData>, List<ESPPEquityholderPayrollDataDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public SaveResult DeleteEsppPayrollData(int payrollDataId)
        {
            string path = $"/em/api/espp/salaries/{payrollDataId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<ESPPDisposition> GetEsppDispositions(Dictionary<string, List<string>> filters = null)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            string path = $"/em/api/espp/dispositions?filters={filtersUriParameter}&page=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<ESPPDisposition>, List<ESPPDispositionDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateEsppDisposition(ESPPDisposition model)
        {
            string path = $"/em/api/espp/dispositions";
            return MakeApiCall<SaveResult, SaveResult, ESPPDisposition, ESPPDispositionDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEsppDisposition(int dispositionId)
        {
            string path = $"/em/api/espp/dispositions/{dispositionId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<ESPPDispositionPurchaseLot> GetEsppPurchaseLots(int eqhId, DateTime dispositionDt, int dispositionId = 0)
        {
            string path = $"/em/api/espp/dispositionLots?eqhId={eqhId}&dispositionDt={dispositionDt:s}Z&dispositionId={dispositionId}";
            return MakeApiCall<List<ESPPDispositionPurchaseLot>, List<ESPPDispositionPurchaseLotDTO>>(HttpMethod.Get, path);
        }

        public ESPPPurchasePeriod GetPurchasePeriodsByOfferingPeriodByPurchasePeriodId(int offeringPeriodId, int purchasePeriodId)
        {
            string path = "/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}";
            return MakeApiCall<ESPPPurchasePeriod, ESPPPurchasePeriodDTO>(HttpMethod.Get, path);
        }

        public List<ESPPPurchase> GetPurchasePeriodPurchases(int offeringPeriodId, int purchasePeriodId, int includetemptable, Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            var result = new List<ESPPPurchase>();
            int page = 1;
            while (true)
            {
                string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/purchases?filters={filtersUriParameter}&includetemptable={includetemptable}&pageNum={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<ESPPPurchase>, List<ESPPPurchaseDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public SaveResult DeletePurchase(int offeringPeriodId, int purchasePeriodId, int transactionId)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/purchases/{transactionId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreatePurchasePeriodPurchases(int planId, int offeringPeriodId, int purchasePeriodId, DateTime purchaseDate, decimal purchasePrice, bool isTrial, DateTime? settlementDate = null)
        {
            string path = $"/em/api/espp/offeringperiods/{offeringPeriodId}/purchaseperiods/{purchasePeriodId}/purchases" +
                $"?isTrial={(isTrial ? 1 : 0)}" +
                $"&planId={planId}" +
                $"&purchaseDate={purchaseDate:s}Z" +
                $"&purchasePrice={purchasePrice}";
            if (settlementDate.HasValue)
                path += $"&settlementDate={settlementDate:s}Z";

            return MakeApiCall<SaveResult>(HttpMethod.Post, path);
        }

        public SaveResult DeleteEntirePurchase(int purchasePeriodId)
        {
            string path = $"/EM/api/espp/offeringperiods/purchaseperiods/{purchasePeriodId}/purchases/entirepurchase";
            return MakeApiCall<SaveEquityHolderResult>(HttpMethod.Delete, path);
        }

        public List<ESPPTransactionsMoneyAmount> GetTransactionAmounts(Dictionary<string, List<string>> filters = null)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            string path = $"/em/api/espp/transactionAmounts?filters={filtersUriParameter}&pageNum=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<ESPPTransactionsMoneyAmount>, List<ESPPTransactionsMoneyAmountDTO>>(HttpMethod.Get, path);
        }

        public List<ESPPForfeitureExpPercent> GetEsppForfeiturePercentageList()
        {
            string path = "/em/api/espp/forfeiturepercentage";
            var dto = MakeRawApiCall<MetaData<List<ESPPForfeitureExpPercentDTO>>>(HttpMethod.Get, path);

            // Mapping from CompanyDTO to Company fails on objects returned by this call because of missing
            // FMVBasis values. The workaround is to remove the CompanyDTO references before mapping.
            foreach (var volatilityRate in dto.Data)
                volatilityRate.Company = null;

            return Mapper.Map<List<ESPPForfeitureExpPercent>>(dto.Data);
        }

        public SaveResult CreateEsppForfeiturePercentage(ESPPForfeitureExpPercent model)
        {
            const string path = "/em/api/espp/forfeiturepercentage";
            return MakeApiCall<SavePlanResult, SavePlanResult, ESPPForfeitureExpPercent, ESPPForfeitureExpPercentDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult UpdateEsppForfeiturePercentage(ESPPForfeitureExpPercent model, int forfeitureExpPctId)
        {
            string path = $"/em/api/espp/forfeiturepercentage/detail/{forfeitureExpPctId}";
            return MakeApiCall<SavePlanResult, SavePlanResult, ESPPForfeitureExpPercent, ESPPForfeitureExpPercentDTO>(HttpMethod.Put, path, model);
        }

        public SaveResult DeleteEsppforfeiturePercentage(int forfeitureExpPctId)
        {
            string path = $"/em/api/espp/forfeiturepercentage/{forfeitureExpPctId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public ESPPForfeitureExpPercent GetEsppForfeiturePercentage(int forfeiturepercentageId)
        {
            string path = $"/em/api/espp/forfeiturepercentage/detail/{forfeiturepercentageId}";
            return MakeApiCall<ESPPForfeitureExpPercent, ESPPForfeitureExpPercentDTO>(HttpMethod.Get, path);
        }

        public List<Notification> GetEsppWorkflowNotificationHistory(Dictionary<string, List<string>> filters = null, string sort = "")
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters ?? new Dictionary<string, List<string>>(), jsonSerializerSettings));
            var result = new List<Notification>();
            int page = 1;
            while (true)
            {
                string path = $"/em/api/espp/notifications/history/list?filters={filtersUriParameter}&sort={sort}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<Notification>, List<NotificationDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public List<ESPPVolatilityRate> GetEsppVolatilityRates()
        {
            string path = $"/EM/api/espp/volatilityrate";
            var dto = MakeRawApiCall<MetaData<List<ESPPVolatilityRateDTO>>>(HttpMethod.Get, path);

            // Mapping from ESPPPlanDTO to ESPPPlan fails on objects returned by this call because of missing
            // EsppPurchasePriceBasis values. The workaround is to remove the ESPPPlanDTO references before mapping.
            foreach (var volatilityRate in dto.Data)
                volatilityRate.EsppPlan = null;

            return Mapper.Map<List<ESPPVolatilityRate>>(dto.Data);
        }

        public SaveResult CreateEsppVolatilityRate(ESPPVolatilityRate model)
        {
            string path = $"/em/api/espp/volatilityrate";
            return MakeApiCall<SaveResult, SaveResult, ESPPVolatilityRate, ESPPVolatilityRateDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteEsppVolatilityRate(int id)
        {
            string path = $"/em/api/espp/volatilityrate/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public ESPPParticipantPortalConfig GetEsppParticipantPortal()
        {
            string path = "/em/api/espp/participantportal";
            return MakeApiCall<ESPPParticipantPortalConfig, ESPPParticipantPortalConfigDTO>(HttpMethod.Get, path);
        }

        public SaveResult UpdateParticipantPortal(ESPPParticipantPortalConfig model)
        {
            string path = "/em/api/espp/participantportal";
            return MakeApiCall<SaveResult, SaveResult, ESPPParticipantPortalConfig, ESPPParticipantPortalConfigDTO>(HttpMethod.Put, path, model);
        }

        #endregion

        #region LookupController

        public LookupCategoryDomain GetLookupCategory(int id)
        {
            string path = $"/EM/api/lookup/category/{id}";
            var dto = MakeRawApiCall<MetaData<LookupCategoryDTO>>(HttpMethod.Get, path);
            return Mapper.Map<LookupCategoryDomain>(dto.Data);
        }

        public LookupCategoryDomain GetLookupCategory(string category)
        {
            var id = GetLookupCategories().Single(x => x.Category == category).Id;
            return GetLookupCategory((int)id);
        }

        public List<LookupCategoryDomain> GetLookupCategories()
        {
            string path = $"/EM/api/lookup/categories";
            return MakeApiCall<List<LookupCategoryDomain>, List<LookupCategoryDTO>>(HttpMethod.Get, path);
        }

        public LookupCategoryValueDomain GetLookup(int id)
        {
            string path = $"/EM/api/lookup/detail/{id}";
            var dto = MakeRawApiCall<MetaData<LookupCategoryValueDTO>>(HttpMethod.Get, path);
            return Mapper.Map<LookupCategoryValueDomain>(dto.Data);
        }

        public LookupOptions GetLookupOptions()
        {
            string path = "/EM/api/lookup/options";
            return MakeApiCall<LookupOptions, LookupOptionsDTO>(HttpMethod.Get, path);
        }

        public SaveResult SaveLookup(LookupCategoryValueDomain lookup)
        {
            string path = $"/EM/api/lookup/detail";
            return MakeApiCall<SaveResult, SaveResult, LookupCategoryValueDomain, LookupCategoryValueDTO>(HttpMethod.Post, path, lookup);
        }

        public SaveResult DeleteLookup(int id)
        {
            string path = $"/EM/api/lookup/detail/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeleteAllLookups(int lookupId)
        {
            string path = $"/EM/api/lookup/details/{lookupId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        #endregion // LookupController

        #region PlanController
        public List<string> GetPlanNamesList()
        {
            const string path = "/EM/api/plan/names";
            return MakeApiCall<List<string>, List<string>>(HttpMethod.Get, path);
        }

        public List<StockIncentivePlan> GetPlanList()
        {
            const string path = "/EM/api/plan";
            return MakeApiCall<List<StockIncentivePlan>, List<StockIncentivePlanDTO>>(HttpMethod.Get, path);
        }

        public StockIncentivePlan GetPlan(int id)
        {
            string path = $"/EM/api/plan/detail/{id}";
            string reserveSharesPath = $"/EM/api/plan/detail/{id}/ReserveShares";
            string reserveShareParametersPath = $"/EM/api/plan/detail/{id}/ReserveShareParameters";
            var plan = MakeApiCall<StockIncentivePlan, StockIncentivePlanDTO>(HttpMethod.Get, path);
            plan.ReserveShares = MakeApiCall<List<ReserveShares>, List<ReserveSharesDTO>>(HttpMethod.Get, reserveSharesPath);
            plan.ReserveSharesParameters = MakeApiCall<List<ReserveSharesParameter>, List<ReserveSharesParameterDTO>>(HttpMethod.Get, reserveShareParametersPath);
            return plan;
        }

        public SavePlanResult CreatePlan(StockIncentivePlan plan)
        {
            const string path = "/EM/api/plan";
            return MakeApiCall<SavePlanResult, SavePlanResult, StockIncentivePlan, StockIncentivePlanDTO>(HttpMethod.Post, path, plan);
        }

        public SavePlanResult UpdatePlan(StockIncentivePlan plan)
        {
            string path = $"/EM/api/plan/detail/{plan.Id}";
            return MakeApiCall<SavePlanResult, SavePlanResult, StockIncentivePlan, StockIncentivePlanDTO>(HttpMethod.Put, path, plan);
        }

        public SaveResult DeletePlan(int planId)
        {
            string path = $"/EM/api/plan/detail/{planId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        #endregion

        #region ReportController

        public List<Report> GetAllAvailableReports()
        {
            string path = "/EM/api/reports";
            return MakeApiCall<List<Report>, List<ReportDTO>>(HttpMethod.Get, path);
        }

        public string GetQuickLookURL(string reportCode)
        {
            string path = $"/EM/api/reports/quicklook/{reportCode}";
            return (string)MakeApiCall<PrimitiveDTO, PrimitiveDTO>(HttpMethod.Get, path).Value;
        }

        public List<ReportFilterItem> Search(string filter, string value)
        {
            string path = $"/EM/api/reports/search/{filter}/{value}";
            return MakeApiCall<List<ReportFilterItem>, List<ReportFilterItemDTO>>(HttpMethod.Get, path);
        }

        public Report GetReport(string reportCode)
        {
            string path = $"/EM/api/reports/{reportCode}";
            return MakeApiCall<Report, ReportDTO>(HttpMethod.Get, path);
        }

        public List<Report> GetFavoriteReports()
        {
            string path = "/EM/api/reports/favorite";
            return MakeApiCall<List<Report>, List<ReportDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SaveCustomReport(CustomInteractiveReport customReport)
        {
            string path = "/EM/api/reports/interactive";
            return MakeApiCall<SaveResult, SaveResult, CustomInteractiveReport, CustomInteractiveReport>(HttpMethod.Put, path, customReport);
        }

        public SaveResult UpdateFavoriteReport(Report report)
        {
            string path = "/EM/api/reports/favorite";
            return MakeApiCall<SaveResult, SaveResult, Report, ReportDTO>(HttpMethod.Put, path, report);
        }

        public List<Report> GetRecentReports()
        {
            string path = "/EM/api/reports/recent";
            return MakeApiCall<List<Report>, List<ReportDTO>>(HttpMethod.Get, path);
        }

        public ReportFilterGraph GetFilters(string reportCode)
        {
            string path = $"/EM/api/reports/filters/{reportCode}";
            return MakeApiCall<ReportFilterGraph, ReportFilterGraphDTO>(HttpMethod.Get, path);
        }

        public FormReportFilter GetFormReportFilters(string reportCode)
        {
            string path = $"/EM/api/reports/formreportfilters/{reportCode}";
            return MakeApiCall<FormReportFilter, FormReportFilterDTO>(HttpMethod.Get, path);
        }

        public ReportOptions GetCategorizationOptions()
        {
            string path = "/EM/api/reports/options";
            return MakeApiCall<ReportOptions, ReportOptionsDTO>(HttpMethod.Get, path);
        }

        public SaveResult UpdateCategorizationOptions(string reportCode, ReportOptions options)
        {
            string path = $"/EM/api/reports/options/{reportCode}";
            return MakeApiCall<SaveResult, SaveResult, ReportOptions, ReportOptionsDTO>(HttpMethod.Put, path, options);
        }

        public ReportResult RunStandardReport(ReportFilterGraph filterGraph)
        {
            string path = $"/EM/api/reports/standardv1";
            return MakeApiCall<ReportResult, ReportResultDTO, ReportFilterGraph, ReportFilterGraphDTO>(HttpMethod.Post, path, filterGraph);
        }

        public ReportResult RunFormReport(FormReportFilter formReportFilter)
        {
            string path = $"/EM/api/reports/form";
            return MakeApiCall<ReportResult, ReportResultDTO, FormReportFilter, FormReportFilterDTO>(HttpMethod.Post, path, formReportFilter);
        }

        public ReportResult RunInteractiveReport(ReportFilterGraph filterGraph)
        {
            string path = $"/EM/api/reports/interactive";
            return MakeApiCall<ReportResult, ReportResultDTO, ReportFilterGraph, ReportFilterGraphDTO>(HttpMethod.Post, path, filterGraph);
        }

        public ReportResult RunHandsFreeReport(ReportFilterGraph filterGraph)
        {
            string path = $"/EM/api/reports/handsfree";
            return MakeApiCall<ReportResult, ReportResultDTO, ReportFilterGraph, ReportFilterGraphDTO>(HttpMethod.Post, path, filterGraph);
        }

        public ReportCriteria GetReportCriteria(string reportCode, string criteriaName)
        {
            string path = $"/EM/api/reports/criteria/{reportCode}/{criteriaName}";
            return MakeApiCall<ReportCriteria, ReportCriteriaDTO>(HttpMethod.Get, path);
        }

        public ReportCriteria GetAllReportCriteria(string reportCode)
        {
            string path = $"/EM/api/reports/criteria/{reportCode}";
            return MakeApiCall<ReportCriteria, ReportCriteriaDTO>(HttpMethod.Get, path);
        }

        public SaveResult SaveCriteria(string reportCode, string criteriaName, ReportFilterGraph filterGraph)
        {
            string path = $"/EM/api/reports/criteria/{reportCode}/{criteriaName}";
            return MakeApiCall<SaveResult, SaveResult, ReportFilterGraph, ReportFilterGraphDTO>(HttpMethod.Put, path, filterGraph);
        }

        public List<BatchReport> GetBatchReports()
        {
            string path = "/EM/api/reports/batch";
            return MakeApiCall<List<BatchReport>, List<BatchReportDTO>>(HttpMethod.Get, path);
        }

        public BatchReport GetBatchReportDetail(int batchReportId)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}";
            return MakeApiCall<BatchReport, BatchReportDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateBatchReport(BatchReport dto)
        {
            string path = $"/EM/api/reports/batch";
            return MakeApiCall<SaveResult, SaveResult, BatchReport, BatchReportDTO>(HttpMethod.Post, path, dto);
        }

        public SaveResult SaveBatchReport(int batchReportId, BatchReport dto)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}";
            return MakeApiCall<SaveResult, SaveResult, BatchReport, BatchReportDTO>(HttpMethod.Put, path, dto);
        }

        public SaveResult DeleteBatchReport(int batchReportId)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<SimpleReportDTO> GetAllReports()
        {
            string path = $"/EM/api/reports/batch/report";
            return MakeApiCall<List<SimpleReportDTO>, List<SimpleReportDTO>>(HttpMethod.Get, path);
        }

        public BatchReportEntry GetBatchReportEntryDetails(int batchReportEntryId)
        {
            string path = $"/EM/api/reports/batch/report/{batchReportEntryId}";
            return MakeApiCall<BatchReportEntry, BatchReportEntryDTO>(HttpMethod.Get, path);
        }

        public SaveResult UpdateBatchReportEntry(int batchReportEntryId, BatchReportEntry dto)
        {
            string path = $"/EM/api/reports/batch/report/{batchReportEntryId}";
            return MakeApiCall<SaveResult, SaveResult, BatchReportEntry, BatchReportEntryDTO>(HttpMethod.Get, path, dto);
        }

        public SaveResult AddReportToBatch(int batchReportEntryId, string reportCode)
        {
            string path = $"/EM/api/reports/batch/{batchReportEntryId}/report";
            return MakeApiCall<SaveResult, SaveResult, string, string>(HttpMethod.Post, path, reportCode);
        }

        public SaveResult DeleteReportToBatch(int batchReportEntryId, string reportCode)
        {
            string path = $"/EM/api/reports/batch/{batchReportEntryId}/report/{reportCode}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public List<BatchReportQueueEntry> GetBatchQueue()
        {
            string path = $"/EM/api/reports/batch/queue";
            return MakeApiCall<List<BatchReportQueueEntry>, List<BatchReportQueueEntryDTO>>(HttpMethod.Get, path);
        }

        public SaveResult DeleteBatchReportJob(int batchReportJobId)
        {
            string path = $"/EM/api/reports/batch/queue/{batchReportJobId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public List<BatchReportJob> GetBatchReportJobs(DateTime startDate, DateTime endDate)
        {
            string path = $"/EM/api/reports/batch/jobs";
            return MakeApiCall<List<BatchReportJob>, List<BatchReportJobDTO>>(HttpMethod.Get, path);
        }

        public SubmitBatchOptions GetOptions(int batchReportId)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}/submit";
            return MakeApiCall<SubmitBatchOptions, SubmitBatchOptionsDTO>(HttpMethod.Get, path);
        }

        public SaveResult SubmitBatch(int batchReportId, SubmitBatch submitBatch)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}/submit";
            return MakeApiCall<SaveResult, SaveResult, SubmitBatch, SubmitBatch>(HttpMethod.Post, path, submitBatch);
        }

        public ScheduleBatchOptions GetScheduleOptions(int batchReportId)
        {
            string path = $"/EM/api/reports/batch/schedule/{batchReportId}";
            return MakeApiCall<ScheduleBatchOptions, ScheduleBatchOptionsDTO>(HttpMethod.Get, path);
        }

        public BatchReportSchedule GetSchedule(int batchReportId)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}/schedule";
            return MakeApiCall<BatchReportSchedule, BatchReportScheduleDTO>(HttpMethod.Get, path);
        }

        public SaveResult UpdateScheduleState(int batchReportId, int scheduleId, int state)
        {
            string path = $"/EM/api/reports/batch/{batchReportId:int}/schedule/{scheduleId:int}";
            return MakeApiCall<SaveResult, SaveResult, int, int>(HttpMethod.Put, path, state);
        }

        public SaveResult UpdateSchedule(int batchReportId, BatchReportSchedule dto)
        {
            string path = $"/EM/api/reports/batch/{batchReportId}/schedule";
            return MakeApiCall<SaveResult, SaveResult, BatchReportSchedule, BatchReportScheduleDTO>(HttpMethod.Post, path, dto);
        }

        public byte[] DownloadFile(int jobId, int batchType)
        {
            string path = $"/EM/api/reports/batch/file/{jobId}/{batchType}";
            return MakeApiCall<byte[], byte[]>(HttpMethod.Get, path);
        }

        public SaveResult DeleteFile(int jobId, int batchType)
        {
            string path = $"/EM/api/reports/batch/file/{jobId}/{batchType}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        #endregion

        #region SecurityController

        public List<Security> GetSecuritiesList()
        {
            const string path = "/EM/api/securities";
            return MakeApiCall<List<Security>, List<SecurityDTO>>(HttpMethod.Get, path);
        }

        public Security GetSecurity(int securityId)
        {
            string path = $"/EM/api/securities/detail/{securityId}";
            var dto = MakeRawApiCall<MetaData<SecurityDTO>>(HttpMethod.Get, path);
            return Mapper.Map<Security>(dto.Data);
        }

        public SaveResult UpdateSecurity(Security security)
        {
            string path = $"/EM/api/securities/detail/{security.Id}";
            return MakeApiCall<SaveResult, SaveResult, Security, SecurityDTO>(HttpMethod.Put, path, security);
        }

        public List<MarketPrice> GetMarketPrices(int securityId)
        {
            string path = $"/EM/api/securities/detail/{securityId}/marketprices?filters=%7B%7D&page=1&pageSize={int.MaxValue}";
            return MakeApiCall<List<MarketPrice>, List<MarketPriceDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateMarketPrice(int securityId, MarketPrice marketPrice)
        {
            string path = $"/EM/api/securities/detail/{securityId}/marketprices";
            return MakeApiCall<SaveResult, SaveResult, MarketPrice, MarketPriceDTO>(HttpMethod.Post, path, marketPrice);
        }

        public SaveResult DeleteMarketPrice(int securityId, DateTime priceDate)
        {
            string path = $"/EM/api/securities/detail/{securityId}/marketprices?priceDate={priceDate:yyyy-MM-ddTHH:mm:ssZ}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateSecurity(Security security)
        {
            const string path = "/EM/api/securities/detail";
            return MakeApiCall<SaveResult, SaveResult, Security, SecurityDTO>(HttpMethod.Post, path, security);
        }

        public SaveResult DeleteSecurity(int securityId)
        {
            string path = $"/EM/api/securities/{securityId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public BlackoutPeriod GetBlackout(int securityId, int periodId)
        {
            string path = $"/EM/api/securities/detail/{securityId}/blackouts/{periodId}";
            return MakeApiCall<BlackoutPeriod, BlackoutPeriodDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateBlackout(int securityId, BlackoutPeriod model)
        {
            string path = $"/EM/api/securities/detail/blackouts/{securityId}";
            return MakeApiCall<SaveResult, SaveResult, BlackoutPeriod, BlackoutPeriodDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteBlackout(int securityId, int periodId)
        {
            string path = $"/EM/api/securities/detail/{securityId}/blackouts/{periodId}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        #endregion

        #region SeedCapitalController

        public SaveResult CreateSeedCapital(SeedCapital seedCapital)
        {
            const string path = "/EM/api/seedcapital/detail";
            return MakeApiCall<SaveResult, SaveResult, SeedCapital, SeedCapitalDto>(HttpMethod.Post, path, seedCapital);
        }

        //public SaveResult DeleteSeedCapital(int seedCapitalId)
        //{
        //    string path = $"/EM/api/seedcapital/{seedCapitalId}";
        //    return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        //}

        public SeedCapital GetSeedCapital(int seedCapitalId)
        {
            string path = $"/EM/api/seedcapital/detail/{seedCapitalId}";
            return MakeApiCall<SeedCapital, SeedCapitalDto>(HttpMethod.Get, path);
        }

        public SaveResult UpdateSeedCapital(SeedCapital seedCapital)
        {
            string path = $"/EM/api/seedcapital/detail/{seedCapital.Id}";
            return MakeApiCall<SaveResult, SaveResult, SeedCapital, SeedCapitalDto>(HttpMethod.Put, path, seedCapital);
        }

        public SaveResult CreateSeedCapitalTransactions(List<SeedCapitalIssuance> seedCapitalTransactions)
        {
            const string path = "/EM/api/seedcapital/transactions";
            return MakeApiCall<SaveResult, SaveResult, List<SeedCapitalIssuance>, List<SeedCapitalIssuanceDto>>(HttpMethod.Post, path, seedCapitalTransactions);
        }

        public SaveResult CreateSeedCapitalTransaction(SeedCapitalIssuance seedCapitalTransaction)
        {
            return CreateSeedCapitalTransactions(new List<SeedCapitalIssuance> { seedCapitalTransaction });
        }

        public SaveResult DeleteSeedCapitalTransaction(int id)
        {
            string path = $"/EM/api/seedcapital/transactions/{id}/delete";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SeedCapitalIssuance GetSeedCapitalTransaction(int id)
        {
            string path = $"/EM/api/seedcapital/transactions/details/{id}";
            return MakeApiCall<SeedCapitalIssuance, SeedCapitalIssuanceDto>(HttpMethod.Get, path);
        }

        public SaveResult UpdateSeedCapitalTransaction(SeedCapitalIssuance seedCapitalTransaction)
        {
            string path = $"/EM/api/seedcapital/transactions/{seedCapitalTransaction.Id}";
            return MakeApiCall<SaveResult, SaveResult, SeedCapitalIssuance, SeedCapitalIssuanceDto>(HttpMethod.Put, path, seedCapitalTransaction);
        }

        public SaveResult ActivateSeedCapitalTransaction(int id)
        {
            string path = $"/EM/api/seedcapital/transactions/{id}/activate";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Put, path);
        }

        public SaveResult DeleteSeedCapitalConversion(int id)
        {
            string path = $"/EM/api/seedcapital/conversions?ids={id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult CreateSeedCapitalConversions(List<SeedCapitalConversion> seedCapitalConversions)
        {
            const string path = "/EM/api/seedcapital/conversions";
            return MakeApiCall<SaveResult, SaveResult, List<SeedCapitalConversion>, List<SeedCapitalConversionDto>>(HttpMethod.Post, path, seedCapitalConversions);
        }

        public SaveResult CreateSeedCapitalConversion(SeedCapitalConversion seedCapitalConversion)
        {
            return CreateSeedCapitalConversions(new List<SeedCapitalConversion> { seedCapitalConversion });
        }

        public SaveResult CreateSeedCapitalPayments(NewSeedCapitalPayments seedCapitalPayments)
        {
            const string path = "/EM/api/seedcapital/payments";
            return MakeApiCall<SaveResult, SaveResult, NewSeedCapitalPayments, NewSeedCapitalPaymentsDto>(HttpMethod.Post, path, seedCapitalPayments);
        }

        public SaveResult DeleteSeedCapitalPayments(params int[] ids)
        {
            string path = "/EM/api/seedcapital/payments?" + string.Join("&", ids.Select(x => "ids=" + x));
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public List<SeedCapitalPayment> GetSeedCapitalPayments(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<SeedCapitalPayment>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/seedcapital/payments?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<SeedCapitalPayment>, List<SeedCapitalPaymentDto>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        #endregion

        #region TaxController

        public TaxItem GetTaxItem(int id)
        {
            string path = $"/EM/api/tax/items/{id}/detail";
            var dto = MakeRawApiCall<MetaData<TaxItemDTO>>(HttpMethod.Get, path);
            return Mapper.Map<TaxItem>(dto.Data);
        }

        public List<TaxItem> GetTaxItems()
        {
            string path = $"/EM/api/tax/items";
            return MakeApiCall<List<TaxItem>, List<TaxItemDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateTaxItem(TaxItem taxItem)
        {
            string path = $"/EM/api/tax/items/detail";
            return MakeApiCall<SaveResult, SaveResult, TaxItem, TaxItemDTO>(HttpMethod.Post, path, taxItem);
        }

        public SaveResult SaveTaxItem(TaxItem taxItem)
        {
            string path = $"/EM/api/tax/items/{taxItem.Id}/detail";
            return MakeApiCall<SaveResult, SaveResult, TaxItem, TaxItemDTO>(HttpMethod.Put, path, taxItem);
        }

        public SaveResult DeleteTaxItem(int id)
        {
            string path = $"/EM/api/tax/items/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<TaxItemTransaction> GetTaxItemTransactions()
        {
            string path = $"/EM/api/tax/items/transactions";
            return MakeApiCall<List<TaxItemTransaction>, List<TaxItemTransactionsDTO>>(HttpMethod.Get, path);
        }

        public SaveResult SaveTaxItemTransactions(List<TaxItemTransaction> transactions)
        {
            string path = $"/EM/api/tax/items/transactions";
            return MakeApiCall<SaveResult, SaveResult, List<TaxItemTransaction>, List<TaxItemTransactionsDTO>>(HttpMethod.Put, path, transactions);
        }

        #endregion

        #region TransactionController

        public SaveResult CreateSecurityTransaction(SecurityTransaction securityTransaction)
        {
            string path = "/EM/api/transaction/securitytransactions";
            return MakeApiCall<SaveResult, SaveResult, SecurityTransaction, SecurityTransactionDTO>(HttpMethod.Post, path, securityTransaction);
        }

        //TODO fix mapping
        public SecurityTransaction GetSecurityTransaction(int id)
        {
            string path = $"/EM/api/transaction/securitytransactions/{id}";
            var dto = MakeRawApiCall<MetaData<SecurityTransactionDTO>>(HttpMethod.Get, path);
            return Mapper.Map<SecurityTransaction>(dto.Data);
        }

        public SaveResult DeleteSecurityTransactions(params int[] deletionIds)
        {
            string path = "/EM/api/transaction/securitytransactions?" + string.Join("&", deletionIds.Select(x => "deletionIds=" + x));
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        // Warrants - /EM/api/transaction/warrants

        public List<Warrant> GetWarrants()
        {
            string path = "/EM/api/transaction/warrants";
            return MakeApiCall<List<Warrant>, List<WarrantDTO>>(HttpMethod.Get, path);
        }

        public Warrant GetWarrant(int id)
        {
            string path = $"/EM/api/transaction/warrants/{id}";
            return MakeApiCall<Warrant, WarrantDTO>(HttpMethod.Get, path);
        }

        public SaveResult CreateWarrant(Warrant model)
        {
            string path = $"/EM/api/transaction/warrants";
            return MakeApiCall<SaveResult, SaveResult, Warrant, WarrantDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult DeleteWarrant(int id)
        {
            string path = $"/EM/api/transaction/warrants/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        /// <summary>
        /// Exercise a warrant
        /// </summary>
        public SaveResult ExerciseWarrant(int id, Warrant warrant)
        {
            string path = $"/EM/api/transaction/warrants/{id}/exercise";
            return MakeApiCall<SaveResult, SaveResult, Warrant, WarrantDTO>(HttpMethod.Post, path, warrant);
        }

        public OptionExercise GetExercise(int id)
        {
            string path = $"/EM/api/transaction/exercise/{id}";
            var dto = MakeRawApiCall<MetaData<OptionExerciseDTO>>(HttpMethod.Get, path);
            return Mapper.Map<OptionExercise>(dto.Data);
        }


        public List<OptionExercise> GetExercises(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<OptionExercise>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/transaction/exercise?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<OptionExercise>, List<OptionExerciseDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public SaveResult SubmitNewExercise(ExerciseSubmission exerciseSubmission)
        {
            string path = $"/EM/api/transaction/exercise";
            return MakeApiCall<SaveResult, SaveResult, ExerciseSubmission, ExerciseSubmissionDTO>(HttpMethod.Post, path, exerciseSubmission);
        }

        public SaveResult UpdateExercise(OptionExercise exercise)
        {
            string path = $"/EM/api/transaction/exercise/{exercise.Id}";
            return MakeApiCall<SaveResult, SaveResult, OptionExercise, OptionExerciseDTO>(HttpMethod.Put, path, exercise);
        }

        public SaveResult DeleteExercise(int id)
        {
            string path = $"/EM/api/transaction/exercise/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<RestrictedStockEvent> GetRestrictedAwardEvents(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<RestrictedStockEvent>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/transaction/rsevents?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<RestrictedStockEvent>, List<RestrictedStockEventDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public ProcessInterimPerformanceAward GetPerformanceAwards(ProcessPerfAwardFilters filters)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var path = "/EM/api/transaction/perfevents/awards?processPerfAwardFilters=" + filtersUriParameter;
            return MakeApiCall<ProcessInterimPerformanceAward, ProcessInterimPerformanceAwardDTO>(HttpMethod.Get, path);
        }

        public SavePerformanceEventsProcessingResult ProcessPerformanceEvents(ProcessInterimPerformanceAward model, PerformanceAwardType performanceModel, PerformanceEventType eventType, decimal? performanceFactor)
        {
            var path = $"/EM/api/transaction/perfevents/awards/process?performanceAwardType={(int)performanceModel}&performanceEventType={(int)eventType}&performanceFactor={performanceFactor}";
            return MakeApiCall<SavePerformanceEventsProcessingResult, SavePerformanceEventsProcessingResult,
                ProcessInterimPerformanceAward, ProcessInterimPerformanceAwardDTO>(HttpMethod.Post, path, model);
        }

        public void ProcessPerformanceEvent(string awardNumber, PerformanceAwardType performanceModel, PerformanceEventType eventType, decimal? performanceFactor = null)
        {
            var model = GetPerformanceAwards(awardNumber, performanceModel, eventType, performanceFactor);

            if (model.Awards.Count == 0 || model.Awards.Any(a => a.AwardNumber != awardNumber))
                throw new Exception($"Failed to process {eventType.GetDescription()} for the award {awardNumber}");

            ProcessPerformanceEvents(model, performanceModel, eventType, performanceFactor).CheckSuccess();
        }

        public ProcessInterimPerformanceAward GetPerformanceAwards(string awardNumber, PerformanceAwardType performanceModel, PerformanceEventType eventType, decimal? performanceFactor = null)
        {
            var filter = new ProcessPerfAwardFilters
            {
                PerformanceFactor = performanceFactor,
                PerformanceModel = performanceModel,
                PerformanceEventType = eventType,
                VestBeginDate = DateTime.Today.AddYears(-100),
                VestEndDate = DateTime.Today.AddYears(100),
                PerfGrantNumber = awardNumber,
                GrantTypes = new List<AwardType> { AwardType.PSS, AwardType.PSU, AwardType.CPSU, AwardType.PNQ }
            };
            return GetPerformanceAwards(filter);
        }

        public ProcessInterimAward GetRestrictedAwardEvents(ProcessEventsFilters filters)
        {
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var path = $"/EM/api/transaction/rsevents/awards?eventFilters={filtersUriParameter}";
            return MakeApiCall<ProcessInterimAward, ProcessInterimAwardDTO>(HttpMethod.Get, path);
        }

        public SaveAwardsProcessingResult ProcessRestrictedAwardEvents(ProcessInterimSelectedAward process)
        {
            var path = $"/EM/api/transaction/rsevents/awards/process";
            return MakeApiCall<SaveAwardsProcessingResult, SaveAwardsProcessingResult,
                ProcessInterimSelectedAward, ProcessInterimSelectedAwardDTO>(HttpMethod.Post, path, process);
        }

        public SaveAwardsProcessingResult ProcessRestrictedAwardEvent(TaxEventType eventType, int awardId, string awardNumber, DateTime date)
        {
            ProcessInterimSelectedAward process = new ProcessInterimSelectedAward
            {
                EventsFilters = new ProcessEventsFilters
                {
                    GrantNumber = awardNumber,
                    TaxEventTypeCode = new TaxEnumTranslator().TranslateRSTaxEventType(eventType)
                },
                Awards =
                {
                    new ProcessSelectedRsAward
                    {
                        Id = awardId,
                        EventDate = date
                    }
                }
            };
            return ProcessRestrictedAwardEvents(process);
        }

        public RestrictedStockEvent GetRestrictedAwardEvent(int id)
        {
            string path = $"/EM/api/transaction/rsevents/{id}";
            return MakeApiCall<RestrictedStockEvent, RestrictedStockEventDTO>(HttpMethod.Get, path);
        }

        public SaveResult DeleteRestrictedAwardEvent(int id)
        {
            var path = $"/EM/api/transaction/rsevents/delete/{id}";
            return MakeApiCall<SaveResult>(HttpMethod.Delete, path);
        }

        public List<ExerciseAndEvent> GetExercisesAndEvents(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<ExerciseAndEvent>();
            int page = 1;
            while (true)
            {
                string path = $"/em/api/transaction/exercisesAndEvents?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<ExerciseAndEvent>, List<ExerciseAndEventDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public SaveResult AddTaxItemToExercise(int exerciseId, bool isRate, decimal rateOrAmount, string taxItemName, string taxItemCode)
        {
            string path = $"/EM/api/transaction/exercise/{exerciseId}/tax";
            var simpleNewTaxForEvent = new SimpleNewTaxForEventDTO
            {
                IsRate = isRate,
                RateOrAmount = rateOrAmount,
                TaxItemName = taxItemName,
                TaxItemCode = taxItemCode
            };
            return MakeApiCall<SaveResult, SaveResult, SimpleNewTaxForEventDTO, SimpleNewTaxForEventDTO>(HttpMethod.Post, path, simpleNewTaxForEvent);
        }

        public SaveResult AddTaxItemToRsEvent(int rsEventId, bool isRate, decimal rateOrAmount, string taxItemName, string taxItemCode)
        {
            string path = $"/EM/api/transaction/rsevents/{rsEventId}/tax";
            var simpleNewTaxForEvent = new SimpleNewTaxForEventDTO
            {
                IsRate = isRate,
                RateOrAmount = rateOrAmount,
                TaxItemName = taxItemName,
                TaxItemCode = taxItemCode
            };
            return MakeApiCall<SaveResult, SaveResult, SimpleNewTaxForEventDTO, SimpleNewTaxForEventDTO>(HttpMethod.Post, path, simpleNewTaxForEvent);
        }

        /// <summary>
        /// Gets all the FIX orders for the currently logged in company
        /// </summary>
        public List<Order> GetOrders()
        {
            var path = $"/EM/api/transaction/orders";
            return MakeApiCall<List<Order>, List<OrderDTO>>(HttpMethod.Get, path);
        }

        /// <summary>
        /// Gets the specified FIX order for the currently logged in company
        /// </summary>
        public Order GetOrder(int orderId)
        {
            var path = $"/EM/api/transaction/orders/{orderId}";
            return MakeApiCall<Order, OrderDTO>(HttpMethod.Get, path);
        }

        /// <summary>
        /// Gets all the security transactions for the currently logged in company
        /// </summary>
        public List<SecurityTransaction> GetSecurityTransactions(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<SecurityTransaction>();
            int page = 1;
            while (true)
            {
                string path = $"/em/api/transaction/securitytransactions?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<SecurityTransaction>, List<SecurityTransactionDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        /// <summary>
        /// Creates a new security issue
        /// </summary>
        public SaveResult CreateSecurityTransactions(SecurityTransaction securityTransaction)
        {
            string path = $"/em/api/transaction/securitytransactions";
            return MakeApiCall<SaveResult, SaveResult, SecurityTransaction, SecurityTransactionDTO>(HttpMethod.Post, path, securityTransaction);
        }

        /// <summary>
        /// Updates an existing security issue
        /// </summary>
        public SaveResult UpdateSecurityTransactions(int id, SecurityTransaction securityTransaction)
        {
            string path = $"/em/api/transaction/securitytransactions/{id}";
            return MakeApiCall<SaveResult, SaveResult, SecurityTransaction, SecurityTransactionDTO>(HttpMethod.Put, path, securityTransaction);
        }

        /// <summary>
        /// Cancels the security transactions for the supplied IDs
        /// </summary>
        public SaveResult CancelSecurityTransactions(List<int> cancelIds, DateTime? cancellationDate)
        {
            var path = "/em/api/transaction/securitytransactions/cancel?";
            path += string.Join("&", cancelIds.Select(id => "cancelIds=" + id));
            if (cancellationDate.HasValue)
            {
                path += $"&cancellationDate={cancellationDate:yyyy-MM-ddTHH:mm:ssZ}";
            }
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        /// <summary>
        /// Repurchases a security issuance
        /// </summary>
        public SaveResult RepurchaseSecurityTransaction(Repurchase repurchase)
        {
            string path = $"/EM/api/transaction/securitytransactions/{repurchase.OriginalSecurityTransactionId}/repurchase";
            return MakeApiCall<SaveResult, SaveResult, Repurchase, RepurchaseDTO>(HttpMethod.Post, path, repurchase);
        }

        /// <summary>
        /// Transfers a security issuance
        /// </summary>
        public SaveResult TransferSecurityTransaction(int id, List<SecurityTransfer> securityTransfers)
        {
            var path = $"/em/api/transaction/securitytransactions/{id}/transfer";
            return MakeApiCall<SaveResult, SaveResult, List<SecurityTransfer>, List<SecurityTransferDTO>>(HttpMethod.Post, path, securityTransfers);
        }

        /// <summary>
        /// Gets the list of pending exercise approvals
        /// </summary>
        public List<PendingExerciseApproval> GetPendingExerciseApprovals()
        {
            var path = $"/em/api/transaction/exercise/approval";
            return MakeApiCall<List<PendingExerciseApproval>, List<PendingExerciseApprovalDTO>>(HttpMethod.Get, path);
        }

        /// <summary>
        /// Updates an existing exercise's approval status
        /// </summary>
        public SaveResult UpdateExerciseApproval(int id, bool isApproved)
        {
            var path = $"/em/api/transaction/exercise/{id}/approval";
            return MakeApiCall<SaveResult, SaveResult, bool, bool>(HttpMethod.Put, path, isApproved);
        }

        #endregion

        #region UserAccountController

        public List<UserAccount> GetUserAccountDetails(Dictionary<string, List<string>> filters = null)
        {
            const int pageSize = 100;
            string filtersUriParameter = Uri.EscapeDataString(JsonConvert.SerializeObject(filters, jsonSerializerSettings));
            var result = new List<UserAccount>();
            int page = 1;
            while (true)
            {
                string path = $"/EM/api/useraccounts?filters={filtersUriParameter}&page={page}&pageSize={pageSize}";
                var pageData = MakeApiCall<List<UserAccount>, List<UserAccountDTO>>(HttpMethod.Get, path);
                if (pageData.Count == 0)
                    break;
                result.AddRange(pageData);
                ++page;
            }
            return result;
        }

        public UserAccount GetUserAccountDetails(string equityholderCode)
        {
            var filter = new Dictionary<string, List<string>> { { "equityholderCode", new List<string> { equityholderCode } } };
            var accounts = GetUserAccountDetails(filter);
            if (accounts.Count != 1)
            {
                throw new Exception("equityholderCode: " + equityholderCode);
            }
            return accounts.Single();
        }

        public SaveResult UpdateUserAccounts(List<SimpleUserAccount> accounts)
        {
            string path = $"/EM/api/useraccounts";
            return MakeApiCall<SaveResult, SaveResult, List<SimpleUserAccount>, List<UserAccountDTO>>(HttpMethod.Post, path, accounts);
        }

        public SaveResult UpdateUserAccount(SimpleUserAccount account)
        {
            return UpdateUserAccounts(new List<SimpleUserAccount> { account });
        }

        #endregion // UserAccountController

        #region UserManagementController
        public User GetUser(int userId)
        {
            string path = $"/EM/api/usermanagement/user/{userId}";
            return MakeApiCall<User, UserDTO>(HttpMethod.Get, path);
        }

        public List<Role> GetUserRoles(int userId)
        {
            string path = $"/EM/api/usermanagement/user/{userId}/roles";
            return MakeApiCall<List<Role>, List<RoleDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateUser(User model)
        {
            string path = $"/EM/api/usermanagement/user";
            return MakeApiCall<SaveResult, SaveResult, User, UserDTO>(HttpMethod.Post, path, model);
        }

        public SaveResult UpdateUser(User model)
        {
            string path = $"/EM/api/usermanagement/user/{model.Id}";
            return MakeApiCall<SaveResult, SaveResult, User, UserDTO>(HttpMethod.Put, path, model);
        }

        public SaveResult DeleteUser(int userId)
        {
            string path = $"/EM/api/usermanagement/user/{userId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult AssignRoleToCompany(int companyId, int roleId)
        {
            string path = $"/EM/api/usermanagement/company/role/{roleId}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Put, path);
        }
        #endregion

        #region WorkflowController

        public List<ImportRunLog> GetImportLogs()
        {
            string path = $"/em/api/workflow/importlog?pageSize={int.MaxValue}&page=1";
            return MakeApiCall<List<ImportRunLog>, List<ImportRunLogDTO>>(HttpMethod.Get, path);
        }

        public SaveResult DeleteImportLogs(int id)
        {
            string path = $"/em/api/workflow/importlog/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        #endregion // WorkflowController

        #region HomeController

        public List<DashboardMessage> GetDashboardMessages()
        {
            string path = $"/em/api/home/messages";
            return MakeApiCall<List<DashboardMessage>, List<DashboardMessageDTO>>(HttpMethod.Get, path);
        }

        public List<DashboardMessage> GetAllDashboardMessages()
        {
            string path = $"/em/api/home/messageslist";
            return MakeApiCall<List<DashboardMessage>, List<DashboardMessageDTO>>(HttpMethod.Get, path);
        }

        public SaveResult CreateDashboardMessage(DashboardMessage model)
        {
            string path = $"/EM/api/home/messages";
            return MakeApiCall<SaveResult, SaveResult, DashboardMessage, DashboardMessageDTO>(HttpMethod.Put, path, model);
        }

        public SaveResult DeleteDashboardMessage(int id)
        {
            string path = $"/em/api/home/messages/{id}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        public SaveResult DeleteDashboardImage(int imageType)
        {
            string path = $"/em/api/home/image/{imageType}";
            return MakeApiCall<SaveResult, SaveResult>(HttpMethod.Delete, path);
        }

        #endregion // HomeController

        public void Dispose()
        {
            client.Dispose();
            loggingHandler.Dispose();
            httpClientHandler.Dispose();
        }

        private NameValueCollection ParseCookieString(string cookieString)
        {
            var result = new NameValueCollection();

            string[] ampersandSeparatedParts = cookieString.Split('&');
            foreach (string keyValue in ampersandSeparatedParts)
            {
                string[] keyValueParts = keyValue.Split(new char[] { '=' }, 2);
                if (keyValueParts.Length > 0)
                {
                    string name = keyValueParts[0];
                    string value = "";
                    if (keyValueParts.Length > 1)
                    {
                        value = keyValueParts[1];
                    }
                    result.Add(name, value);
                }
            }

            return result;
        }

        private void Authorize(string userName, string password)
        {
            string loginPath = "/em/Account/Login";

            // Download the login page using a GET request. This is necessary to obtain an anti-forgery token.
            // See here: https://docs.microsoft.com/en-us/aspnet/core/security/anti-request-forgery
            HttpResponseMessage loginGetResponse = client.GetAsync(loginPath).Result;
            if (loginGetResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Login failure: GET request to {loginPath} returned status code {loginGetResponse.StatusCode}");
            }

            // Find the hidden <input> tag with an anti-forgery token in the HTML page and extract its value.
            string loginPageHtml = loginGetResponse.Content.ReadAsStringAsync().Result;
            string inputTagPattern = @"<\s*input\s.*name\s*=\s*""__RequestVerificationToken"".*\svalue\s*=\s*""(?<token>[\w-]+)""";
            Regex inputTagRegex = new Regex(inputTagPattern, RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);
            MatchCollection inputTagMatches = inputTagRegex.Matches(loginPageHtml);
            if (inputTagMatches.Count != 1)
            {
                throw new Exception("Login failure: unexpected contents of the login page");
            }
            string requestVerificationToken = inputTagMatches[0].Groups["token"].Value;

            // Find version
            string versionPattern = @"(?<=Versions: FE: )([\d\.])+";
            Regex versionRegex = new Regex(versionPattern, RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);
            MatchCollection versionMatches = versionRegex.Matches(loginPageHtml);
            if (versionMatches.Count > 0)
            {
                Version version;
                Version.TryParse(versionMatches[0].Value, out version);
                Version = version;
            }

            // Authenticate using a POST request. The request must return status code 302 (Found). 
            // Status code 200 (OK) indicates that a page with an an error message was returned.
            var content = new FormUrlEncodedContent(new[] {
                new KeyValuePair<string, string>("UserName", userName),
                new KeyValuePair<string, string>("Password", password),
                new KeyValuePair<string, string>("CommunityReturnURL", ""),
                new KeyValuePair<string, string>("LoginSubmit:Login", "LOG IN"),
                new KeyValuePair<string, string>("__RequestVerificationToken", requestVerificationToken)
            });
            HttpResponseMessage loginPostResponse = client.PostAsync(loginPath, content).Result;
            if (loginPostResponse.StatusCode != HttpStatusCode.Found)
            {
                throw new Exception($"Login failure: POST request to {loginPath} returned status code {loginPostResponse.StatusCode}");
            }

            // Take an access token from a cookie and put it into "Authorization" header.
            var accessCookie = cookies.GetCookies(client.BaseAddress)["Access"];
            if (accessCookie == null)
            {
                throw new Exception($"Login failure: cookie with an access token is absent");
            }
            string accessToken = ParseCookieString(accessCookie.Value)["AccessToken"];
            if (accessToken == null)
            {
                throw new Exception($"Login failure: cookie with an access token is invalid");
            }
            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + accessToken);

            Regex suidRegex = new Regex(@"(?<=suid=)([0-9A-F]{32})", RegexOptions.Compiled | RegexOptions.Singleline);
            SUID = suidRegex.Match(loginPostResponse.Headers.Location.ToString()).Value;

            Cookies = cookies.GetCookies(client.BaseAddress);
        }

        private void SetRoleAndCompany(int roleId, int companyId)
        {
            string rolePath = "/EM/api/account/role";
            string companyPath = "/EM/api/account/company";

            // Set the role ID.
            var roleContent = new StringContent(roleId.ToString(), Encoding.UTF8, "application/json");
            HttpResponseMessage rolePostResponse = client.PostAsync(rolePath, roleContent).Result;
            if (rolePostResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Login failure: POST request to {rolePath} returned status code {rolePostResponse.StatusCode}");
            }

            // Set the company ID.
            var companyContent = new StringContent(companyId.ToString(), Encoding.UTF8, "application/json");
            HttpResponseMessage companyPostResponse = client.PostAsync(companyPath, companyContent).Result;
            if (companyPostResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Login failure: POST request to {companyPath} returned status code {companyPostResponse.StatusCode}");
            }
        }


        public SaveResult ActivationNotificationsRequest(int templateId, params int[] equityHolderId)
        {
            string activationNotificationsPath = "/em/api/notifications/queuenotifications?typeTemplateId=" + templateId;

            // Request an onboarding notification using a POST request. 
            return MakeApiCall<SaveResult, SaveResult, List<int>, List<int>>(HttpMethod.Post, activationNotificationsPath,
                equityHolderId.ToList());
        }

        /// <summary>
        /// Maps an object to another type using AutoMapper, serializes the mapped object to JSON, 
        /// and returns an HttpContent object containing the JSON string.
        /// </summary>
        /// <typeparam name="T">Type of the provided object</typeparam>
        /// <typeparam name="M">Target type of the mapping</typeparam>
        /// <param name="value">Object to be mapped and posted</param>
        /// <returns></returns>
        private HttpContent MapAndSerializeToJson<T, M>(T value)
        {
            M mappedValue = Mapper.Map<M>(value);
            var json = JsonConvert.SerializeObject(mappedValue, jsonSerializerSettings);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private ResultType GetApiCallResponseContent<ResultType, ResultDTOType>(HttpResponseMessage response)
            where ResultType : class
            where ResultDTOType : class
        {
            ResultDTOType responseResult;
            if (typeof(IList).IsAssignableFrom(typeof(ResultDTOType)) || typeof(IDictionary).IsAssignableFrom(typeof(ResultDTOType)))
            {
                responseResult = response.Content.ReadAsAsync<MetaData<ResultDTOType>>().Result.Data;
            }
            else
            {
                responseResult = response.Content.ReadAsAsync<ResultDTOType>().Result;
            }
            if (typeof(ResultDTOType) == typeof(ResultType))
            {
                return responseResult as ResultType;
            }
            else
            {
                return Mapper.Map<ResultType>(responseResult);
            }
        }

        private ResultType MakeApiCall<ResultType, ResultDTOType, EntityType, EntityDTOType>(HttpMethod method, string path, EntityType value)
            where ResultType : class
            where ResultDTOType : class
        {
            HttpRequestMessage request = new HttpRequestMessage(method, path)
            {
                Content = MapAndSerializeToJson<EntityType, EntityDTOType>(value)
            };
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return GetApiCallResponseContent<ResultType, ResultDTOType>(response);
        }

        private ResultDTOType MakeRawApiCall<ResultDTOType>(HttpMethod method, string path, string payload = null)
            where ResultDTOType : class
        {
            HttpRequestMessage request = new HttpRequestMessage(method, path);
            if (payload != null)
            {
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            }
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsAsync<ResultDTOType>().Result;
        }

        private ResultType MakeApiCall<ResultType, ResultDTOType>(HttpMethod method, string path, string payload = null)
            where ResultType : class
            where ResultDTOType : class
        {
            HttpRequestMessage request = new HttpRequestMessage(method, path);
            if (payload != null)
            {
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            }
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return GetApiCallResponseContent<ResultType, ResultDTOType>(response);
        }

        private ResultType MakeApiCall<ResultType>(HttpMethod method, string path, string payload = null)
        {
            HttpRequestMessage request = new HttpRequestMessage(method, path);
            if (payload != null)
            {
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            }
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsAsync<ResultType>().Result;
        }

        private byte[] DownloadFile(string path)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, path);
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsByteArrayAsync().Result;
        }

        private void EnsureSuccessStatusCode(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string content = "";
                try
                {
                    content = response.Content.ReadAsStringAsync().Result;
                }
                catch (System.Exception)
                {
                    // Ignore any exception.
                }

                int statusCode = (int)response.StatusCode;
                string statusCodeDescription = HttpWorkerRequest.GetStatusDescription(statusCode);
                string message = null;
                if (!string.IsNullOrEmpty(content) && statusCode <= 400)
                {
                    message = content.Truncate(1024, "...");
                }
                throw new ApiRequestException(message, response.RequestMessage.RequestUri.AbsolutePath, statusCode);
            }
        }

        public class LoggingHandler : DelegatingHandler
        {
            private static ILog log = LogManager.GetLogger(typeof(WebApiClient));

            public LoggingHandler(HttpMessageHandler innerHandler)
                : base(innerHandler)
            {
            }

            //protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            //{
            //    Stopwatch stopwatch = Stopwatch.StartNew();
            //    HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            //    HttpMethod method = response.RequestMessage.Method;
            //    Uri requestUri = response.RequestMessage.RequestUri;
            //    int code = (int)response.StatusCode;
            //    string description = HttpWorkerRequest.GetStatusDescription(code);
            //    long elapsed = stopwatch.ElapsedMilliseconds;
            //    log.Debug($"{method} {requestUri} --> {code} {description} ({elapsed} ms)");

            //    return response;
            //}

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Task<HttpResponseMessage> task = base.SendAsync(request, cancellationToken);

                Stopwatch stopwatch = Stopwatch.StartNew();
                HttpResponseMessage response = task.Result;
                stopwatch.Stop();

                HttpMethod method = response.RequestMessage.Method;
                Uri requestUri = response.RequestMessage.RequestUri;
                int code = (int)response.StatusCode;
                string description = HttpWorkerRequest.GetStatusDescription(code);
                long elapsed = stopwatch.ElapsedMilliseconds;
                var contentLength = response.Content.Headers.ContentLength ?? 0;
                log.Debug($"{method} {requestUri} --> {code} {description} ({elapsed:N0} ms; {contentLength:N0} b)");

                return task;
            }
        }

        public class Exception : System.Exception
        {
            public Exception() : base()
            {
            }

            public Exception(string message) : base(message)
            {
            }

            public Exception(string message, Exception innerException) : base(message, innerException)
            {
            }
        }

        public class BaseAwardSlice : BaseAward
        {
            public override AwardType AwardType { get; }

            public BaseAwardSlice(AwardType awardType)
            {
                AwardType = awardType;
            }

            public override void Forfeit()
            {
                throw new NotImplementedException();
            }

            public override void Transfer()
            {
                throw new NotImplementedException();
            }

            public override ISaveResult Delete(IAwardRepository repo, int companyId, int equityHolderId)
            {
                throw new NotImplementedException();
            }

            public override ValidationResult Validate(IAwardValidationRepository repo)
            {
                throw new NotImplementedException();
            }
        }

        private static class AutoMapperConfigurationFixture
        {
            private static bool IsConfigured;
            private static object Locker = new object();

            public static void Configure()
            {
                // AutoMapper needs to be configured once per AppDomain.
                // IsConfigured flag tracks whether it has already been configured.
                // Locking on a static object prevents a race condition when two threads call Configure() simultaneously.
                lock (Locker)
                {
                    if (!IsConfigured)
                    {
                        Services.Mappings.AutoMapperConfiguration.Configure();
                        Mapper.AddProfile(new FromUserAccountDTOToUserAccountProfile());
                        Mapper.AddProfile(new FromSimpleUserAccountToUserAccountDTOProfile());
                        Mapper.AddProfile(new FromLookupCategoryDTOProfile());
                        Mapper.AddProfile(new FromLookupOptionsDTOProfile());
                        Mapper.AddProfile(new LookupStateDTOProfile());
                        Mapper.AddProfile(new FromLookupValueDTOProfile());
                        Mapper.AddProfile(new FromExerciseAndEventDTOProfile());
                        Mapper.AddProfile(new ToTransactionTypeProfile());
                        Mapper.AddProfile(new FromBaseAwardDTOProfile());
                        Mapper.AddProfile(new ToProcessInterimSelectedAwardProfile());
                        Mapper.AddProfile(new ToProcessSelectedRsAwardProfile());
                        Mapper.AddProfile(new FromRoleDTOProfile());
                        Mapper.AddProfile(new FromGrantPackageCodeOptionDTOProfile());
                        Mapper.AddProfile(new FromGrantPackageDTOProfile());
                        Mapper.AddProfile(new FromGrantPackageAwardCountDTO());
                        Mapper.AddProfile(new FromReportResultDTO());
                        Mapper.AddProfile(new FromReportColumnInformationDTO());
                        Mapper.AddProfile(new FromReportParameterDTO());
                        Mapper.AddProfile(new FromFormReportDTO());
                        Mapper.AddProfile(new FromFormReportGraphDTO());
                        Mapper.AddProfile(new FromFormReportDataDTO());
                        Mapper.AddProfile(new FromImportRunLogDTOProfile());
                        Mapper.AddProfile(new ToRepurchaseProfile());
                        Mapper.AddProfile(new FromPendingExerciseApprovalDTOProfile());
                        Mapper.AddProfile(new FromSeedCapitalPaymentDto());
                        Mapper.AddProfile(new ToNewSeedCapitalPaymentsDtoProfile());
                        IsConfigured = true;
                    }
                }
            }
        }

        public class FromUserAccountDTOToUserAccountProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<UserAccountDTO, UserAccount>()
                    .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                    .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                    .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                    .IgnoreAllNonExisting();
            }
        }

        public class FromSimpleUserAccountToUserAccountDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<SimpleUserAccount, UserAccountDTO>()
                    .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                    .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                    .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupValueDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupValueDTO, LookupValueDomain>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupCategoryDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupCategoryDTO, LookupCategoryDomain>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupOptionsDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupOptionsDTO, LookupOptions>()
                    .IgnoreAllNonExisting();
            }
        }

        public class LookupStateDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupStateDTO, LookupState>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromExerciseAndEventDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ExerciseAndEventDTO, ExerciseAndEvent>()
                    .IgnoreAllNonExisting();
            }
        }

        public class ToTransactionTypeProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<string, TransactionType>()
                    .ConvertUsing(src => src.GetValueFromDescription<TransactionType>());
            }
        }

        public class FromBaseAwardDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<BaseAwardDTO, BaseAwardSlice>()
                    .IncludeBase<BaseAwardDTO, BaseAward>()
                    .IgnoreAllNonExisting();
            }
        }

        public class ToProcessInterimSelectedAwardProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ProcessInterimSelectedAward, ProcessInterimSelectedAwardDTO>();
            }
        }

        public class ToProcessSelectedRsAwardProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ProcessSelectedRsAward, ProcessSelectedRsAwardDTO>();
            }
        }

        public class FromGrantPackageCodeOptionDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageCodeOptionDTO, GrantPackageCodeOption>();
            }
        }

        public class FromGrantPackageDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageDTO, GrantPackage>();
            }
        }

        public class FromGrantPackageAwardCountDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageAwardCountDTO, GrantPackageAwardCount>();
            }
        }

        public class FromReportResultDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportResultDTO, ReportResult>();
            }
        }

        public class FromReportColumnInformationDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportColumnInformationDTO, ReportColumnInformation>();
            }
        }

        public class FromReportParameterDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportParameterDTO, ReportParameter>();
            }
        }

        public class FromFormReportDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportDTO, FormReport>();
            }
        }

        public class FromFormReportGraphDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportGraphDTO, FormReportGraph>();
            }
        }

        public class FromFormReportDataDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportDataDTO, FormReportData>();
            }
        }

        public class FromImportRunLogDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ImportRunLogDTO, ImportRunLog>();
            }
        }

        public class ToRepurchaseProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<Repurchase, RepurchaseDTO>();
            }
        }

        public class FromPendingExerciseApprovalDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<PendingExerciseApprovalDTO, PendingExerciseApproval>();
            }
        }

        public class FromSeedCapitalPaymentDto : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<SeedCapitalPaymentDto, SeedCapitalPayment>();
            }
        }

        public class ToNewSeedCapitalPaymentsDtoProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<NewSeedCapitalPayments, NewSeedCapitalPaymentsDto>();
            }
        }
    }
}
