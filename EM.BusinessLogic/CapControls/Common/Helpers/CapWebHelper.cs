//using CapControls.Common.InboundLogistics.EquityEdge;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
//using Telerik.Web.UI;

namespace EM.BusinessLogic.CapControls.Common
{
	// Methods in CapWebHelper use Session. Methods in CapHelper do not use Session.
	public static class CapWebHelper
    {
        /// <summary>
        /// Used by web pages to determine the configured number of unit decimals
        /// </summary>
        /// <returns>The number of decimals to allow for units</returns>
        public static byte GetUnitDecimal()
        {
            ClientSettings cs = (ClientSettings)HttpContext.Current.Session["ClientSettings"];
            return (cs != null) ? cs.UnitDecimals : (byte)0;
        }
        //public static byte GetUnitDecimal(ClientSettings cs)
        //{
        //	return (cs != null) ? cs.UnitDecimals : (byte)0;
        //}

        //public static byte GetUnitDecimal(int clientId)
        //{
        //	ClientSettings cs = (ClientSettings)HttpContext.Current.Session["ClientSettings"];
        //	if (cs == null || cs.ClientID != clientId)
        //		return (new ClientSettings(clientId, CapTableVersion.DefaultVersion)).UnitDecimals;
        //	else
        //		return cs.UnitDecimals;
        //} //GetUnitDecimal

        /// <summary>
        /// Used by web pages to get the string format for unit values
        /// </summary>
        /// <returns>The format string for unit values</returns>
        public static string GetUnitDecimalFormat(bool farpoint)
        {
            int unitDecimals = GetUnitDecimal();

            return (unitDecimals == 0) ? "{0:N0}" : "{0:#,0." + (new string('#', unitDecimals)) + "}";
            //return CapHelper.GetUnitDecimalFormat(farpoint, unitDecimals);
        }

        ///// <summary>
        ///// Used by web pages to determine the minimum allowed unit value based on the maximum
        ///// number of allowed decimals. Do not use this method where the minimum value is 0
        ///// as it will return a value between .000001 and 1.0.
        ///// </summary>
        ///// <returns>The minimum allowed unit value</returns>
        //public static double GetMinUnitValue()
        //{
        //	ClientSettings cs = (ClientSettings)HttpContext.Current.Session["ClientSettings"];

        //	return (cs.UnitDecimals == 0) ? 1 : (1 / Math.Pow(10.0, cs.UnitDecimals));
        //}

        //public static HtmlLink GetSkinCSSPath(string skinType, string skinName)
        //{
        //	HtmlLink CSSLink = new HtmlLink();
        //	CSSLink.Attributes.Add("rel", "stylesheet");
        //	CSSLink.Attributes.Add("type", "text/css");
        //	CSSLink.Href = "~/Skins/" + skinType + "Skin_" + skinName + (HttpContext.Current.IsDebuggingEnabled ? "" : ".min") + ".css";

        //	return CSSLink;
        //}

        ///// <summary>
        ///// Binds a telerik dropdown to a data source.  If the empty value text is specified, a blank entry is added as the
        ///// first element in the drop down.
        ///// </summary>
        ///// <param name="dropDown"></param>
        ///// <param name="data"></param>
        ///// <param name="textField"></param>
        ///// <param name="valueField"></param>
        ///// <param name="emptyValueText"></param>
        ///// <param name="emptyValue"></param>
        //public static void BindDropDown(RadComboBox dropDown, object data, string textField, string valueField, string emptyValueText = "", string emptyValue = "-1")
        //{
        //	dropDown.Items.Clear();
        //	dropDown.DataSource = data;
        //	dropDown.DataTextField = textField;
        //	dropDown.DataValueField = valueField;
        //	dropDown.DataBind();

