using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.ESPP;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPParticipantPortalConfigRepositoryTests: BaseTest
    {
        [Fact]
        public void GetParticipantPortalConfig()
        {
            int companyid = 106371;
            var pp = EsppParticipantPortalConfigRepository.GetEsppParticipantPortalConfig(companyid);
        }

        [Fact]
        public void SaveParticipantPortalConfig()
        {
            int companyId = 106371;
            var pp = EsppParticipantPortalConfigRepository.GetEsppParticipantPortalConfig(companyId);
            EsppParticipantPortalConfigRepository.SaveEsppParticipantPortalConfig(companyId, 0, pp);
        }
    }
}
