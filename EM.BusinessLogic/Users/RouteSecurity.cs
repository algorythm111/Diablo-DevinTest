namespace EM.BusinessLogic.Users
{
    /// <summary>
    /// Value type that describes route security access for a given role
    /// </summary>
    public class RouteSecurity
    {
        /// <summary>
        /// API route, such as /api/equityholder
        /// </summary>
        public string Route { get; private set; }

        /// <summary>
        /// Role that this security definition belongs to
        /// </summary>
        public int RoleID { get; private set; }

        /// <summary>
        /// Is the HTTP verb GET allowed?
        /// </summary>
        public bool CanHttpGet { get; private set; }

        /// <summary>
        /// Is the HTTP verb POST allowed?
        /// </summary>
        public bool CanHttpPost { get; private set; }

        /// <summary>
        /// Is the HTTP verb PUT allowed?
        /// </summary>
        public bool CanHttpPut { get; private set; }

        /// <summary>
        /// Is the HTTP verb DELETE allowed?
        /// </summary>
        public bool CanHttpDelete { get; private set; }

        public RouteSecurity(string route, int roleID, bool canHttpGet, bool canHttpPost, bool canHttpPut, bool canHttpDelete)
        {
            Route = route;
            RoleID = roleID;
            CanHttpGet = canHttpGet;
            CanHttpPost = canHttpPost;
            CanHttpPut = canHttpPut;
            CanHttpDelete = canHttpDelete;
        }
    }
}