        //	if (!string.IsNullOrEmpty(emptyValueText))
        //		dropDown.Items.Insert(0, new RadComboBoxItem(emptyValueText, emptyValue));
        //} //BindDropDown
        //public static void BindDropDown(RadDropDownList dropDown, object data, string textField, string valueField, string emptyValueText = "", string emptyValue = "-1")
        //{
        //	dropDown.Items.Clear();
        //	dropDown.DataSource = data;
        //	dropDown.DataTextField = textField;
        //	dropDown.DataValueField = valueField;
        //	dropDown.DataBind();

        //	if (!string.IsNullOrEmpty(emptyValueText))
        //		dropDown.Items.Insert(0, new DropDownListItem(emptyValueText, emptyValue));
        //} //BindDropDown

        ///// <summary>
        /////  Selects a drop down item based on either the value or text if found in the control
        ///// </summary>
        ///// <param name="dropDown"></param>
        ///// <param name="findValue"></param>
        ///// <param name="findText"></param>
        //public static void SelectDropDownItem(RadComboBox dropDown, string findValue = "", string findText = "")
        //{
        //	RadComboBoxItem item = null;
        //	if (!string.IsNullOrEmpty(findValue))
        //		item = dropDown.FindItemByValue(findValue);
        //	else if (!string.IsNullOrEmpty(findText))
        //		item = dropDown.FindItemByText(findText);
        //	if (item != null)
        //		item.Selected = true;
        //} //SelectDropDownItem

        //public static void HandlePageMethodError(Exception ex)
        //{
        //	SendExceptionEmail(ex);
        //}

        public static void SendExceptionEmail(Exception ex)
        {
            SiteExceptionDetail detail = new SiteExceptionDetail(HttpContext.Current);
            SendExceptionEmail(ex, detail);
        } //SendExceptionEmail

        public static void SendExceptionEmail(Exception ex, SiteExceptionDetail exceptionDetail)
        {
            if (exceptionDetail == null)
                exceptionDetail = new SiteExceptionDetail();

            string body = string.Empty;

            body = "CodeBase : " + exceptionDetail.CodeBase + "\r\n";
            if (!string.IsNullOrEmpty(exceptionDetail.UserName))
            {
                body += "UserName : " + exceptionDetail.UserName + "\r\n";
            }
            else if (HttpContext.Current != null && HttpContext.Current.Session != null && CapControlsState.CurrentUser != null)
            {
                body += "UserName : " + CapControlsState.CurrentUser.UserName + "\r\n";
            }
            else
            {
                body += "UserName : " + "Unknown" + "\r\n";
            }
            body += "ClientID : " + exceptionDetail.ClientId.ToString() + "\r\n";
            body += "IPAddress : " + exceptionDetail.IPAddress + "\r\n";
            body += "Browser : " + exceptionDetail.Browser + "\r\n";
            body += "Version : " + exceptionDetail.Version + "\r\n";
            body += "UserAgent : " + exceptionDetail.UserAgent + "\r\n";

            foreach (DictionaryEntry pair in ex.Data)
            {
                string key = pair.Key.ToString();
                string value = pair.Value.ToString();

                if (!key.StartsWith("HelpLink."))
                    body += "\r\n" + key + " : " + value + "\r\n";
            }

            body += "\r\nQueryString : " + exceptionDetail.QueryString + "\r\n";

            body += "\r\nSource : " + ex.Source + "\r\n";
            body += "Message : " + ex.Message + "\r\n\r\n";
            body += "Stack : \r\n" + ex.StackTrace + "\r\n";

            string recipients = ConfigurationManager.AppSettings["ErrorRecipients"];

            if (!string.IsNullOrEmpty(recipients))
            {
                MailMessage mm = new MailMessage(ConfigurationManager.AppSettings["TechSupportEmail"], recipients);
                mm.Subject = "CapControls® - Application Error";
                mm.Body = body;
                mm.IsBodyHtml = false;

                try
                {
                    // Always dispose of SmtpClient
                    using (SmtpClient sc = new SmtpClient())
                    {
                        sc.Send(mm);
                    }
                }
                catch
                {
                }
            }
        }

