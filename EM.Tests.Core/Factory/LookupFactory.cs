using EM.BusinessLogic.Lookup;
using EM.Entities.Enums;
using EM.Tests.Core.Enums;

namespace EM.Tests.Core.Factory
{
    public static class LookupFactory
    {
        public static LookupCategoryValueDomain CreateLookup(int category, string value = null, string description = null)
        {
            value = value ?? StaticRandom.GetString();
            description = description ?? StaticRandom.GetString();

            return new LookupCategoryValueDomain
            {
                Id = category,
                Value = value,
                Description = description
            };
        }

        public static LookupCategoryValueDomain CreateLookup(LookupCategory category, string value = null, string description = null)
        {
            return CreateLookup((int)category, value, description);
        }

        public static LookupCategoryValueDomain CreateLookup(LookupCategories category, string value = null, string description = null)
        {
            return CreateLookup((int)category, value, description);
        }
    }
}
