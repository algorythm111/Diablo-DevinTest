using EM.Utilities;
using FluentAssertions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class PersistenceHelperTests
    {
        public class CreateRegexSelector : BaseTest
        {
            [Theory]
            [InlineData("", false)]
            [InlineData("first", false)]
            [InlineData("first.second", false)]
            [InlineData("first.second@", false)]
            [InlineData("first.second@domain", true)]
            [InlineData("first.second@domain.", false)]
            [InlineData("first.second@domain.top", true)]
            [InlineData(".second@domain.top", false)]
            [InlineData("second@domain.top", true)]
            [InlineData("@domain.top", false)]
            [Trait("TestCategory", "IntegrationTest")]
            public void EmailRegex(string data, bool match)
            {
                // Arrange
                // Act
                decimal? result = this.Database.Database
                    .SqlQuery<decimal?>($"select REGEXP_INSTR('{data}', '{ConstantProvider.SimpleEmailRegexPattern}') as data from dual")
                    .First();

                // Assert
                (result > 0).Should().Be(match);
            }

            [Theory]
            [InlineData("", false)]
            [InlineData("123456789", false)]
            [InlineData("1234567890", true)]
            [InlineData("12345678901234", true)]
            [InlineData("123456789012345", false)]
            [InlineData("12345678901a", false)]
            [Trait("TestCategory", "IntegrationTest")]
            public void PhoneRegex(string data, bool match)
            {
                // Arrange
                // Act
                decimal? result = this.Database.Database
                    .SqlQuery<decimal?>($"select REGEXP_INSTR('{data}', '{ConstantProvider.SimplePhoneRegexPattern}') as data from dual")
                    .First();

                // Assert
                (result > 0).Should().Be(match);
            }
        }
    }
}
