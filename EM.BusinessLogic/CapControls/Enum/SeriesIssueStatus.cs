using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.Enum
{
    public enum SeriesIssueStatus
    {
        Active = 1,
        Surrended = 2,
        TransferredGifted = 3,
        Terminated = 4,
        FullyExercised = 5,
        Cancelled = 6,
        PartiallyExercised = 7,
        Deleted = 8,
        SplitCancelled = 9,
        ConvertedDebt = 10,
        PartiallyConverted = 11,
        ConvertedPreferred = 12,
        Expired = 13,
        Forfeit = 14
    }

}
