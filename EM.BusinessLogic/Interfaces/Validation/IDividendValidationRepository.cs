using System;
using System.Collections.Generic;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IDividendValidationRepository
    {
        ISaveResult HasTaxEventBeenProcessed(int divEquivId, DateTime asOfDate, List<DEVestingSegment> deVestingSegments);
    }
}
