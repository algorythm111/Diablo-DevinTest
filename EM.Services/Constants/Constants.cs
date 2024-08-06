using System;

namespace EM.Services.Constants
{
    /// <summary>
    /// Constants class which provide constant and static value to caller.
    /// </summary>
    public class Constants
    {

        /// <summary>
        /// The Dundas BI viewer username.
        /// </summary>
        public const string DundasBIViewerUsername = "rswaminathan_power";

        /// <summary>
        /// The Dundas BI viewer password.
        /// </summary>
        public const string DundasBIViewerPassword = "P@ssword1";

        /// <summary>
        /// The view options represent are defined in the dundas.viewoptions.js in the instance folder.
        /// Possibilites include: none, viewonlynoplayground, viewonly, menuonly, menutoolbar, and menutoolbartaskbar.
        /// </summary>
        public const string ViewOptions = "viewonly";
    }
}