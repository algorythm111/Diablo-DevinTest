using System.Threading.Tasks;
using Microsoft.Owin;

namespace EM.Tests.Helpers
{
    public class TestMiddleware : OwinMiddleware
    {
        public TestMiddleware(OwinMiddleware next) : base(next)
        {
        }

        public override async Task Invoke(IOwinContext context)
        {
            context.Request.RemoteIpAddress = "0.0.0.0";
            await Next.Invoke(context);
        }
    }
}
