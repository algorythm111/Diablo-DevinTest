using EM.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.UtilityTests
{
    public class LazyEnumLookupTests
    {
        private enum TestEnums
        {
            Test1,
            Test2,
            TeSt3
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void Ctor_Should_MapNameToEnum()
        {
            // Act
            var uut = new LazyEnumLookup<TestEnums>();

            // Assert
            Assert.Equal(TestEnums.Test1, uut.Value[nameof(TestEnums.Test1).ToUpper()]);
            Assert.Equal(TestEnums.Test2, uut.Value[nameof(TestEnums.Test2).ToUpper()]);
            Assert.Equal(TestEnums.TeSt3, uut.Value[nameof(TestEnums.TeSt3).ToUpper()]);
        }
    }
}
