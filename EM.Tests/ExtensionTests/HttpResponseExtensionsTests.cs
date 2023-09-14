using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;
using EM.DTO;
using EM.Services.Controllers;
using EM.Services.Helpers;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.ExtensionTests
{

    public class HttpResponseExtensionsTests : BaseTest
    {

        public HttpResponseExtensionsTests()
        {

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CreateNormalResponseTest()
        {
            // fabricate a dummy controller for its context
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, new TestPathProvider(""), SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository);
            var config = new HttpConfiguration();
            var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost/EM/api");
            var route = config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}");
            var routeData = new HttpRouteData(route, new HttpRouteValueDictionary { { "controller", "products" } });

            controller.ControllerContext = new HttpControllerContext(config, routeData, request);
            controller.Request = request;
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            var data = new Dictionary<string, string>();
            data.Add("1", "foo1");
            data.Add("2", "foo2");

            var response = request.CreateResponseMessage(data);

            var expectedData = data;
            var content = ((ObjectContent)response.Content).Value;
            var contentType = content.GetType();
            Assert.Equal(typeof(MetaData<Dictionary<string, string>>), contentType);
            var metaData = (MetaData<Dictionary<string, string>>)content;
            var actualData = metaData.Data;

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expectedData, actualData);

        }


    }
}
