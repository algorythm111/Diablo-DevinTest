using EM.BusinessLogic.Features.Enums;
using EM.Utilities;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class FeatureCodeEnumTranslator
    {
        private static Lazy<Dictionary<string, FeatureCode>> _featureCodeLookup = new LazyEnumLookup<FeatureCode>();

        [Transaction]
        public FeatureCode TranslateFeatureCode(string featureCode)
        {
            if (_featureCodeLookup.Value.TryGetValue(featureCode.ToUpper(), out FeatureCode result))
            {
                return result;
            }
            throw new ArgumentException("Cannot translate " + featureCode + " to a FeatureCode enum");
        }

        [Transaction]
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
