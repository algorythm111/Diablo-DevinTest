using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    public class SecurityEnumTranslatorTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateSecurityTypeToEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = "COMMON STOCK";
            var result = translator.TranslateSecurityType(code);
            Assert.Equal(SecurityType.CommonStock, result);

            code = "CONVERTIBLE DEBT";
            result = translator.TranslateSecurityType(code);
            Assert.Equal(SecurityType.ConvertibleDebt, result);

            code = "PREFERRED STOCK - CONVERTIBLE";
            result = translator.TranslateSecurityType(code);
            Assert.Equal(SecurityType.PreferredStockConvertible, result);

            code = "PREFERRED STOCK - NONCONVERTIBLE";
            result = translator.TranslateSecurityType(code);
            Assert.Equal(SecurityType.PreferredStockNonConvertible, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateSecurityTypeFromEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = SecurityType.CommonStock;
            var result = translator.TranslateSecurityType(code);
            Assert.Equal(12, result);

            code = SecurityType.ConvertibleDebt;
            result = translator.TranslateSecurityType(code);
            Assert.Equal(184, result);

            code = SecurityType.PreferredStockConvertible;
            result = translator.TranslateSecurityType(code);
            Assert.Equal(13, result);

            code = SecurityType.PreferredStockNonConvertible;
            result = translator.TranslateSecurityType(code);
            Assert.Equal(500, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGeneralBasisToEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = "A";
            var result = translator.TranslateGeneralBasis(code);
            Assert.Equal(GeneralBasis.Average, result);

            code = "C";
            result = translator.TranslateGeneralBasis(code);
            Assert.Equal(GeneralBasis.Close, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGeneralBasisFromEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = GeneralBasis.Average;
            var result = translator.TranslateGeneralBasis(code);
            Assert.Equal("A", result);

            code = GeneralBasis.Close;
            result = translator.TranslateGeneralBasis(code);
            Assert.Equal("C", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateIssueStatusToEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = "A";
            var result = translator.TranslateIssueStatus(code);
            Assert.Equal(IssueStatus.Active, result);

            code = "C";
            result = translator.TranslateIssueStatus(code);
            Assert.Equal(IssueStatus.Cancelled, result);

            code = "R";
            result = translator.TranslateIssueStatus(code);
            Assert.Equal(IssueStatus.Repurchased, result);

            code = "T";
            result = translator.TranslateIssueStatus(code);
            Assert.Equal(IssueStatus.Transferred, result);

            code = "S";
            result = translator.TranslateIssueStatus(code);
            Assert.Equal(IssueStatus.Split, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateIssueStatusFromEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = IssueStatus.Active;
            var result = translator.TranslateIssueStatus(code);
            Assert.Equal("A", result);

            code = IssueStatus.Cancelled;
            result = translator.TranslateIssueStatus(code);
            Assert.Equal("C", result);

            code = IssueStatus.Repurchased;
            result = translator.TranslateIssueStatus(code);
            Assert.Equal("R", result);

            code = IssueStatus.Transferred;
            result = translator.TranslateIssueStatus(code);
            Assert.Equal("T", result);

            code = IssueStatus.Split;
            result = translator.TranslateIssueStatus(code);
            Assert.Equal("S", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateConvertibleSecurityIssueStatusToEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = "P";
            var result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal(SeedCapitalSecurityIssueStatus.Pending, result);

            code = "A";
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal(SeedCapitalSecurityIssueStatus.Active, result);

            code = "C";
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal(SeedCapitalSecurityIssueStatus.Converted, result);

            code = "H";
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal(SeedCapitalSecurityIssueStatus.CashRepayment, result);

            code = "D";
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal(SeedCapitalSecurityIssueStatus.Deleted, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateConvertibleSecurityIssueStatusFromEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = SeedCapitalSecurityIssueStatus.Pending;
            var result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal("P", result);

            code = SeedCapitalSecurityIssueStatus.Active;
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal("A", result);

            code = SeedCapitalSecurityIssueStatus.Converted;
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal("C", result);

            code = SeedCapitalSecurityIssueStatus.CashRepayment;
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal("H", result);

            code = SeedCapitalSecurityIssueStatus.Deleted;
            result = translator.TranslateSeedCapitalSecurityIssueStatus(code);
            Assert.Equal("D", result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateIssueTypeToEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = "D";
            var result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.Dividend, result);

            code = "E";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.OptionExercise, result);

            code = "O";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.OptionRepurchase, result);

            code = "P";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.Purchase, result);

            code = "R";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.RestrictedStock, result);

            code = "A";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.SARExercise, result);

            code = "S";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.StockSale, result);

            code = "W";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.WarrantExercise, result);
            
            code = "N";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.TransferredShares, result);

            code = "C";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.ConvertibleDebtIssuance, result);

            code = "F";
            result = translator.TranslateIssueType(code);
            Assert.Equal(IssueType.SafeIssuance, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateIssueTypeFromEnumTest()
        {
            var translator = new SecurityEnumTranslator();

            var code = IssueType.Dividend;
            var result = translator.TranslateIssueType(code);
            Assert.Equal("D", result);

            code = IssueType.OptionExercise;
            result = translator.TranslateIssueType(code);
            Assert.Equal("E", result);

            code = IssueType.OptionRepurchase;
            result = translator.TranslateIssueType(code);
            Assert.Equal("O", result);

            code = IssueType.Purchase;
            result = translator.TranslateIssueType(code);
            Assert.Equal("P", result);

            code = IssueType.RestrictedStock;
            result = translator.TranslateIssueType(code);
            Assert.Equal("R", result);

            code = IssueType.SARExercise;
            result = translator.TranslateIssueType(code);
            Assert.Equal("A", result);

            code = IssueType.StockSale;
            result = translator.TranslateIssueType(code);
            Assert.Equal("S", result);

            code = IssueType.WarrantExercise;
            result = translator.TranslateIssueType(code);
            Assert.Equal("W", result);

            code = IssueType.TransferredShares;
            result = translator.TranslateIssueType(code);
            Assert.Equal("N", result);

            code = IssueType.ConvertibleDebtIssuance;
            result = translator.TranslateIssueType(code);
            Assert.Equal("C", result);

            code = IssueType.SafeIssuance;
            result = translator.TranslateIssueType(code);
            Assert.Equal("F", result);

        }

    }
}