        //// The following methods return a number. If the number is not 0 then one or more failure conditions exist.
        //// To determine which failure conditions exist, simply AND the result against the UserInformationValidation
        //// enumeration. For example,
        ////      if( result & ValidationUserInformation.UserNameInUse == ValidationUserInformation.UserNameInUse )
        //public static int ValidateUserName(string userName, bool isCreate)
        //{
        //	int result = 0;

        //	if (isCreate)
        //	{
        //		// Make sure the user name isn't in use
        //		if (Membership.GetUser(userName, false) != null)
        //		{
        //			result = result | (int)UserInformationValidation.UserNameInUse;
        //		}
        //	}

        //	// Make sure the user name is long enough
        //	if (userName.Length < 5)
        //	{
        //		result = result | (int)UserInformationValidation.UserNameLength;
        //	}

        //	return result;
        //}

        //public static int ValidateOldPassword(string username, string oldPassword)
        //{
        //	int result = 0;

        //	if (!Membership.ValidateUser(username, oldPassword))
        //	{
        //		result = result | (int)UserInformationValidation.OldPasswordIncorrect;
        //	}

        //	return result;
        //}

        //public static int ValidateNewPassword(Guid clientGuid, string username, string newPassword, Guid userGuid)
        //{
        //	ClientPasswordProfile cpp = new ClientPasswordProfile(clientGuid);
        //	return ValidateNewPassword(cpp, username, newPassword, userGuid);
        //}
        //public static int ValidateNewPassword(int clientID, string username, string newPassword)
        //{
        //	Guid userGuid = (CapControlsState.CurrentUser == null ? Guid.Empty : CapControlsState.CurrentUser.UserGUID);
        //	ClientPasswordProfile cpp = new ClientPasswordProfile(clientID);
        //	return ValidateNewPassword(cpp, username, newPassword, userGuid);
        //}
        //public static int ValidateNewPassword(int clientId, string username, string newPassword, Guid userGuid)
        //{
        //	ClientPasswordProfile cpp = new ClientPasswordProfile(clientId);
        //	return ValidateNewPassword(cpp, username, newPassword, userGuid);
        //}
        //private static int ValidateNewPassword(ClientPasswordProfile cpp, string username, string newPassword, Guid userGuid)
        //{
        //	int result = 0;

        //	// Make sure the new password doesn't contain the username
        //	if (newPassword.ToLower().Contains(username.ToLower()))
        //	{
        //		result = result | (int)UserInformationValidation.PasswordContainsUsername;
        //	}

        //	// Validate the password
        //	result = result | CheckPassword(newPassword, username);

        //	List<UserInformationValidation> lstUIV = cpp.ValidatePassword(userGuid, newPassword);
        //	foreach (UserInformationValidation uiv in lstUIV)
        //	{
        //		result = result | (int)uiv;
        //	}

        //	return result;
        //}
        //public static int ValidateSecurityQuestion(string question, string answer)
        //{
        //	int result = 0;

        //	// Make sure the question and answer are not the same
        //	if (answer.ToLower() == question.ToLower())
        //	{
        //		result = result | (int)UserInformationValidation.InvalidSecurityAnswer;
        //	}

        //	return result;
        //}

        //public static int ValidateEmail(string emailAddress, bool isCreate)
        //{
        //	int result = 0;
        //	// Make sure the e-mail address is valid
        //	// There is a stricter regular expression for this validation at http://www.regular-expressions.info/email.html
        //	// Microsoft also has one at http://msdn.microsoft.com/en-us/library/ff650303.aspx
        //	// but for now we will just do what the old javascript code did.
        //	string emailExpressionPattern = "[a-z0-9._%+-]+@[a-z0-9.-]+\\.[a-z]{2,6}";
        //	if (!Regex.IsMatch(emailAddress.ToLower(), emailExpressionPattern))
        //	{
        //		result = result | (int)UserInformationValidation.EmailAddressFormat;
        //	}

