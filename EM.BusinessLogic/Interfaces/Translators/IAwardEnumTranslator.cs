using EM.BusinessLogic.Awards.Enums;
using System.Collections.Generic;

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
        CancellationReason TranslateCancellationReason(string code, string comment = null);
        string TranslateCancellationReason(CancellationReason code, ExpenseTreatment? expenseTreatment = null);
        string TranslateCancellationReasonCode(CancellationReason? code, ExpenseTreatment? expenseTreatment);
    }
}
