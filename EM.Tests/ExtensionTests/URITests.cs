using System;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.ExtensionTests
{
    public class URITests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetAPIPathLocalTest()
        {
            var url = new Uri(@"http://localhost/EM/API/ACCOUNT/ROLE");
            string desiredSegment = url.GetAPIPath(true);
            string expectedSegmenet = @"/API/ACCOUNT/ROLE";
            Assert.Equal(expectedSegmenet,desiredSegment);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetAPIPathRemoteTest()
        {
            var url = new Uri(@"https://engspl4.easiadmin.com/em/api/home");
            string desiredSegment = url.GetAPIPath(true);
            string expectedSegmenet = @"/API/HOME";
            Assert.Equal(expectedSegmenet.ToLower(), desiredSegment.ToLower());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void StripIDsTest()
        {
            var url = new Uri(@"https://engspl4.easiadmin.com/em/api/equityholder/541953");
            string desiredSegment = url.GetAPIPath(true,true);
            string expectedSegmenet = @"/API/EQUITYHOLDER";
            Assert.Equal(expectedSegmenet.ToLower(), desiredSegment.ToLower());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void DontStripIDsTest()
        {
            var url = new Uri(@"https://engspl4.easiadmin.com/em/api/equityholder/541953");
            string desiredSegment = url.GetAPIPath(true, false);
            string expectedSegmenet = @"/API/EQUITYHOLDER/541953";
            Assert.Equal(expectedSegmenet.ToLower(), desiredSegment.ToLower());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetSubdomainTest()
        {
            var uri = new Uri(@"http://somecompany.easiadmin.com/someroute/12345");
            string subdomain = uri.GetSubdomain();
            Assert.Equal("somecompany",subdomain);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetComplexSubdomainTest()
        {
            var uri = new Uri(@"http://abc.efg.hik.easiadmin.com/someroute/12345");
            string subdomain = uri.GetSubdomain();
            Assert.Equal("abc.efg.hik", subdomain);
        }

    }
}