        //	return result;
        //}
        //public static bool IsWidgetInsert(Guid widgetGUID)
        //{
        //	bool isInsert = false;

        //	WidgetChanges widgetChanges = (WidgetChanges)HttpContext.Current.Session["DashWidgetChanges"];

        //	if (widgetChanges != null)
        //	{
        //		WidgetChange curChange = widgetChanges.FindWidgetChange(widgetGUID);

        //		if (curChange != null)
        //		{
        //			isInsert = curChange.IsInsert;
        //		}
        //	}

        //	return isInsert;
        //}

        //public static void AddNoCache(HttpResponse response)
        //{
        //	string enable = ConfigurationManager.AppSettings["EnableNoCache"];
        //	if (!string.IsNullOrEmpty(enable) && enable.Equals("true", StringComparison.OrdinalIgnoreCase))
        //	{
        //		response.AddHeader("pragma", "no-cache");
        //		response.AddHeader("cache-control", "no-store");
        //		response.Cache.SetCacheability(HttpCacheability.NoCache);
        //		response.Cache.SetNoStore();
        //		response.Cache.SetExpires(new DateTime(1970, 1, 1));
        //	}
        //} //AddNoCache

        //public static void AppendOnClickAttribute(RadioButtonList list, string functionName)
        //{
        //	foreach (ListItem li in list.Items)
        //		li.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "{0}('{1}');", functionName, li.Value));
        //} //AppendOnClickAttribute

        /// <summary>
        /// Converts a list of simple types (int, string, guid, etc) to an XML list
        /// </summary>
        /// <returns></returns>
        public static string ListToXml<T>(IEnumerable<T> items, string rootNode, string elementName, string attributeName)
        {
            if (items == null)
                throw new ArgumentNullException("items");

            using (var sw = new StringWriter())
            using (var xw = new XmlTextWriter(sw))
            {
                xw.WriteStartElement(rootNode);
                foreach (T o in items)
                {
                    xw.WriteStartElement(elementName);
                    xw.WriteAttributeString(attributeName, o.ToString());
                    xw.WriteEndElement();
                } //foreach object
                xw.WriteEndElement(); //rootNode
                return sw.ToString();
            } //using
        } //ListToXml

        //public static string GenericListToXml(List<ClientCurrency> lstClientCurrency, string rootNode, string elementName)
        //{
        //	using (var sw = new StringWriter())
        //	using (var xw = new XmlTextWriter(sw))
        //	{
        //		xw.WriteStartElement(rootNode);
        //		foreach (ClientCurrency cc in lstClientCurrency)
        //		{
        //			xw.WriteStartElement(elementName);
        //			xw.WriteAttributeString("ClientId", cc.ClientId.ToString());
        //			xw.WriteAttributeString("CurrencyId", cc.Id.ToString());
        //			xw.WriteEndElement();
        //		} //foreach object
        //		xw.WriteEndElement(); //rootNode
        //		return sw.ToString();
        //	} //using
        //} //ListToXml

        //public static string GenericListToXml(List<ClientService> lstClientServices, string rootNode, string elementName)
        //{
        //	using (var sw = new StringWriter())
        //	using (var xw = new XmlTextWriter(sw))
        //	{
        //		xw.WriteStartElement(rootNode);
        //		foreach (ClientService cs in lstClientServices)
        //		{
        //			xw.WriteStartElement(elementName);
        //			xw.WriteAttributeString("ClientID", cs.ClientID.ToString());
        //			xw.WriteAttributeString("ServiceID", cs.ServiceID.ToString());
        //			xw.WriteEndElement();
        //		} //foreach object
        //		xw.WriteEndElement(); //rootNode
        //		return sw.ToString();
        //	} //using
        //} //ListToXml

