using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common.Auditing
{
	/// <summary>
	/// This class represents the detail data for an audit log entry.  This allows specific values to be tracked
	/// for changes, such as changing a date from one value to another.  Auditing that level of change allows for a
	/// very granular log which helps identify when data changed and what conditions could result from the change.
	/// </summary>
	public class AuditLogDetail
	{
		public int ClientId { get; set; }
		public int AuditLogId { get; set; }
		public int AuditLogDetailId { get; set; }
		public int DetailTypeId { get; set; }
		public string DetailTypeMnemonic { get; set; }
		public string DetailTypeDescription { get; set; }
		public string OldValue { get; set; }
		public string NewValue { get; set; }
		public bool IsVisibleOnUI { get; set; }
		public bool IsValidDetail
		{
			get { return !string.IsNullOrEmpty(OldValue) || !string.IsNullOrEmpty(NewValue); }
		}

		public AuditLogDetail()
		{
			OldValue = string.Empty;
			NewValue = string.Empty;
			IsVisibleOnUI = true;
		} //AuditLogDetail
		public AuditLogDetail(DataRow detailRow) : this()
		{
			if (detailRow == null)
				throw new ArgumentNullException("detailRow");

			ClientId = Convert.ToInt32(detailRow["clientId"], CultureInfo.InvariantCulture);
			AuditLogId = Convert.ToInt32(detailRow["auditLogId"], CultureInfo.InvariantCulture);
			AuditLogDetailId = Convert.ToInt32(detailRow["auditLogDetailId"], CultureInfo.InvariantCulture);
			DetailTypeId = Convert.ToInt32(detailRow["eventDetailTypeId"], CultureInfo.InvariantCulture);
			DetailTypeMnemonic = detailRow["eventDetailTypeMnemonic"].ToString();
			DetailTypeDescription = detailRow["eventDetailTypeDescription"].ToString();

			if (!detailRow.IsNull("oldValue"))
				OldValue = detailRow["oldValue"].ToString();
			if (!detailRow.IsNull("newValue"))
				NewValue = detailRow["newValue"].ToString();

			IsVisibleOnUI = Convert.ToBoolean(detailRow["isVisibleOnUI"]);
		} //AuditLogDetail

		[Transaction]
		public void SetValues(decimal? oldDecimal, decimal? newDecimal)
		{
			string oldValue = (oldDecimal.HasValue ? oldDecimal.Value.ToString("#,###.############") : string.Empty);
			string newValue = (newDecimal.HasValue ? newDecimal.Value.ToString("#,###.############") : string.Empty);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetValues(DateTime? oldDateTime, DateTime? newDateTime)
		{
			string oldValue = (oldDateTime.HasValue ? oldDateTime.Value.ToShortDateString() : string.Empty);
			string newValue = (newDateTime.HasValue ? newDateTime.Value.ToShortDateString() : string.Empty);
			SetValues(oldValue, newValue);
		} //SetValues

		[Transaction]
		public void SetValues(int? oldInt, int? newInt)
		{
			string oldValue = (oldInt.HasValue ? oldInt.Value.ToString() : string.Empty);
			string newValue = (newInt.HasValue ? newInt.Value.ToString() : string.Empty);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetValues(string oldValue, string newValue)
		{
			OldValue = (oldValue == null ? string.Empty : oldValue);
			NewValue = (newValue == null ? string.Empty : newValue);

			if (OldValue.Equals(NewValue, StringComparison.OrdinalIgnoreCase))
			{
				OldValue = string.Empty;
				NewValue = string.Empty;
			}
		} //SetValues

		[Transaction]
		public void SetCurrencyValues(decimal? oldDecimal, decimal? newDecimal)
		{
			string oldValue = (oldDecimal.HasValue ? oldDecimal.Value.ToString("C") : string.Empty);
			string newValue = (newDecimal.HasValue ? newDecimal.Value.ToString("C") : string.Empty);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetCurrencyValues(double? oldDouble, double? newDouble)
		{
			string oldValue = (oldDouble.HasValue ? oldDouble.Value.ToString("C") : string.Empty);
			string newValue = (newDouble.HasValue ? newDouble.Value.ToString("C") : string.Empty);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetPercentValues(double? oldDouble, double? newDouble, bool valueIsPercentage, int decimalPlaces = 2)
		{
			double o = oldDouble.GetValueOrDefault(0);
			double n = newDouble.GetValueOrDefault(0);
			if (!valueIsPercentage)
			{
				o = o / 100;
				n = n / 100;
			}
			string format = "0.";
			format = format.PadRight(decimalPlaces + 2, Convert.ToChar("#")) + "%";
			string oldValue = (oldDouble.HasValue ? o.ToString(format) : string.Empty);
			string newValue = (newDouble.HasValue ? n.ToString(format) : string.Empty);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetPercentValues(double oldDouble, double newDouble, bool valueIsPercentage, int decimalPlaces = 2)
		{
			if (!valueIsPercentage)
			{
				oldDouble = oldDouble / 100;
				newDouble = newDouble / 100;
			}
			string format = "0.";
			format = format.PadRight(decimalPlaces + 2, Convert.ToChar("#")) + "%";
			SetValues(oldDouble.ToString(format), newDouble.ToString(format));
		}

		[Transaction]
		public void SetPercentValues(decimal? oldDecimal, decimal? newDecimal, bool valueIsPercentage, int decimalPlaces = 2)
		{
			SetPercentValues((double?)oldDecimal, (double?)newDecimal, valueIsPercentage, decimalPlaces);
		}

		[Transaction]
		public void SetMultiplesValues(double? oldDouble, double? newDouble, string oldStat, string newStat)
		{
			string oldValue = (oldDouble.HasValue ? oldDouble.Value.ToString() + "x" : string.Empty);
			string newValue = (newDouble.HasValue ? newDouble.Value.ToString() + "x" : string.Empty);
			if (!string.IsNullOrEmpty(oldStat))
				oldValue += " (" + oldStat + ")";
			if (!string.IsNullOrEmpty(newStat))
				newValue += " (" + newStat + ")";
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetBooleanValues(bool oldBoolean, bool newBoolean, string trueString = "Yes", string falseString = "No")
		{
			string oldValue = (oldBoolean ? trueString : falseString);
			string newValue = (newBoolean ? trueString : falseString);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public void SetBooleanValues(bool? oldBoolean, bool? newBoolean, string trueString = "Yes", string falseString = "No")
		{
			string oldValue = string.Empty;
			string newValue = string.Empty;
			if (oldBoolean.HasValue)
				oldValue = (oldBoolean.Value ? trueString : falseString);
			if (newBoolean.HasValue)
				newValue = (newBoolean.Value ? trueString : falseString);
			SetValues(oldValue, newValue);
		}

		[Transaction]
		public string ToXml()
		{
			using (var sw = new StringWriter())
			using (var xw = new XmlTextWriter(sw))
			{
				xw.WriteStartElement("detail");
				xw.WriteAttributeString("mnemonic", DetailTypeMnemonic);
				xw.WriteAttributeString("oldval", OldValue);
				xw.WriteAttributeString("newval", NewValue);
				xw.WriteAttributeString("visible", (IsVisibleOnUI ? "1" : "0"));
				xw.WriteEndElement();
				return sw.ToString();
			} //using 
		} //ToXml
	} //class
} //namespace