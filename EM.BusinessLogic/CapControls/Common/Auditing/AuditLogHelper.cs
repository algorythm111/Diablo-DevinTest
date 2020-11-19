using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common.Auditing
{
	public static class AuditLogHelper
	{
		/// <summary>
		/// Adds an audit log entry to the system and also any associated Data or
		/// Details that need to be attached to the record.
		/// </summary>
		[Transaction]
		public static void AddAuditLog(int clientId, Guid userId, AuditLog log)
		{
			try
			{
				if (log == null)
					throw new ArgumentNullException("log");
				if (clientId <= 0)
					throw new ArgumentNullException("clientId");

				// Remove any details that are not valid
				log.AuditDetails.RemoveAll(d => !d.IsValidDetail);

				// Only log if there are detail records.
				if (log.AuditDetails.Count > 0)
				{
					Dictionary<string, object> paramList = new Dictionary<string, object>();
					paramList.Add("@nClientID", clientId);
					paramList.Add("@gUserID", userId);
					paramList.Add("@sAuditTypeMnemonic", log.AuditTypeMnemonic);
					paramList.Add("@sParentTypeMnemonic", log.ParentObjectTypeMnemonic);
					paramList.Add("@nParentObjectId", log.ParentObjectId);
					paramList.Add("@sParentObjectDesc", (string.IsNullOrEmpty(log.ParentObjectDescription) ? string.Empty : log.ParentObjectDescription));
					paramList.Add("@xData", log.AuditDataXml);
					paramList.Add("@xDetails", log.DetailDataXml);
					paramList.Add("@capTableVersionId", log.CapTableVersionId);
					(new DataAccess(false)).ExecuteQuery("spAddAuditLog", paramList, false);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		} //AddAuditLog

		/// <summary>
		/// Returns the audit log for a specific audit log Id.
		/// </summary>
		[Transaction]
		public static AuditLog GetAuditLog(int auditLogId, bool includeData = false, bool includeDetails = false, int? capTableVersionId = null)
		{
			if (auditLogId <= 0)
				throw new ArgumentNullException("auditLogId");

			List<AuditLog> logs = GetAuditLogData(null, auditLogId, null, string.Empty, string.Empty, null, null, includeData, includeDetails, capTableVersionId);
			if (logs != null && logs.Count > 0)
				return logs[0];
			else
				return null;
		} //GetAuditLog

		/// <summary>
		/// Returns a list of audit log entries for a given client and optionally a specific audit type and/or parent object
		/// </summary>
		[Transaction]
		public static List<AuditLog> GetAuditLogs(int clientId, string auditTypeMnemonic, int? parentObjectId, string parentObjectTypeMnemonic, DateTime? auditStartDate, DateTime? auditEndDate,
			bool includeData = false, bool includeDetails = false, int? capTableVersionId = null)
		{
			if (clientId <= 0)
				throw new ArgumentNullException("clientId");

			return GetAuditLogData(clientId, null, parentObjectId, auditTypeMnemonic, parentObjectTypeMnemonic, auditStartDate, auditEndDate, includeData, includeDetails, capTableVersionId);
		}  //GetAuditLogs

		#region PrivateMembers

		[Trace]
		private static List<AuditLog> GetAuditLogData(int? clientId, int? auditId, int? parentObjectId, string auditTypeMnemonic, string parentObjectTypeMnemonic, DateTime? auditStartDate, DateTime? auditEndDate, bool includeData, bool includeDetails, int? capTableVersionId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@bIncludeData", includeData);
			paramList.Add("@bIncludeDetails", includeDetails);
			if (capTableVersionId.HasValue)
				paramList.Add("@capTableVersionId", capTableVersionId);
			if (clientId.HasValue)
				paramList.Add("@nClientID", clientId.Value);
			if (parentObjectId.HasValue)
				paramList.Add("@nParentObjectId", parentObjectId.Value);
			if (auditId.HasValue)
				paramList.Add("@nAuditLogId", auditId.Value);
			if (!string.IsNullOrEmpty(auditTypeMnemonic))
				paramList.Add("@sAuditTypeMnemonic", auditTypeMnemonic);
			if (!string.IsNullOrEmpty(parentObjectTypeMnemonic))
				paramList.Add("@sParentTypeMnemonic", parentObjectTypeMnemonic);
			if (auditStartDate.HasValue)
				paramList.Add("@dAuditStartDate", auditStartDate.Value);
			if (auditEndDate.HasValue)
				paramList.Add("@dAuditEndDate", auditEndDate.Value);

			using (DataSet results = (new DataAccess()).ReturnDataset("spGetAuditLog", paramList))
			{
				List<AuditLog> logs = new List<AuditLog>();
				if (results != null)
				{
					AuditLog log = null;
					string filter = string.Empty;
					DataRow[] rows = null;
					int dataIndex = 1;
					int detailsIndex = (includeData ? 2 : 1);
					foreach (DataRow row in results.Tables[0].Rows)
					{
						log = new AuditLog(row);
						filter = string.Format(CultureInfo.InvariantCulture, "auditLogId = {0}", log.AuditLogId);
						if (includeData && results.Tables.Count > 1)
						{
							rows = results.Tables[dataIndex].Select(filter);
							foreach (DataRow d in rows)
								log.AuditData.Add(new AuditLogData(d));
						}

						if (includeDetails && results.Tables.Count > 1)
						{
							rows = results.Tables[detailsIndex].Select(filter);
							foreach (DataRow d in rows)
								log.AuditDetails.Add(new AuditLogDetail(d));
						}
						logs.Add(log);
					} //foreach
				} //using DataSet
				return logs;
			} //using DataTable
		} //GetAuditLogData

		#endregion //PrivateMembers

	} //class
} //namespace