        //public static string GenericListToXml(List<ClientApplicationService> lstClientServices, string rootNode, string elementName)
        //{
        //	using (var sw = new StringWriter())
        //	using (var xw = new XmlTextWriter(sw))
        //	{
        //		xw.WriteStartElement(rootNode);
        //		foreach (ClientApplicationService cas in lstClientServices)
        //		{
        //			xw.WriteStartElement(elementName);
        //			xw.WriteAttributeString("ServiceID", cas.ServiceID.ToString());
        //			xw.WriteAttributeString("Active", cas.Active.ToString());
        //			xw.WriteAttributeString("Billable", cas.Billable.ToString());
        //			xw.WriteEndElement();
        //		} //foreach object
        //		xw.WriteEndElement(); //rootNode
        //		return sw.ToString();
        //	} //using
        //} //ListToXml

        //public static string GenericListToXml(List<VestingRecord> lstVestingRecord)
        //{
        //	using (var sw = new StringWriter())
        //	using (var xw = new XmlTextWriter(sw))
        //	{
        //		xw.WriteStartElement("VestingRecords");
        //		foreach (VestingRecord vr in lstVestingRecord)
        //		{
        //			xw.WriteStartElement("Record");
        //			xw.WriteAttributeString("EquityEdgeVestingRecordID", vr.EquityEdgeVestingRecordID.ToString());
        //			xw.WriteAttributeString("NumberSharesVested", vr.NumberSharesVested);
        //			xw.WriteAttributeString("VestAsOfDate", vr.VestAsOfDate);
        //			xw.WriteAttributeString("VestingFrequency", vr.VestingFrequency);
        //			xw.WriteEndElement();
        //		} //foreach object
        //		xw.WriteEndElement(); //rootNode
        //		return sw.ToString();
        //	} //using
        //} //ListToXml

        public static bool IsAdminClient(int clientId)
        {
            return Convert.ToInt32(HttpContext.Current.Application["AdminClientID"]) == clientId;
        } //IsAdminClient

        //public static bool IsAdminClientUserCreateAllowed(string userName)
        //{
        //	string[] adminUsers = ConfigurationManager.AppSettings["AdminUserCreation"].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        //	List<string> userNames = new List<string>();
        //	foreach (string user in adminUsers)
        //		userNames.Add(user.ToLowerInvariant());

        //	return userNames.Contains(userName.ToLowerInvariant());
        //} //IsAdminClientUserCreateAllowed
        //public static bool IsEquityEdgeAdmins(string userName)
        //{
        //	string[] adminUsers = ConfigurationManager.AppSettings["EquityEdgeAdmins"].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
        //	List<string> userNames = new List<string>();
        //	foreach (string user in adminUsers)
        //		userNames.Add(user.ToLowerInvariant());

        //	return userNames.Contains(userName.ToLowerInvariant());
        //}
        //public static bool IsPasswordAdmin(string userName)
        //{
        //	string[] adminUsers = ConfigurationManager.AppSettings["PasswordAdmins"].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
        //	List<string> userNames = new List<string>();
        //	foreach (string user in adminUsers)
        //		userNames.Add(user.ToLowerInvariant());

        //	return userNames.Contains(userName.ToLowerInvariant());
        //}
        //public static void SetupPagingDropDown(RadComboBox pageSizeCombo, string gridClientId, int currentPageSize)
        //{
        //	int[] pageSizes = new int[] { 15, 30, 50, 100, 200 };
        //	SetupPagingDropDown(pageSizeCombo, gridClientId, currentPageSize, pageSizes.ToList());
        //} //SetupPagingDropDown
        //public static void SetupPagingDropDown(RadComboBox pageSizeCombo, string gridClientId, int currentPageSize, List<int> pageSizesList)
        //{
        //	pageSizeCombo.Items.Clear();
        //	RadComboBoxItem pageItem = null;
        //	foreach (int p in pageSizesList)
        //	{
        //		pageItem = new RadComboBoxItem(p.ToString(CultureInfo.InvariantCulture));
        //		pageItem.Attributes.Add("ownerTableViewId", gridClientId);
        //		pageSizeCombo.Items.Add(pageItem);
        //	} //foreach

