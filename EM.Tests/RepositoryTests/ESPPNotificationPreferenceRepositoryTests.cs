using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using EM.Tests.DataGeneration;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPNotificationPreferenceRepositoryTests : BaseTest
    {
        private const int _companyId = 106371;  // abcc sample company
        private const int _userId = 3957238;    // wizard

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPNotificationPreferenceTest()
        {
            // This call exercises both the Get & Save methods  -  if no preference exists, saves a brand new one.
            var pref = ESPPNotificationPreferenceRepository.GetESPPNotificationPreferences(_companyId, _userId, (int) RoleEnum.ESPP_Plan_Admin);
            Assert.NotEqual(0, pref.NotificationPreferenceId);

            // verify we only have 1
            var allCompanyPrefs = Database.ESPP_NOTIFICATION_PREFERENCE.Where(np => np.COMPANYID == _companyId);
            Assert.Equal(1, allCompanyPrefs.Count());

            // verify the one we pull out, is the one we got earlier
            Assert.Equal(pref.NotificationPreferenceId, allCompanyPrefs.First().NOTIFICATIONPREFERENCEID);

            
        }
    }
}



