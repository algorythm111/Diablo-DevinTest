namespace EM.UI.MVC
{
    /// <summary>
    /// This should only be called from global.asax for a 1 time start on application start
    /// </summary>
    public static class Bootstrapper
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Loads common data into the server's cache. It must be anonymous accessible, as we aren't authenticated.
        /// </summary>
        public static void Initialize()
        {

        }

    }
}