        //	pageItem = pageSizeCombo.FindItemByText(currentPageSize.ToString(CultureInfo.InvariantCulture));
        //	if (pageItem != null)
        //		pageItem.Selected = true;
        //	else
        //		pageSizeCombo.Items[0].Selected = true;
        //} //SetupPagingDropDown


        //public static DataTable GetSecurityQuestions()
        //{
        //	DataTable questions = new DataTable();
        //	questions.Locale = CultureInfo.CurrentCulture;
        //	questions.Columns.Add(new System.Data.DataColumn("questionId", Type.GetType("System.Int32")));
        //	questions.Columns.Add(new System.Data.DataColumn("questionText", Type.GetType("System.String")));

        //	string[] questionText = new string[] { "What was your mother's maiden name?", "What was your high school mascot?", "What was your first pet's name?", "What was the color of your first car?",
        //			"In what town where you were born?", "What is your favorite vacation spot?" };

        //	DataRow row = null;
        //	int counter = 1;
        //	foreach (string s in questionText)
        //	{
        //		row = questions.NewRow();
        //		row["questionId"] = counter++;
        //		row["questionText"] = s;
        //		questions.Rows.Add(row);
        //	} //foreach string

        //	return questions;
        //} //GetSecurityQuestions

        //public static string GetMaxCharacterMessage(string fieldName, string fieldValue, int maxCharacters)
        //{
        //	if (fieldValue == null)
        //	{
        //		return String.Empty;
        //	}
        //	else
        //	{
        //		if (fieldValue.Length > maxCharacters)
        //		{
        //			return "The max characters for " + fieldName + " is " + maxCharacters.ToString() + ", you currently have " + fieldValue.Length.ToString() + ". " + Environment.NewLine;
        //		}
        //		else
        //		{
        //			return String.Empty;
        //		}
        //	}
        //}
        //public static string GetMaxCharacterMessage(string fieldName, string fieldValue, int maxCharacters, List<CDAMessage> InvalidColumns, string propertyName)
        //{
        //	if (fieldValue.Length > maxCharacters)
        //	{
        //		string error = "The max characters for " + fieldName + " is " + maxCharacters.ToString() + ", you currently have " + fieldValue.Length.ToString() + ". " + Environment.NewLine;
        //		if (InvalidColumns != null)
        //		{
        //			AddCDAMessage(InvalidColumns, propertyName, error, EquityEdgeCDAType.DataValidation);
        //		}
        //		return error;
        //	}
        //	else
        //	{
        //		return String.Empty;
        //	}
        //}
        //public static string GetMaxCharacterMessage(string fieldName, string fieldValue, int maxCharacters, List<CDAMessage> InvalidColumns, string propertyName, int recordID, EquityEdgeFileType fileType)
        //{
        //	if (fieldValue.Length > maxCharacters)
        //	{
        //		string error = "The max characters for " + fieldName + " is " + maxCharacters.ToString() + ", you currently have " + fieldValue.Length.ToString() + ". " + Environment.NewLine;
        //		if (InvalidColumns != null)
        //		{
        //			AddCDAMessage(InvalidColumns, propertyName, error, EquityEdgeCDAType.DataValidation, recordID, fileType);
        //		}
        //		return error;
        //	}
        //	else
        //	{
        //		return String.Empty;
        //	}
        //}
        //public static void AddCDAMessage(List<CDAMessage> InvalidColumns, string columnName, string message, EquityEdgeCDAType cda)
        //{
        //	CDAMessage cdaMessage = InvalidColumns.FirstOrDefault(ic => ic.ColumnName == columnName && ic.CDAID == (int)cda);
        //	if (cdaMessage != null)
        //	{
        //		cdaMessage.Message += " " + message;
        //	}
        //	else
        //	{
        //		cdaMessage = new CDAMessage();
        //		cdaMessage.ColumnName = columnName;
        //		cdaMessage.Message = message;
        //		cdaMessage.CDAID = (int)cda;
        //		InvalidColumns.Add(cdaMessage);
        //	}
        //}
        //public static void AddCDAMessage(List<CDAMessage> InvalidColumns, string columnName, string message, EquityEdgeCDAType cda, int recordID, EquityEdgeFileType fileType)
        //{
        //	CDAMessage cdaMessage = InvalidColumns.FirstOrDefault(ic => ic.ColumnName == columnName && ic.CDAID == (int)cda && ic.RecordID == recordID);
        //	if (cdaMessage != null)
        //	{
        //		cdaMessage.Message += " " + message;
        //	}
        //	else
        //	{
        //		cdaMessage = new CDAMessage();
        //		cdaMessage.ColumnName = columnName;
        //		cdaMessage.Message = message;
        //		cdaMessage.CDAID = (int)cda;
        //		cdaMessage.RecordID = recordID;
        //		cdaMessage.FileType = (int)fileType;
        //		cdaMessage.Status = (int)CDAStatus.Error;
        //		InvalidColumns.Add(cdaMessage);
        //	}
        //}
        //public static bool IsDate(string date, bool allowEmpty)
        //{
        //	if (String.IsNullOrEmpty(date))
        //	{
        //		return allowEmpty;
        //	}
        //	else
        //	{
        //		DateTime dtReturn = new DateTime();
        //		if (DateTime.TryParse(date, out dtReturn))
        //		{
        //			return true;
        //		}
        //		else
        //		{
        //			return false;
        //		}
        //	}
        //}
        //public static bool IsInt(string val, bool allowEmpty)
        //{
        //	if (String.IsNullOrEmpty(val))
        //	{
        //		return allowEmpty;
        //	}
        //	else
        //	{
        //		decimal decReturn;
        //		if (decimal.TryParse(val, out decReturn))
        //		{
        //			return (decReturn % 1) == 0;
        //		}
        //		else
        //		{
        //			return false;
        //		}
        //	}
        //}

