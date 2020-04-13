using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards
{
    public abstract class ProfitInterest : RestrictedAward, IProfitInterest
    {
        public decimal GrantPrice { get; set; }
        public ProfitInterestVestingType VestingType => ProfitInterestVestingType.Time;
    }
}
