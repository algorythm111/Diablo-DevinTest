using EM.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.UtilityTests
{
    public class LazyEnumNameLookupTests
    {
        private enum TestEnums
        {
            Test1,
            Test2,
            TeSt3
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void Ctor_Should_MapToEnumName()
        {
            // Act
            var uut = new LazyEnumNameLookup<TestEnums>();

            // Assert
            Assert.Equal(nameof(TestEnums.Test1), uut.Value[TestEnums.Test1]);
            Assert.Equal(nameof(TestEnums.Test2), uut.Value[TestEnums.Test2]);
            Assert.Equal(nameof(TestEnums.TeSt3), uut.Value[TestEnums.TeSt3]);
        }
    }
}
