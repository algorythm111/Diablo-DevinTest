using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls.Common.Auditing
{
	public class AuditLogData
	{
		public int ClientId { get; set; }
		public int AuditLogId { get; set; }
		public int AuditLogDataId { get; set; }
		public int DataTypeId { get; set; }
		public string DataValue { get; set; }
		public string DataTypeMnemonic { get; set; }
		public string DataTypeDescription { get; set; }

		public AuditLogData()
		{
			DataValue = string.Empty;
		} //AuditLogData
		public AuditLogData(DataRow data)
		{
			if (data == null)
				throw new ArgumentNullException("data");

			ClientId = Convert.ToInt32(data["clientId"], CultureInfo.InvariantCulture);
			AuditLogId = Convert.ToInt32(data["auditLogId"], CultureInfo.InvariantCulture);
			AuditLogDataId = Convert.ToInt32(data["auditLogDataId"], CultureInfo.InvariantCulture);
			DataTypeId = Convert.ToInt32(data["eventDetailTypeId"], CultureInfo.InvariantCulture);
			DataTypeMnemonic = data["eventDetailTypeMnemonic"].ToString();
			DataTypeDescription = data["eventDetailTypeDescription"].ToString();

			if (!data.IsNull("dataValue"))
				DataValue = data["dataValue"].ToString();
		} //AuditLogData

		[Trace]
		public string ToXml()
		{
			using (var sw = new StringWriter())
			using (var xw = new XmlTextWriter(sw))
			{
				xw.WriteStartElement("data");
				xw.WriteAttributeString("mnemonic", DataTypeMnemonic);
				xw.WriteAttributeString("dataval", DataValue);
				xw.WriteEndElement();
				return sw.ToString();
			} //using 
		} //ToXml
	} //class
} //namespace