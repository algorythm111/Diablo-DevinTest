using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Services.Mappings;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class LookupMapperTests
    {
        public LookupMapperTests()
        {
            AutoMapperConfiguration.Configure();
        }

        private LookupValueDomain GetLookValueDomain(int id, string value, string description, bool parent = true )
        {

            var lookupValue = new LookupValueDomain
            {
                Id = id,
                Value = value,
                Description = description,
                ParentLookupValue = null
            };

            if (parent)
            {
                lookupValue.ParentLookupValue = GetLookValueDomain(892360, "USA", "United States", false);
            }


            return lookupValue;
        }

        private LookupCategoryDomain GetLookupCategoryDomain(int id, string category, bool parent = true)
        {
            var lookupCategory = new LookupCategoryDomain
            {
                Id = id,
                Category = category,
                LookupValues = parent ? new List<LookupValueDomain> { GetLookValueDomain(892363, "AK", "Alaska") } : new List<LookupValueDomain>(),
                ParentLookupCategory = null
            };

            if (parent)
            {
                lookupCategory.ParentLookupCategory = GetLookupCategoryDomain(6, "Country", false);
            }

            return lookupCategory;
        }

        [Fact]
        public void LookupCategoryDTOTest()
        {
            var lookup = GetLookupCategoryDomain(1, "States / Provinces");
            var dto = Mapper.Map<LookupCategoryDTO>(lookup);

            Assert.NotNull(dto);
            Assert.Equal(lookup.Id, dto.Id);
            Assert.Equal(lookup.Category, dto.Category);
            Assert.Equal(lookup.LookupValues.Count, dto.LookupValues.Count);
            Assert.Equal(lookup.IsValues, dto.IsValues);
            Assert.Equal(lookup.ParentLookupCategory.Id, dto.ParentLookupCategory.Id);
            Assert.Equal(lookup.ParentLookupCategory.Category, dto.ParentLookupCategory.Category);
        }

    }
}