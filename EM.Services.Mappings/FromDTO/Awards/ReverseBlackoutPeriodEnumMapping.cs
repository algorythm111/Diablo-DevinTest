using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public static class ReverseBlackoutPeriodEnumMapping
    {
        [Trace]
        public static List<BlackoutTransactionType> MapBlackoutTransactionTypeCollection(List<string> transactionTypes)
        {
            return transactionTypes.Select(t => t.GetValueFromDescription<BlackoutTransactionType>()).ToList();
        }
    }
}
