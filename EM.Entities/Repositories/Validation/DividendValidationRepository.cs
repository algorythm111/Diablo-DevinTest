using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories.Validation
{
    public class DividendValidationRepository : BaseRepository, IDividendValidationRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<DividendValidationRepository>();
        private readonly IDividendRepository _dividendRepository;

        public DividendValidationRepository(IOracleContext dbContext, IDividendRepository dividendRepository) : base(dbContext)
        {
            _dividendRepository = dividendRepository;
        }

        [Trace]
        public bool HasTaxEventBeenProcessed(DEUVestingScheduleDetails deuVestingScheduleDetails) 
        {
            //get latest vesting segments to prevent a tax event is processed in another page or screen while de vesting schedule modal is open in another
            var originalSegments = _dividendRepository.GetDEVestingSegments(deuVestingScheduleDetails.DivEquivId.ToInt(), deuVestingScheduleDetails.SelectedAsOfDate.ToDateTime());
            for (int i = 0, m = deuVestingScheduleDetails.DEVestingSegments.Count; i < m; i++)
            {
                var deVestingSegment = deuVestingScheduleDetails.DEVestingSegments[i];

                if (deVestingSegment.IsShareEditable != originalSegments[i].IsShareEditable)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
