using System;

namespace EM.Services.Constants
{
    /// <summary>
    /// Constants class which provide constant and static value to caller.
    /// </summary>
    public class Constants
    {

        /// <summary>
        /// The Logi viewer username. This is Tempory and will be removed once Logi Logon API is integrated
        /// </summary>
        public const string LogiUsername = "rswaminathan_power";

        /// <summary>
        /// The Logi viewer password. This is Tempory and will be removed once Logi Logon API is integrated
        /// </summary>
        public const string LogiPassword = "P@ssword1";

        /// <summary>
        /// The view options represent are defined in the dundas.viewoptions.js in the instance folder.
        /// Possibilites include: none, viewonlynoplayground, viewonly, menuonly, menutoolbar, and menutoolbartaskbar.
        /// </summary>
        public const string ViewOptions = "viewonly";
    }
}