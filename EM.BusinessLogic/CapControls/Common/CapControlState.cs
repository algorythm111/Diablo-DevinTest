using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
//using System.Runtime.Caching;
using System.Web;
using System.Xml.Linq;
//using CapControls.Common.InboundLogistics.Common;

namespace EM.BusinessLogic.CapControls.Common
{
	public static class CapControlsState
	{
        ///// <summary>
        ///// Current client id stored in session
        ///// </summary>
        public static int ClientId
        {
            get { return Convert.ToInt32(HttpContext.Current.Session["ClientID"].ToString(), CultureInfo.InvariantCulture); }
            set { HttpContext.Current.Session["ClientID"] = value; }
        }

        ///// <summary>
        ///// Current client id stored in session
        ///// </summary>
        //public static int ParentId
        //{
        //	get
        //	{
        //		if (HttpContext.Current.Session["CompanyParentId"] == null)
        //		{
        //			return 0;
        //		}
        //		else
        //		{
        //			return Convert.ToInt32(HttpContext.Current.Session["CompanyParentId"].ToString(), CultureInfo.InvariantCulture);
        //		}
        //	}
        //	set { HttpContext.Current.Session["CompanyParentId"] = value; }
        //}

        ///// <summary>
        ///// Name of the current client
        ///// </summary>
        //public static string ClientName
        //{
        //	get { return HttpContext.Current.Session["ClientName"].ToString(); }
        //	set { HttpContext.Current.Session["ClientName"] = value; }
        //}

        ///// <summary>
        ///// Current super client id stored in session
        ///// </summary>
        //public static int SuperClientId
        //{
        //	get { return Convert.ToInt32(HttpContext.Current.Session["SuperClientID"].ToString(), CultureInfo.InvariantCulture); }
        //	set { HttpContext.Current.Session["SuperClientID"] = value; }
        //}


        //public static CapTableVersion CurrentCapTableVersion
        //{
        //	get
        //	{
        //		if (HttpContext.Current?.Session == null)
        //		{
        //			return CapTableVersion.GetCurrentVersion();
        //		}
        //		else
        //		{
        //			if (HttpContext.Current?.Session?["CurrentCapTableVersion"] == null)
        //			{
        //				HttpContext.Current.Session["CurrentCapTableVersion"] = CapTableVersion.GetCurrentVersion();
        //			}

        //			return (CapTableVersion)HttpContext.Current.Session["CurrentCapTableVersion"];
        //		}
        //	}
        //	set { HttpContext.Current.Session["CurrentCapTableVersion"] = value; }
        //}

        //public static int CurrentPageCapTableVersionId
        //{
        //	get
        //	{
        //		if (HttpContext.Current.Session["PageCapTableVersionId"] == null)
        //			HttpContext.Current.Session["PageCapTableVersionId"] = CurrentCapTableVersion.VersionID;

        //		return (int)HttpContext.Current.Session["PageCapTableVersionId"];
        //	}
        //	set { HttpContext.Current.Session["PageCapTableVersionId"] = value; }
        //}

        //public static int AdminClientID
        //{
        //	get { return Convert.ToInt32(HttpContext.Current.Application["AdminClientID"]); }
        //}

        ///// <summary>
        ///// The current user logged into the system.
        ///// </summary>
        public static ClientUser CurrentUser
        {
            get { return HttpContext.Current.Session["CurrentUserObject"] as ClientUser; }
            set { HttpContext.Current.Session["CurrentUserObject"] = value; }
        }

        ///// <summary>
        ///// The current set of user rights
        ///// </summary>
        //public static UserRights CurrentUserRights
        //{
        //	get { return HttpContext.Current.Session["UserRights"] as UserRights; }
        //	set { HttpContext.Current.Session["UserRights"] = value; }
        //}

        ///// <summary>
        ///// The current settings for the client
        ///// </summary>
        //public static ClientSettings CurrentClientSettings
        //{
        //	get { return HttpContext.Current.Session["ClientSettings"] as ClientSettings; }
        //	set { HttpContext.Current.Session["ClientSettings"] = value; }
        //}

        ///// <summary>
        ///// The Client Information Object for the client
        ///// </summary>
        //public static ClientInformation PortCoClientInformation
        //{
        //	get { return HttpContext.Current.Session["PortCoClientInformation"] as ClientInformation; }
        //	set { HttpContext.Current.Session["PortCoClientInformation"] = value; }
        //}

        ///// <summary>
        ///// The Client Information Object for the client
        ///// </summary>
        //public static ClientInformation VCClientInformation
        //{
        //	get { return HttpContext.Current.Session["VCClientInformation"] as ClientInformation; }
        //	set { HttpContext.Current.Session["VCClientInformation"] = value; }
        //}

        ///// <summary>
        ///// Indicates if a password change is required for the current user
        ///// </summary>
        //public static bool PasswordChangeRequired
        //{
        //	get { return (bool)HttpContext.Current.Session["PasswordChangeRequired"]; }
        //	set { HttpContext.Current.Session["PasswordChangeRequired"] = value; }
        //}

        //public static bool PasswordExpired
        //{
        //	get { return (bool)HttpContext.Current.Session["PasswordExpired"]; }
        //	set { HttpContext.Current.Session["PasswordExpired"] = value; }
        //}

        ///// <summary>
        ///// Returns a map for Query String Parameters
        ///// </summary>
        //public static Dictionary<Type, Dictionary<string, string>> QueryStringMap
        //{
        //	get
        //	{
        //		const string CacheKey = "QueryStringMap";

        //		//	If in memory, retrieve it... Otherwise, build it once and store it
        //		var map = MemoryCache.Default[CacheKey] as Dictionary<Type, Dictionary<string, string>>;
        //		if (map == null)
        //		{
        //			MemoryCache.Default[CacheKey] = map = XElement.Parse(MasterPages.QueryStrings.QueryStringMap).Elements("page")
        //				.Select(e => new
        //				{
        //					//	If the XML contains an invalid (or possibly incomplete) typeName this will fail
        //					//	(e.g. "CapTable" instead of "CapControls.CapTable.CapTable" and case MATTERS!!)
        //					type = Type.GetType(e.Attribute("typeName").Value),
        //					parameters = e.Elements("param")
        //						//	Case doesn't matter for the name or mapName values
        //						.Select(p => new { mapName = p.Attribute("mapName").Value, name = p.Attribute("name").Value })
        //						.ToDictionary(k => k.mapName, v => v.name, StringComparer.OrdinalIgnoreCase)
        //				})
        //				.ToDictionary(k => k.type, v => v.parameters);
        //		}
        //		return map;
        //	}
        //}

        //public static IBLCredentials ClientIBLCredentials
        //{
        //	get { return (IBLCredentials)HttpContext.Current.Session["ClientIBLCredentials"]; }
        //	set { HttpContext.Current.Session["ClientIBLCredentials"] = value; }
        //}
        //public static IBLCredentials ClientOBLCredentials
        //{
        //	get { return (IBLCredentials)HttpContext.Current.Session["ClientOBLCredentials"]; }
        //	set { HttpContext.Current.Session["ClientOBLCredentials"] = value; }
        //}

    } //class
} //namespace