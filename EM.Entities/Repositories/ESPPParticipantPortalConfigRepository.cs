using System;
using System.Linq;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Companies;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPParticipantPortalConfigRepository : SessionInfoRepository, IESPPParticipantPortalConfigRepository
    {
        private static readonly log4net.ILog Log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPParticipantPortalConfigRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public ESPPParticipantPortalConfig GetEsppParticipantPortalConfig(int companyId)
        {
            ESPPParticipantPortalConfig pp = new ESPPParticipantPortalConfig();
            var entity = context.EMS_COMPANY_EXTENDED.FirstOrDefault(x => x.COMPANYID == companyId);
            if (entity == null)
            {
                pp = null;
            }
            else
            {
                pp.CompanyId = entity.COMPANYID.ToInt();
                pp.ShowEsppWizard = entity.SHOWESPPWIZARD == "Y" ;
                pp.EsppChangeElectionMsg = entity.ESPP_CHANGE_ELECTION_MSG;
                pp.EsppDeclineElectionMsg = entity.ESPP_DECLINE_ELECTION_MSG;
                pp.EsppInitialEnrElecMsg = entity.ESPP_INITIAL_ENR_ELECTION_MSG;
            }
            return pp;
        }

        [Transaction]
        public ISaveResult SaveEsppParticipantPortalConfig(int companyId, int userId,ESPPParticipantPortalConfig participantPortal)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                Entities.Companies.EMS_COMPANY_EXTENDED entity= context.EMS_COMPANY_EXTENDED.FirstOrDefault(x=> x.COMPANYID == companyId);
                if (entity == null)
                {
                    entity = new EMS_COMPANY_EXTENDED();
                    context.EMS_COMPANY_EXTENDED.Add(entity);
                }
                entity.SHOWESPPWIZARD = participantPortal.ShowEsppWizard ? "Y" :"N";
                entity.COMPANYID = participantPortal.CompanyId;
                entity.ESPP_CHANGE_ELECTION_MSG = participantPortal.EsppChangeElectionMsg;
                entity.ESPP_DECLINE_ELECTION_MSG = participantPortal.EsppDeclineElectionMsg;
                entity.ESPP_INITIAL_ENR_ELECTION_MSG = participantPortal.EsppInitialEnrElecMsg;
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception  e)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving Participant Portal Configuration");
                    Log.Error("There was an error saving the Participant Portal Configuration", e);
                    return result;
                }

                return result;
            }
        }
    }
}
;