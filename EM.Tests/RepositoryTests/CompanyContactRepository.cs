using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class CompanyContactRepository : BaseTest
    {
        [Fact]
        public void DoTing()
        {
            var contacts = this.CompanyContactRepository.GetContacts(153323, 50, 1, new Dictionary<string, List<string>>()
            {
                {"distributionGroups", new List<string>(){ "CEO"} }
            },
            new DTO.Common.SortDTO()
            {
                SortColumn = "distributionGroups",
                SortDescending = false
            });
        }
    }
}
