using System;
using System.Collections.Generic;
using System.Web;

namespace EM.BusinessLogic.CapControls.Common
{
	/// <summary>
	/// This class repesents the exception details used in the error email.  Threads do not have access to HttpContext.Current, so the values
	/// were not sent in the emails.  Any classes used as a ThreadRunner now have a property of the SiteExceptionDetail type so that the error
	/// email can have the exception information included.
	/// </summary>
	public class SiteExceptionDetail
	{
		public int ClientId { get; set; }
		public string UserName { get; set; }
		public string CodeBase { get; set; }
		public string IPAddress { get; set; }
		public string Browser { get; set; }
		public string Version { get; set; }
		public string UserAgent { get; set; }
		public string QueryString { get; set; }

		public SiteExceptionDetail()
		{
			ClientId = 0;
			UserName = string.Empty;
			CodeBase = string.Empty;
			IPAddress = string.Empty;
			Browser = string.Empty;
			Version = string.Empty;
			UserAgent = string.Empty;
			QueryString = string.Empty;
		} // SiteExceptionDetail

		public SiteExceptionDetail(HttpContext context) : this()
		{
			try
			{
				if (context != null)
				{
					if (context.User != null && context.User.Identity != null && !string.IsNullOrEmpty(context.User.Identity.Name))
						UserName = context.User.Identity.Name;

					if (context.Application != null && context.Application["CodeBase"] != null)
						CodeBase = context.Application["CodeBase"].ToString();

					if (context.Session != null)
					{
						if (context.Session["ClientID"] != null)
							ClientId = CapControlsState.ClientId;
					}

					if (context.Request != null)
					{
						HttpRequest request = context.Request;
						IPAddress = request.UserHostAddress;
						if (string.IsNullOrEmpty(IPAddress))
							IPAddress = request.ServerVariables["REMOTE_ADDR"];

						UserAgent = request.UserAgent;
						if (string.IsNullOrEmpty(UserAgent))
							UserAgent = "unknown";

						Browser = string.Empty;
						Version = string.Empty;
						if (request.Browser != null)
						{
							Browser = request.Browser.Browser;
							Version = request.Browser.Version;
						}
						if (request.QueryString != null)
							QueryString = request.QueryString.ToString();
					}
				}
			}
			catch (Exception) { }
		} //SiteExceptionDetail

	} //class
} //namespace