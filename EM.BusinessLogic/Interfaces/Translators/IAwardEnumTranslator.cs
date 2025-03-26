using EM.BusinessLogic.Awards.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Translators
{
    public interface IAwardEnumTranslator
    {
        Dictionary<AwardType, List<string>> AwardTypeDbValues { get; }
        AwardType TranslateAwardType(string code);
        string TranslateAwardType(AwardType code);
        GrantStatus TranslateGrantStatus(string code);
        int TranslateGrantActionStatus(GrantActionStatus grantActionStatus);
        PerformanceAwardType TranslatePerformanceAwardType(int code);
        AwardType TranslateBankingToHybridAwardType(AwardType awardType, bool isHybridModel, bool isPerformanceHybridEnabled);
    }
}
