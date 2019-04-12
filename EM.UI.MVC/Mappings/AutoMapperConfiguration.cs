using System.Reflection;
using AutoMapper;
using log4net;

namespace EM.UI.MVC.Mappings
{
    /// <summary>
    /// Global automapper configuration
    /// </summary>
    public static class AutoMapperConfiguration
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Call this on app start
        /// </summary>
        public static void Configure()
        {
            log.Debug("Automapper is initializing");
            Mapper.Initialize(config =>
            {
                // wire up DTO to VM maps

                // wire up VM to DTO maps

            });
            log.Debug("Automapper initialization complete");
        }
    }
}