using System.Linq;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Validation;
using FluentAssertions;
using FluentValidation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Securities
{
    public class IsinValidatorTests
    {
        private readonly IsinSecurityValidator validator = new IsinSecurityValidator();

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null, true)] // Optional values are always valid
        [InlineData("AG0000000000", true)] // Simplest valid value
        [InlineData("US0378331005", true)] // Good checksum
        [InlineData("US-037833100-5", false)] // Good checksum, with dashes
        [InlineData("US 037833100 5", false)] // Good checksum, with spaces
        [InlineData("US0378331000", false)] // Bad checksum
        [InlineData("000000000000", false)] // Bad country code
        [InlineData("US000000000", false)] // Too short
        [InlineData("US00000000-0", false)] // Too short with dash
        [InlineData("US00000000000", false)] // Too long
        public void IsValidTests(string input, bool result)
        {
            validator.Validate(new Security() { ISIN = input }).IsValid.Should().Be(result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void When_validation_fails_the_default_error_should_be_set()
        {
            var result = validator.Validate(new Security { ISIN = "foo" });
            result.Errors.Single().ErrorMessage.Should().Be("'ISIN' is not a valid International Securities Identification Number.");
        }

        private class IsinSecurityValidator : AbstractValidator<Security>
        {
            public IsinSecurityValidator()
            {
                RuleFor(x => x.ISIN).Isin();
            }
        }
    }
}

