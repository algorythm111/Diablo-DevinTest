using System;
using System.Data.Entity;
using System.Linq;
using EM.BusinessLogic.CapControls;
using EM.Entities.Repositories;
using Xunit;

namespace EM.Tests.BusinessObjectTests.CapControls
{
    public class TransferDataResultTests : BaseTest
    {

        [Fact]
        [Trait("TestCategory", "BusinessObjectTest")]
        public void NoErrorsAndNoSharesTest()
        {
            var actual = new TransferDataResult();

            Assert.True(actual.HasErrors == false);
            Assert.True(actual.HasSharesNotSent == false);
            Assert.True(actual.Errors.Count == 0);
            Assert.True(actual.SharesNotSent.Count == 0);
        }

        [Fact]
        [Trait("TestCategory", "BusinessObjectTest")]
        public void HasErrorsAndSharesNotSentTest()
        {
            var actual = new TransferDataResult();
            actual.AddError("this is an error");
            var shareNotSent = new SharesNotSent()
            {
                categoryName = "test",
                errorDescr = "test this erro",
                joinId = "blah",
                recordKeyInfo = "recordkey"
            };
            actual.AddShare(shareNotSent);

            Assert.True(actual.HasErrors == true);
            Assert.True(actual.HasSharesNotSent == true);
            Assert.True(actual.Errors.Count == 1);
            Assert.True(actual.SharesNotSent.Count == 1);
        }
    }
}
