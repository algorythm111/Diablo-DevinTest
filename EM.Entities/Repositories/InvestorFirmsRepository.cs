using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.InvestorView;
using EM.Entities.Helpers;
using EM.Entities.InvestorView;
using EM.Utilities.Extensions;

namespace EM.Entities.Repositories
{
    public class InvestorFirmsRepository : IInvestorFirmsRepository
    {
        private static readonly LinkStatusTypeTranslator _linkStatusTypeTranslator =
            new LinkStatusTypeTranslator();

        private readonly IOracleContext _context;

        public InvestorFirmsRepository(IOracleContext oracleContext)
        {
            _context = oracleContext;
        }

        public async Task<IList<InvestorFirmCompanyLink>> GetLinkedFirmsAsync(int companyId,
            CancellationToken token)
        {
            IQueryable<INV_FIRM_COMPANY_LINK> query = _context.INV_FIRM_COMPANY_LINKS
                .AsNoTracking()
                .Include(l => l.EMS_COMPANY)
                .Include(l => l.INV_COMPANY)
                .Include(l => l.INV_FIRM)
                .Include(l => l.CREATEDBY)
                .Include(l => l.LASTMODIFIEDBY)
                .Where(l => l.COMPANYID == companyId);

            IList<InvestorFirmCompanyLink> results = await MapResults(query, token);
            return results;
        }

        private static async Task<IList<InvestorFirmCompanyLink>> MapResults(IQueryable<INV_FIRM_COMPANY_LINK> query,
            CancellationToken token)
        {
            List<INV_FIRM_COMPANY_LINK> materializedEntities = await query.ToListAsync(token);

            return materializedEntities
                .Select(l => new InvestorFirmCompanyLink
                {
                    CompanyId = l.COMPANYID.ToInt(),
                    CompanyName = l.EMS_COMPANY.COMPANYNAME,
                    Id = l.ID,
                    InvestorCompanyId = l.INVCOMPANYID,
                    InvestorCompanyName = l.INV_COMPANY.NAME,
                    InvestorFirmId = l.INVFIRMID,
                    InvestorFirmName = l.INV_FIRM.NAME,
                    LinkCreated = l.RECORDCREATIONDATE.ToLocalTime().DateTime,
                    LinkCreatedBy = l.CREATEDBY.LOGINID,
                    LinkModified = l.RECORDLASTUPDATED?.ToLocalTime().DateTime,
                    LinkModifiedBy = l.LASTMODIFIEDBY?.LOGINID,
                    Status = _linkStatusTypeTranslator.TranslateLinkStatus(l.STATUS)
                })
                .ToList();
        }
    }
}