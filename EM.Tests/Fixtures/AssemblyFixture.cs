using System.Net;
using EM.Entities;
using EM.Services.Mappings;

namespace EM.Tests.Fixtures
{
    public static class AssemblyFixture 
    {
        private static bool _isInitialized;

        public static void Initialize(IOracleContext databaseContext)
        {
            if (!_isInitialized)
            {
                _isInitialized = true;
                databaseContext.Database.Initialize(false);
                //AutoMapperConfiguration.Configure();
                ServicePointManager.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) =>
                    {
                        return true;
                    };
            }
        }


    }
}
