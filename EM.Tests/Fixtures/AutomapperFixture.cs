using EM.Services.Mappings;

namespace EM.Tests.Fixtures
{
    public static class AutomapperFixture
    {
        public static bool IsInitialized { get; private set; }

        static AutomapperFixture()
        {
            Initialize();
        }
        
        private static readonly object lockObj = new object();
        public static void Initialize()
        {
            lock (lockObj)
            {
                if (!IsInitialized)
                {
                    IsInitialized = true;
                    AutoMapperConfiguration.Configure();
                }
            }
        }
    }
}
