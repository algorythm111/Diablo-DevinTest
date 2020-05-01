using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public static class ReverseBlackoutPeriodEnumMapping
    {
        public static List<BlackoutTransactionType> MapBlackoutTransactionTypeCollection(List<string> transactionTypes)
        {
            return transactionTypes.Select(t => t.GetValueFromDescription<BlackoutTransactionType>()).ToList();
        }
    }
}
