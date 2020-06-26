using EM.Utilities.Extensions;
using FluentAssertions;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.ExtensionTests
{
    public class StringExtensionsTest
    {
        [Theory]
        [InlineData("helloWorld", "helloWorld")]
        [InlineData("HelloWorld", "helloWorld")]
        [InlineData("helloworld", "helloworld")]
        [InlineData("HELLOWORLD", "hELLOWORLD")]
        [Trait("TestCategory", "UnitTest")]
        public void FormatCamelCase_Should_LowerCaseFirstLetter(string data, string expected)
        {
            // Act
            string formated = data.FormatCamelCase();

            // Assert
            formated.Should().Be(expected);
        }
    }
}
