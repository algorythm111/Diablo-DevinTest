using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public static class ReverseBlackoutPeriodEnumMapping
    {
        [Transaction]
        public static List<BlackoutTransactionType> MapBlackoutTransactionTypeCollection(List<string> transactionTypes)
        {
            return transactionTypes.Select(t => t.GetValueFromDescription<BlackoutTransactionType>()).ToList();
        }
    }
}