        //public static bool IsDecimal(string val, bool allowEmpty)
        //{
        //	if (String.IsNullOrEmpty(val))
        //	{
        //		return allowEmpty;
        //	}
        //	else
        //	{
        //		decimal decReturn;
        //		if (Decimal.TryParse(val, out decReturn))
        //		{
        //			return true;
        //		}
        //		else
        //		{
        //			return false;
        //		}
        //	}
        //}
        //public static bool GetBoolFromString(string val)
        //{
        //	if (val.ToUpper().Trim() == "YES" || val.ToUpper().Trim() == "TRUE" || val.Trim() == "1")
        //	{
        //		return true;
        //	}
        //	else
        //	{
        //		return false;
        //	}
        //}
        //public static void AddColumnWidth(Telerik.Reporting.Processing.Table table, double columnWidthAddition, ClientInformation clientInfo)
        //{
        //	bool isEquityEdge = false;
        //	if (clientInfo != null)
        //		isEquityEdge = clientInfo.IsEquityEdgeClient;
        //	if (isEquityEdge)
        //	{
        //		for (int rowID = 0; rowID < table.Rows.Count; rowID++)
        //		{
        //			table.Columns[0].GetCell(rowID).Item.Width = table.Columns[0].GetCell(rowID).Item.Width + new Telerik.Reporting.Drawing.Unit(columnWidthAddition, Telerik.Reporting.Drawing.UnitType.Inch);
        //		}
        //	}
        //}

        public static string BuildDelimitedList(List<string> values, string delimiter = ";")
        {
            StringBuilder valueString = new StringBuilder();
            foreach (string value in values)
                valueString.Append(value).Append(delimiter).Append(" ");
            return valueString.ToString().TrimEnd(new char[] { Convert.ToChar(delimiter), ' ' });
        } //BuildDelimitedList

