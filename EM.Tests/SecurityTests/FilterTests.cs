using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.SecurityTests
{
    
    public class FilterTests : BaseTest
    {
        
        public FilterTests()
        {
            
        }

        // disabled until we work out the TEst Server
        public void SecurityResponseHeadersFilterTest()
        {
            throw new NotImplementedException();
            //var setup = SessionScaffolder;
            //var suid = setup.DirectSessionGeneration(DefaultUser);

            //// use http pipeline to call something to activate the filter
            //var client = HttpClientFactory.Create();
            //client.BaseAddress = new Uri(ConfigurationManager.AppSettings["RestClientURL"]);
            //client.DefaultRequestHeaders.Accept.Clear();
            //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //client.DefaultRequestHeaders.Add("Authorization", "Bearer " + loginData["access_token"]);

            //var response = client.GetAsync("account").Result;

            //var header = response.Headers.FirstOrDefault(x => x.Key == "Cache-Control").Value.ToList().FirstOrDefault();

            //Assert.NotNull(header);
            //Assert.Equal("private", header); // could also be no-cache with other http clients (restsharp)
            
        }

    }
}
