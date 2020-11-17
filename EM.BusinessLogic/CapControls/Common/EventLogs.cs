using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    public class EventLogItem
    {
        private Dictionary<string, string> _eventDetails;

        public EventLogItem(string eventType, int clientId, Guid userId)
        {
            EventType = eventType;
            ClientId = clientId;
            UserId = userId;
            _eventDetails = new Dictionary<string, string>();
        }

        public string EventType { get; set; }
        public int ClientId { get; set; }
        public Guid UserId { get; set; }
        public Dictionary<string, string> EventDetails
        {
            get { return _eventDetails; }
        }

        /// <summary>
        /// Returns the details for the event as an XML string
        /// </summary>
        public string DetailsAsXml
        {
            get
            {
                using (var sw = new StringWriter())
                using (var xw = new XmlTextWriter(sw))
                {
                    xw.WriteStartElement("details");

                    foreach (KeyValuePair<string, string> item in _eventDetails)
                    {
                        xw.WriteStartElement("detail");
                        xw.WriteAttributeString("type", item.Key);
                        xw.WriteAttributeString("value", item.Value);
                        xw.WriteEndElement();
                    } //foreach

                    xw.WriteEndElement();
                    return sw.ToString();
                } //using 
            }
        } //DetailsAsXml
    } //EventLogItem

    public static class EventLogs
    {
        /// <summary>
        /// Writes the event to the database
        /// </summary>
        /// <param name="item"></param>
        [Transaction]
        public static void LogEvent(EventLogItem item)
        {
            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@clientId", item.ClientId);
            paramList.Add("@eventTypeMnemonic", item.EventType);
            paramList.Add("@userId", item.UserId);
            paramList.Add("@details", item.DetailsAsXml);

            DataAccess da = new DataAccess(false);
            da.ExecuteQuery("spLogEventWithDetail", paramList, false);
        } //LogEvent

        /// <summary>
        /// Returns the datatable for binding
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [Transaction]
        public static DataTable GetLogItemsDataTable(int clientId)
        {
            ClientSettings cs = (ClientSettings)HttpContext.Current.Session["ClientSettings"];
            string unitFormat = CapWebHelper.GetUnitDecimalFormat(false);
            string unitLabel = cs.ClientUnitLabel;

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@clientId", clientId);

            DataAccess da = new DataAccess();
            DataSet results = da.ReturnDataset("spGetEventLogWithDetail", paramList);

            DataTable events = results.Tables[0];
            DataTable details = results.Tables[1];

            events.Columns.Add(new DataColumn("EventTimeDisplay", Type.GetType("System.String")));
            events.Columns.Add(new DataColumn("Description", Type.GetType("System.String")));

            // Iterate through the events and build out the description in the return table based
            // on the data in the details table.
            DateTime eventTime;
            int eventId = -1;
            foreach (DataRow row in events.Rows)
            {
                eventId = Convert.ToInt32(row["eventId"], CultureInfo.InvariantCulture);
                eventTime = Convert.ToDateTime(row["EventTime"].ToString(), CultureInfo.CurrentCulture);
                row["EventTimeDisplay"] = string.Format(CultureInfo.CurrentCulture, "{0} {1}", eventTime.ToShortDateString(), eventTime.ToShortTimeString());
                row["Description"] = BuildDescriptionText(row["eventTypeMnemonic"].ToString(), details.Select("eventId = " + eventId.ToString(CultureInfo.InvariantCulture)), unitFormat, unitLabel);
            } //foreach

            return events;
        } //GetLogItemsDataTable

        /// <summary>
        /// Constructs the text displayed on the screen for the different event types.
        /// </summary>
        /// <param name="eventType"></param>
        /// <param name="detailRows"></param>
        /// <param name="unitFormat"></param>
        /// <param name="unitLabel"></param>
        /// <returns></returns>
        [Trace]
        private static string BuildDescriptionText(string eventType, DataRow[] detailRows, string unitFormat, string unitLabel)
        {
            if (detailRows == null || detailRows.Length == 0)
                return string.Empty;

            string detail = string.Empty;

            // Handle event types that only have a single detail record
            if (eventType == "SECURITY_SERIES_DELETE" || eventType == "ATTACHMENT_DELETE" || eventType == "ATTACHMENT_INSERT"
                || eventType == "ATTACHMENT_UPDATE" || eventType == "INVESTOR_DELETE" || eventType == "GENERAL_DETAIL"
                || eventType == "INVESTOR_ADD" || eventType == "SECURITY_SERIES_ADD")
            {
                detail = detailRows[0]["Description"].ToString();
            }
            else if (eventType == "OWNERSHIP_DELETE" || eventType == "OWNERSHIP_ISSUE")
            {
                Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
                string unitsIssuedText = GetValueFromDictionary(details, "UNITS_ISSUED");
                string securitySeriesName = GetValueFromDictionary(details, "SERIES_NAME");
                string clientProvidedId = GetValueFromDictionary(details, "CLIENT_PROVIDED_ID");
                string clientAffiliateName = GetValueFromDictionary(details, "CLIENT_AFF_NAME");
                string issueDate = GetValueFromDictionary(details, "ISSUE_DATE");

                if (!string.IsNullOrEmpty(unitsIssuedText))
                    unitsIssuedText = " for " + String.Format(unitFormat, Convert.ToDecimal(unitsIssuedText)) + " " + unitLabel.ToLower() + "s ";

                detail = securitySeriesName + " with an ID of " + clientProvidedId + unitsIssuedText + " issued to " + clientAffiliateName + " on " + Convert.ToDateTime(issueDate).ToString("MM/dd/yyyy");
            }
            else if (eventType == "OUTCOME_SCENARIO_DELETE" || eventType == "OUTCOME_SCENARIO_ADD")
            {
                Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
                string scenario = GetValueFromDictionary(details, "SCENARIO_DESC");
                string enterpriseValue = GetValueFromDictionary(details, "ENTERPRISE_VALUE");
                string closeDate = GetValueFromDictionary(details, "CLOSE_DATE");
                detail = scenario + " with an enterprise value of " + Convert.ToDecimal(enterpriseValue).ToString("C6") + " and projected exit date of " + Convert.ToDateTime(closeDate).ToString("MM/dd/yyyy");
            }
            else if (eventType == "USER_CREATE")
            {
                Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
                detail = string.Format(CultureInfo.CurrentCulture, "User {0} (Last Name: {1}, First Name: {2}, Email: {3}, Role: {4}) was created",
                        GetValueFromDictionary(details, "USER_NAME"),
                        GetValueFromDictionary(details, "LAST_NAME"),
                        GetValueFromDictionary(details, "FIRST_NAME"),
                        GetValueFromDictionary(details, "EMAIL_ADDRESS"),
                        GetValueFromDictionary(details, "ROLE_NAME"));
            }
            else if (eventType == "USER_CREATE" || eventType == "USER_MODIFY")
            {
                Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
                detail = string.Format(CultureInfo.CurrentCulture, "User {0} (Last Name: {1}, First Name: {2}, Role: {3}) was modified",
                        GetValueFromDictionary(details, "USER_NAME"),
                        GetValueFromDictionary(details, "LAST_NAME"),
                        GetValueFromDictionary(details, "FIRST_NAME"),
                        GetValueFromDictionary(details, "ROLE_NAME"));
            }
            else if (eventType == "ACCOUNT_ENABLED" || eventType == "ACCOUNT_DISABLED")
            {
                Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
                detail = string.Format(CultureInfo.CurrentCulture, "User {0} was {1}",
                    GetValueFromDictionary(details, "USER_NAME"),
                    (eventType == "ACCOUNT_ENABLED" ? "enabled" : "disabled"));
            }
            else if (eventType == "DATA_EXPORTED")
            {
                detail = BuildDownloadDetail(detailRows, "Data Exported");
            }
            else if (eventType == "REPORT_DOWNLOAD")
            {
                detail = BuildDownloadDetail(detailRows, "Report Downloaded");
            }
            else if (eventType == "REPORT_EMAILED")
            {
                detail = BuildDownloadDetail(detailRows, "Report Emailed");
            }
            else if (eventType == "DOCUMENT_DOWNLOADED")
            {
                detail = BuildDownloadDetail(detailRows, "Document Downloaded");
            }
            return detail;
        } //BuildDescriptionText

        [Trace]
        private static string BuildDownloadDetail(DataRow[] detailRows, string downloadDescription)
        {
            Dictionary<string, string> details = ConvertRowsToDictionary(detailRows);
            return string.Format(CultureInfo.CurrentCulture, "Client Name = {0}: {1} = {2}",
                GetValueFromDictionary(details, "CLIENT_NAME", string.Empty),
                downloadDescription,
                GetValueFromDictionary(details, "EXTERNAL_DATA_VALUE", string.Empty)
                );
        }

        [Trace]
        private static Dictionary<string, string> ConvertRowsToDictionary(DataRow[] rows)
        {
            Dictionary<string, string> details = new Dictionary<string, string>();
            foreach (var row in rows)
                details.Add(row["eventDetailTypeMnemonic"].ToString(), row["Description"].ToString());
            return details;
        } //ConvertRowsToDictionary

        [Trace]
        private static string GetValueFromDictionary(Dictionary<string, string> details, string key)
        {
            if (details.ContainsKey(key))
                return details[key];
            else
                return string.Empty;
        } //GetValueFromDictionary

        [Trace]
        private static string GetValueFromDictionary(Dictionary<string, string> details, string key, string defaultValue)
        {
            if (details.ContainsKey(key))
                return details[key];
            else
                return defaultValue;
        } //GetValueFromDictionary

    } //EventLogs

} //namespace