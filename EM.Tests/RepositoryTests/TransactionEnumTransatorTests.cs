using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class TransactionEnumTransatorTests
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("LongSharesSale", true, TransactionType.LongSharesSale)]
        public void GetLongShareSellTest(string code, bool useOracleCode, TransactionType expected){
            var transactionTranslator = new TransactionEnumTranslator();
            TransactionType actual = transactionTranslator.TranslateTransactionType(code, useOracleCode);
            Assert.Equal(actual, expected);
        }
    }
}
