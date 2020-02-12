using System.Linq;
using EM.Entities;
using Xunit;

namespace EM.Tests.EntityTests
{
    public class EntityFrameworkTests
    {

        [Fact]
        [Trait("TestCategory", "Unit Test")]
        public void ValidModelTest()
        {
            // tests to verify that the model is valid.
            var context = new OracleContext();

            // grab all the roles as it is a small table. This will trigger the model build.
            var testQuery = context.BS__EMS_ROLES.AsNoTracking().ToList();

            // if we have data and it didn't explode during the model build, the model is fine
            Assert.NotEmpty(testQuery);

        }

        [Fact]
        [Trait("TestCategory", "Unit Test")]
        public void ViewConfigurationTest()
        {
            var context = new OracleContext();

            var ems_doc_link = context.V_EMS_P_DOC_LINK.Take(100).ToList();
            var ems_all_status_awards = context.V_EMS_ALL_STATUS_AWARDS.Take(100).ToList();
            var ems_all_awards = context.V_EMS_ALL_AWARDS.Take(100).ToList();

            Assert.NotEmpty(ems_doc_link);
            Assert.NotEmpty(ems_all_status_awards);
            Assert.NotEmpty(ems_all_awards);
        }
    }
}
