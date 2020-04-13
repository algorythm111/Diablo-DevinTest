using EM.BusinessLogic.Features.Enums;
using System;

namespace EM.Entities.Helpers
{
    public class FeatureCodeEnumTranslator
    {
        public FeatureCode TranslateFeatureCode(string featureCode)
        {
            string trimmedFeatureCode = featureCode.ToUpper().Trim();
            if (trimmedFeatureCode == "ONBOARDING") return FeatureCode.Onboarding;
            if (trimmedFeatureCode == "LONGSHARES") return FeatureCode.LongShares;
            if (trimmedFeatureCode == "DOCUMENTMANAGEMENT") return FeatureCode.DocumentManagement;
            throw new ArgumentException("Cannot translate " + featureCode + " to a FeatureCode enum");
        }

        public string TranslateFeatureCode(FeatureCode featureCode)
        {
            var type = typeof(FeatureCode);
            if (!Enum.IsDefined(type, featureCode))
            {
                throw new ArgumentOutOfRangeException($"Enumeration value is not defined (Enumeration Type: {type.Name}, Integer Value: {(int)featureCode}");
            }
            return Enum.GetName(type, featureCode);
        }
    }
}
