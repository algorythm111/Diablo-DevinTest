using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Lookup;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NSubstitute;
using System.Collections.Generic;
using System.Web.Helpers;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Features
{
    public class FeatureServiceIntegrationTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void Test()
        {
            string body = System.IO.File.ReadAllText(@"C:\Users\jhalstead\Desktop\Notes\body.json");
            IFeatureService uut = this.FeatureService;
            //var jbody = JArray.Parse(body);
            //Dictionary<string, string> bodyDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(body);
            uut.HandleNotificationWebhook(this.Sendgrid.GetBodyReader(body));
        }
    }
}
