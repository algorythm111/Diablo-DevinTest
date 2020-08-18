using System.Reflection;
using AutoMapper;
using Serilog;

namespace EM.UI.MVC.Mappings
{
    /// <summary>
    /// Global automapper configuration
    /// </summary>
    public static class AutoMapperConfiguration
    {
        /// <summary>
        /// Call this on app start
        /// </summary>
        public static void Configure(ILogger logger)
        {
            logger.Debug("Automapper is initializing");
            Mapper.Initialize(config =>
            {
                // wire up DTO to VM maps

                // wire up VM to DTO maps

            });
            logger.Debug("Automapper initialization complete");
        }
    }
}