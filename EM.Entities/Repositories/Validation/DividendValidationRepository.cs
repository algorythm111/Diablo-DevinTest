using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories.Validation
{
    public class DividendValidationRepository : BaseRepository, IDividendValidationRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IDividendRepository _dividendRepository;

        public DividendValidationRepository(IOracleContext dbContext, IDividendRepository dividendRepository) : base(dbContext)
        {
            _dividendRepository = dividendRepository;
        }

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
