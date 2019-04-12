using EM.Services.Mappings;

namespace EM.Tests.Fixtures
{
    public static class AutomapperFixture
    {
        public static bool IsInitialized { get; private set; }

        static AutomapperFixture()
        {
            if (!IsInitialized)
            {
                IsInitialized = true;
                AutoMapperConfiguration.Configure();
            }
        }

        public static void Initialize()
        {
            if (!IsInitialized)
            {
                IsInitialized = true;
                AutoMapperConfiguration.Configure();
            }
        }
    }
}
