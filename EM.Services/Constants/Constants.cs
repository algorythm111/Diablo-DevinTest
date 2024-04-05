using System;

namespace EM.Services.Constants
{
    /// <summary>
    /// Constants class which provide constant and static value to caller.
    /// </summary>
    public class Constants
    {
        /// <summary>
        /// The Dundas BI server URI.
        /// </summary>
        public static readonly Uri DundasBIServerUri = new Uri("https://emdevfea1.certent.com/PocInstance");

        /// <summary>
        /// The Dundas BI viewer username.
        /// </summary>
        public const string DundasBIViewerUsername = "rswaminathan_power";

        /// <summary>
        /// The Dundas BI viewer password.
        /// </summary>
        public const string DundasBIViewerPassword = "p@ssword";

        /// <summary>
        /// The view options represent are defined in the dundas.viewoptions.js in the instance folder.
        /// Possibilites include: none, viewonlynoplayground, viewonly, menuonly, menutoolbar, and menutoolbartaskbar.
        /// </summary>
        public const string ViewOptions = "viewonly";

         /// <summary>
        /// The Dundas BI Dashboard Widget ID
        /// </summary>
        public const string DundasBIDashboard = "8fd16792-8838-41f5-9ae9-9fcab78b9ef1";
    }
}