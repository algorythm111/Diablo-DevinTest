using System;
using System.Linq;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.ExtensionTests
{
    public class ComparisonTests
    {
        [Fact]
        [Trait("TestCategory", "Unit Test")]
        public void DefaultValueTest()
        {
            var eqh = new EquityHolder();
            bool isDefault = eqh.FirstName.IsDefaultValue();
            Assert.Equal(true,isDefault);
        }

        [Fact]
        [Trait("TestCategory", "Unit Test")]
        public void NotDefaultValueTest()
        {
            var eqh = new EquityHolder();
            eqh.FirstName = "foo";
            bool isDefault = eqh.FirstName.IsDefaultValue();
            Assert.Equal(false, isDefault);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DefaultClassTest()
        {
            var eqh = new EquityHolder();
            bool isDefault = eqh.IsDefaultValue();
            // this class doesn't have a proper comparer so this should be false
            Assert.Equal(false, isDefault);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PublicInstancePropertiesEqualTest()
        {
            var class1 = new UserSessionDTO() { LoginId = "id1"};
            var class2 = new UserSessionDTO() { LoginId = "id1" }; 
            var class3 = new UserSessionDTO() { LoginId = "id3" }; 
            Assert.Equal(true, class1.PublicInstancePropertiesEqual(class2));
            Assert.Equal(false, class1.PublicInstancePropertiesEqual(class3));
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void NullKeySafeDictionaryTest()
        {
            var list = new[]
            {
                new {Key = (decimal?) 0, Value = "this 0"},
                new {Key = (decimal?) 1, Value = "this 1"},
                new {Key = (decimal?) null, Value = "this 2"},
                new {Key = (decimal?) 3, Value = "this 3"},
            }.ToList();

            var dict = list.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));

            Assert.Equal(list.Count, dict.Count + 1);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void NullValueSafeDictionaryTest()
        {
            var list = new[]
            {
                new {Key = (decimal?) 0, Value = "this 0"},
                new {Key = (decimal?) 1, Value = "this 1"},
                new {Key = (decimal?) 2, Value = (string) null },
                new {Key = (decimal?) 3, Value = "this 3"},
            }.ToList();

            var dict = list.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));

            Assert.Equal(list.Count, dict.Count + 1);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CorrectSafeDictionaryTest()
        {
            var list = new[]
            {
                new {Key = (decimal?) 0, Value = "this 0"},
                new {Key = (decimal?) 1, Value = "this 1"},
                new {Key = (decimal?) 2, Value = "this 2"},
                new {Key = (decimal?) 3, Value = "this 3"},
            }.ToList();

            var dict = list.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));

            Assert.Equal(list.Count, dict.Count);
        }

    }
}