        //public static RadTreeNode FindNodeByValue(RadTreeNodeCollection nodes, string value)
        //{
        //	RadTreeNode node = null;
        //	foreach (RadTreeNode currentNode in nodes)
        //	{
        //		if (currentNode.Value == value)
        //		{
        //			node = currentNode;
        //			break;
        //		}

        //		if (currentNode.Nodes.Count > 0)
        //		{
        //			node = FindNodeByValue(currentNode.Nodes, value);
        //			if (node != null)
        //				break;
        //		}
        //	}
        //	return node;
        //} //FindNodeByValue

        //public static bool IsIPadDevice()
        //{
        //	HttpBrowserCapabilities brObject = HttpContext.Current.Request.Browser;
        //	return (brObject != null && !string.IsNullOrEmpty(brObject.MobileDeviceModel) && brObject.MobileDeviceModel.Equals("ipad", StringComparison.OrdinalIgnoreCase));
        //}

        //private static int CheckPassword(string password, string userName)
        //{
        //	int result = 0;
        //	string loweredPassword = password.ToLower();

        //	if (loweredPassword.Contains(userName.ToLower()))
        //	{
        //		result = result | (int)UserInformationValidation.PasswordContainsUsername;
        //	}

        //	foreach (string s in new List<string>() { "password", "p@ssword", "p@ssw0rd", "passw0rd" })
        //	{
        //		if (loweredPassword.Contains(s))
        //		{
        //			result = result | (int)UserInformationValidation.PasswordContainsPassword;
        //			break;
        //		}
        //	} //foreach string

        //	if (Regex.IsMatch(loweredPassword, @"(.)\1{2,}", RegexOptions.IgnoreCase))
        //	{
        //		result = result | (int)UserInformationValidation.PasswordContainsMultipleSameChar;
        //	}

        //	return result;
        //}

        //public static string AppendPostLoginChecks()
        //{
        //	StringBuilder sb = new StringBuilder();
        //	AppendPostLoginChecks(sb);
        //	return sb.ToString();
        //} //AppendPostLoginChecks

        //public static void AppendPostLoginChecks(StringBuilder variables)
        //{
        //	variables.AppendFormat(CultureInfo.InvariantCulture, "var {0} = {1};", "loginComplete", ((bool)HttpContext.Current.Session["LoginComplete"]) ? "true" : "false");
        //	variables.AppendFormat(CultureInfo.InvariantCulture, "var {0} = {1};", "passwordChangeRequired", ((bool)HttpContext.Current.Session["PasswordChangeRequired"]) ? "true" : "false");
        //	variables.AppendFormat(CultureInfo.InvariantCulture, "var {0} = {1};", "termsAcceptanceRequired", TermsOfUsePolicy.IsTermsAcceptanceRequired(CapControlsState.CurrentUser) ? "true" : "false");
        //} //AppendPostLoginChecks
        //public static bool TryDelete(string filename)
        //{
        //	try
        //	{
        //		File.Delete(filename);
        //	}
        //	catch (Exception) { }
        //	//	Return true if the file doesn't exist
        //	return !File.Exists(filename);
        //}
        //public static TimeSpan TemporaryFileExpiration
        //{
        //	get
        //	{
        //		int minutes = 10;
        //		int test;
        //		string setting = ConfigurationManager.AppSettings["TemporaryFileExpiration"];
        //		if (!string.IsNullOrEmpty(setting) && int.TryParse(setting, out test))
        //			minutes = test;
        //		return TimeSpan.FromMinutes(minutes);
        //	}
        //}

        //public static int ParseCapTableVersionQueryString(HttpRequest request)
        //{
        //	int result = 0;
        //	if (!string.IsNullOrEmpty(request.QueryString["capVersion"]))
        //	{
        //		int version = 0;
        //		if (!Int32.TryParse(request.QueryString["capVersion"], out version))
        //			version = 0;
        //		result = version;
        //	}
        //	else
        //	{
        //		result = CapControlsState.CurrentCapTableVersion.VersionID;
        //	}
        //	return result;
        //}
    }
}
