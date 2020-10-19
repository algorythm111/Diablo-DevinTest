
using System;
using System.Collections.Generic;
using System.Data;

namespace EM.BusinessLogic.CapControls.Common
{
	[Serializable()]
	public class ClientUser
	{
		//public int ClientID { get; set; }
		//public string ClientName { get; set; }
		public Guid UserGUID { get; set; }
		public string UserName { get; set; }
		//public string EmailAddress { get; set; }
		//public string FirstName { get; set; }
		//public string LastName { get; set; }
		//public ClientTypes ClientType { get; set; }
		public bool InternalAdmin { get; set; }
		//public int RoleId { get; set; }
		//public string RoleName { get; set; }
		//public DateTime? TermsOfUseAccepted { get; set; }

		//private List<PageGridUserSetting> _LSTPageGridUserSettings = new List<PageGridUserSetting>();
		//public List<PageGridUserSetting> LSTPageGridUserSettings
		//{
		//	get
		//	{
		//		if (_LSTPageGridUserSettings == null)
		//		{
		//			_LSTPageGridUserSettings = new List<PageGridUserSetting>();
		//		}
		//		return _LSTPageGridUserSettings;
		//	}
		//	set
		//	{
		//		_LSTPageGridUserSettings = value;
		//	}
		//}
		//public Guid? RoleGUID { get; set; }
		//public string RestrictCompanies { get; set; }
		//public bool? TrialUser { get; set; }
		//public bool? LoginComplete { get; set; }
		//public bool? IsRestrictCompanies { get; set; }
		//private ClientPasswordProfile _PasswordProfile;
		//public ClientPasswordProfile PasswordProfile
		//{
		//	get
		//	{
		//		if (_PasswordProfile == null)
		//		{
		//			_PasswordProfile = new ClientPasswordProfile();
		//		}
		//		return _PasswordProfile;
		//	}
		//	set
		//	{
		//		_PasswordProfile = value;
		//	}
		//}
		//public int FailedPasswordAttemptCount { get; set; }
		//public DateTime FailedPasswordAttemptWindowStart { get; set; }
		//public DateTime LastPasswordChangedDate { get; set; }

		////Only set on log in
		//public ClientSettings UserClientSettings { get; set; }
		//public ClientUser()
		//{
		//}
		//public ClientUser(int clientID, Guid userGUID, string userName, string emailAddress)
		//{
		//	ClientID = clientID;
		//	UserGUID = userGUID;
		//	UserName = userName;
		//	EmailAddress = emailAddress;
		//}
		//public ClientUser(Guid curUserGUID)
		//{
		//	UserGUID = curUserGUID;
		//	Load();
		//}
		//public ClientUser(string userName)
		//{
		//	UserName = userName;
		//	Load(userName);
		//}
		//public ClientUser(int clientID, Guid userGUID, string userName, string firstName, string lastName)
		//{
		//	ClientID = clientID;
		//	UserGUID = userGUID;
		//	UserName = userName;
		//	LastName = lastName;
		//	FirstName = firstName;
		//}

		//private void Load(string userName = null)
		//{
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();

		//	if (!string.IsNullOrEmpty(userName))
		//		paramList.Add("@sUserName", userName);
		//	else
		//		paramList.Add("@gUserID", UserGUID);

		//	using (DataTable dt = (new DataAccess()).ReturnRecordset("spGetUserInformation", paramList))
		//	{
		//		if (dt != null && dt.Rows.Count > 0)
		//		{
		//			DataRow dr = dt.Rows[0];
		//			UserGUID = new Guid(dr["userID"].ToString());
		//			ClientID = Convert.ToInt32(dr["clientID"]);
		//			UserName = dr["userName"].ToString();
		//			EmailAddress = dr["email"].ToString();
		//			FirstName = dr["FirstName"].ToString();
		//			LastName = dr["LastName"].ToString();
		//			ClientType = (ClientTypes)Convert.ToByte(dr["clientTypeID"]);
		//			InternalAdmin = (bool)dr["internalAdmin"];
		//			RoleId = Convert.ToInt32(dr["roleID"]);
		//			TermsOfUseAccepted = DataAccess.IfDbNull<DateTime?>(dr["termsOfUseAccepted"], null);
		//			PasswordProfile.Load(ClientID);
		//			RoleGUID = new Guid(dr["RoleGUID"].ToString());
		//			RestrictCompanies = dr["restrictCompanies"].ToString();
		//			TrialUser = (bool)dr["trialUser"];
		//			ClientName = dr["name"].ToString();
		//			LoginComplete = (bool)dr["LoginComplete"];
		//			FailedPasswordAttemptCount = (int)dr["FailedPasswordAttemptCount"];
		//			FailedPasswordAttemptWindowStart = ((DateTime)dr["FailedPasswordAttemptWindowStart"]).ToLocalTime();
		//			LastPasswordChangedDate = ((DateTime)dr["LastPasswordChangedDate"]).ToLocalTime();
		//			RoleName = dr["RoleName"].ToString();
		//		}
		//	} //using DataTable
		//} //Load

		//public void Save(ClientUser currentUser)
		//{
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();
		//	paramList.Add("@nClientID", ClientID);
		//	paramList.Add("@gUserID", UserGUID);
		//	paramList.Add("@bAnonymize", false);
		//	paramList.Add("@gCreatedBy", currentUser.UserGUID);

		//	if (RoleGUID.HasValue)
		//		paramList.Add("@gRoleGUID", RoleGUID);
		//	if (LoginComplete.HasValue)
		//		paramList.Add("@bLoginComplete", LoginComplete);
		//	if (!String.IsNullOrEmpty(FirstName))
		//		paramList.Add("@sFirstName", FirstName);
		//	if (!String.IsNullOrEmpty(LastName))
		//		paramList.Add("@sLastName", LastName);
		//	if (IsRestrictCompanies.HasValue)
		//		paramList.Add("@bRestrictCompanies", IsRestrictCompanies);
		//	if (TrialUser.HasValue)
		//		paramList.Add("@bIsTrialUser", TrialUser);

		//	int sendNewUserEmail = new DataAccess().ExecuteQuery("spUpdateClientUser", paramList, true);
		//}

		///// <summary>
		///// Updates the user/client relationship to allow internal admins the ability to
		///// log in once and access the firms.
		///// </summary>
		///// <returns>
		///// The RoleId
		///// </returns>
		//public static int UpdateUserClient(Guid userId, int clientId, bool resetToAdmin)
		//{
		//	DataAccess data = new DataAccess();
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();
		//	paramList.Add("@gUserID", userId);
		//	paramList.Add("@nClientID", clientId);
		//	paramList.Add("@bResetToAdmin", resetToAdmin);
		//	return data.ExecuteQuery("spUpdateUserClientRelationship", paramList, true);
		//} //UpdateUserClient

		//public static void LogUserLogin(ClientUser user, string ipAddress, string browser, string version, string userAgent)
		//{
		//	Dictionary<string, object> paramList = new Dictionary<string, object>();
		//	paramList.Add("@nClientID", user.ClientID);
		//	paramList.Add("@gUserID", user.UserGUID);
		//	paramList.Add("@sUserName", user.UserName);
		//	paramList.Add("@dtLoginDate", DateTime.Now);
		//	paramList.Add("@sIPAddress", ipAddress);
		//	paramList.Add("@sBrowser", browser);
		//	paramList.Add("@sVersion", version);
		//	paramList.Add("@sUserAgent", userAgent);
		//	(new DataAccess()).ExecuteQuery("spLogClientUserLogin", paramList, false);
		//} //LogUserLogin		

	} //class
} //namespace