using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.PartnerIntegration;
using EM.Entities.Helpers;
using EM.Entities.PartnerIntegration;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class PartnerIntegrationRepository : SessionInfoRepository, IPartnerIntegrationRepository
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<PartnerIntegrationRepository>();

        private readonly IBrokerRepository _brokerRepository;
        private const int MaxLength = 64;

        public PartnerIntegrationRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository)
            : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
        }

        [Transaction]
        public IEnumerable<Partner> GetAllPartners()
        {
            var translator = new CompanyTypeEnumTranslator();
            var entities = context.PARTINT_PARTNERS.ToList();
            if (entities != null && entities.Any())
            {
                foreach (var entity in entities)
                {
                    yield return new Partner()
                    {
                        ApiClientId = entity.APICLIENTID,
                        CompanyId = entity.COMPANYID.ToInt(),
                        CompanyType = translator.TranslateCompanyType(entity.BS__EMS_COMPANY.COMPANYTYPEID.ToInt()),
                        DefaultAdvisorId = entity.DEFAULTADVISORID?.ToInt(),
                        Id = entity.PARTNERID.ToInt(),
                        SsoProviderId = entity.SSOPROVIDERID?.ToInt(),
                        UserId = entity.USERID?.ToInt()
                    };
                }
            }
        }

        [Transaction]
        public IList<int> GetCompanyPartnerIds(int companyId)
        {
            var query = context.PARTINT_ISSUERS
                .Where(x => x.COMPANYID == companyId)
                .Select(x => (int)x.PARTNERID);

            var result = query.ToList();
            return result;
        }

        [Transaction]
        public Partner GetPartnerByUserId(int userId)
        {
            return Map(context.PARTINT_PARTNERS.FirstOrDefault(x => x.USERID == userId));
        }

        [Transaction]
        public decimal? GetPartnerIdByCompanyId(decimal companyId)
        {
            return context.PARTINT_PARTNERS.FirstOrDefault(x => x.COMPANYID == companyId)?.PARTNERID;
        }

        [Transaction]
        public Dictionary<string, string> GetPartnerDictionary(int partnerId)
        {
            var dictionary = new Dictionary<string, string>();
            var entities = context.PARTINT_DICTIONARY_KEYS.Where(x => x.PARTNERID == partnerId);
            foreach (var entity in entities)
            {
                if (!string.IsNullOrWhiteSpace(entity.NAME)
                    && entity.PARTINT_DICTIONARY_VALUE != null
                    && !string.IsNullOrWhiteSpace(entity.PARTINT_DICTIONARY_VALUE.VALUE)
                    && !dictionary.ContainsKey(entity.NAME))
                {
                    dictionary.Add(entity.NAME, entity.PARTINT_DICTIONARY_VALUE.VALUE);
                }
            }
            return dictionary;
        }

        [Transaction]
        public int? GetPartnerIdByUserId(int userId)
        {
            var entity = context.PARTINT_PARTNERS.FirstOrDefault(x => x.USERID == userId);
            if (entity != null)
            {
                return entity.PARTNERID.ToInt();
            }
            return null;
        }

        [Transaction]
        public bool HasPartnerRelationShip(int companyId, int partnerId)
        {
            return context.PARTINT_ISSUERS.Any(x => x.COMPANYID == companyId && x.PARTNERID == partnerId);
        }

        [Transaction]
        public bool TryGetNotificationPartnerId(decimal typetemplateid, out Partner partner)
        {
            partner = null;
            var entity = context.PARTINT_NOTIFICATIONS.Include(x => x.PARTINT_PARTNER).Where(x => x.TYPETEMPLATEID == typetemplateid).Select(x => x.PARTINT_PARTNER).ToList();
            if (entity == null || !entity.Any()) return false;
            if (entity.Count > 1)
            {
                log.Warning("More than one partner is associated with the notification type template (Type Template ID: {TypeTemplateId})", typetemplateid);
                return false;
            }
            partner = Map(entity[0]);
            return true;
        }

        [Transaction]
        public bool ValidatePartnership(int userId, int companyId, out IList<string> errorMessages)
        {
            errorMessages = new List<string>();
            var isValid = true;
            var partner = GetPartnerByUserId(userId);
            if (partner != null)
            {
                if (!HasPartnerRelationShip(companyId, partner.Id))
                {
                    isValid = false;
                    errorMessages.Add("Company to partner relationship not found.");
                }
                if (partner.CompanyType == CompanyType.Broker)
                {
                    var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                    var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                    if (!brokerId.HasValue || brokerId.Value != partner.CompanyId)
                    {
                        isValid = false;
                        errorMessages.Add("The partner is a broker but the company to broker relation could not be resolved.");
                    }
                }
            }
            return isValid;
        }

        [Trace]
        private Partner Map(PARTINT_PARTNER entity)
        {
            Partner partner = null;
            if (entity != null)
            {
                var translator = new CompanyTypeEnumTranslator();
                partner = new Partner()
                {
                    ApiClientId = entity.APICLIENTID,
                    CompanyId = entity.COMPANYID.ToInt(),
                    CompanyType = translator.TranslateCompanyType(entity.BS__EMS_COMPANY.COMPANYTYPEID.ToInt()),
                    DefaultAdvisorId = entity.DEFAULTADVISORID?.ToInt(),
                    Id = entity.PARTNERID.ToInt(),
                    SsoProviderId = entity.SSOPROVIDERID?.ToInt(),
                    UserId = entity.USERID?.ToInt()
                };
            }
            return partner;
        }
    }
}
