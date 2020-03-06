using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class Section16RepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSection16EventsTest()
        {
            var companyId = 153774; // QA-Diablo Unit Test Only

            var events = Section16Repository.GetSection16Events(companyId, 10000, 1);
            Assert.NotEmpty(events);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFilingDateTest()
        {
            var companyId = 153774;
            var id = 5732746; // thomas, demaryius
            var newDate = DateTime.Now.Date;

            var result = Section16Repository.UpdateFilingDate(companyId, id, newDate);
            Assert.True(result.Successful);

            var events = Section16Repository.GetSection16Events(companyId, 10000, 1);
            var ev = events.First(x => x.Id == id);
            Assert.Equal(ev.FilingDate,newDate);

        }
    }
}
