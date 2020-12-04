using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class FeatureFilterKeyEnumTranslator
    {
        private static Lazy<Dictionary<FeatureFilterKey, string>> _filterKeyLookup = new LazyEnumNameLookup<FeatureFilterKey>();

        [Transaction]
        internal string GetName(FeatureFilterKey filterKey)
        {
            return _filterKeyLookup.Value[filterKey];
        }
    }
}
