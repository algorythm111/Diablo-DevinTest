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

        public ISaveResult HasTaxEventBeenProcessed(int divEquivId, DateTime asOfDate, List<DEVestingSegment> deVestingSegments)
        {
            var result = new SaveResult();
            // get latest vesting segments to prevent a tax event is processed in another page or screen while de vesting schedule modal is open in another
            var originalSegments = _dividendRepository.GetDEVestingSegments(divEquivId, asOfDate);
            for (int i = 0, m = deVestingSegments.Count; i < m; i++)
            {
                var deVestingSegment = deVestingSegments[i];

                if (deVestingSegment.IsShareEditable != originalSegments[i].IsShareEditable)
                {
                    result.Errors.Add("There was an error saving deu schedule. Please refresh grant details and try again.");
                    Log.Error("There was an error saving deu schedule. Please refresh grant details and try again.");
                    return result;
                }
            }

            return result;
        }
    }
}
