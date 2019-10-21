using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.PartnerIntegration;
using EM.Entities.Helpers;
using EM.Entities.PartnerIntegration;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class PartnerIntegrationRepository : SessionInfoRepository, IPartnerIntegrationRepository
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IBrokerRepository _brokerRepository;
        private const int MaxLength = 64;

        public PartnerIntegrationRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository) 
            : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
        }

        public List<Partner> GetAllPartners()
        {
            var translator = new CompanyTypeEnumTranslator();
            var entities = context.PARTINT_PARTNERS.ToList();
            if (entities != null && entities.Count > 0)
            {
                List<Partner> partners = new List<Partner>(entities.Count);
                foreach (var entity in entities)
                {
                    partners.Add(new Partner()
                    {
                        ApiClientId = entity.APICLIENTID,
                        CompanyId = entity.COMPANYID.ToInt(),
                        CompanyType = translator.TranslateCompanyType(entity.BS__EMS_COMPANY.COMPANYTYPEID.ToInt()),
                        DefaultAdvisorId = entity.DEFAULTADVISORID?.ToInt(),
                        Id = entity.PARTNERID.ToInt(),
                        SsoProviderId = entity.SSOPROVIDERID?.ToInt(),
                        UserId = entity.USERID?.ToInt()
                    });
                }
                return partners;
            }
            return new List<Partner>();
        }

        public Partner GetPartnerByUserId(int userId)
        {
            return Map(context.PARTINT_PARTNERS.FirstOrDefault(x => x.USERID == userId));
        }

        public Dictionary<string,string> GetPartnerDictionary(int partnerId)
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

        public int? GetPartnerIdByUserId(int userId)
        {
            var entity = context.PARTINT_PARTNERS.FirstOrDefault(x => x.USERID == userId);
            if (entity != null)
            {
                return entity.PARTNERID.ToInt();
            }
            return null;
        }

        public bool HasPartnerRelationShip(int companyId, int partnerId)
        {
            return context.PARTINT_ISSUERS.Any(x => x.COMPANYID == companyId && x.PARTNERID == partnerId);
        }

        public bool TryGetNotificationPartnerId(int typetemplateid, out int? partnerId)
        {
            partnerId = null;
            var entity = context.PARTINT_NOTIFICATIONS.FirstOrDefault(x => x.TYPETEMPLATEID == typetemplateid);
            if (entity != null)
            {
                partnerId = entity.PARTNERID.ToInt();
                return true;
            }
            return false;
        }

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
