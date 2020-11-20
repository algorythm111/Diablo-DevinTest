using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.CapControls.ClientData;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class DataProceduresBase
	{
		//	Constant simulation (These dates were selected because they match what the SQL server procedures do.)
		public static readonly DateTime MaxDate = new DateTime(9999, 12, 31);
		public static readonly DateTime MinDate = new DateTime(1900, 1, 1);
		public static readonly DateTime ZeroDate = new DateTime(1900, 1, 1);

		public const string DateFormat101 = "MM/dd/yyyy";

		public int ClientId { get; private set; }
		public int CapTableVersionId { get; private set; }
		public AllClientData ClientData { get; internal set; }
		public DataProceduresBase(int clientId, int capTableVersionId) : this(clientId, new AllClientData(clientId, capTableVersionId), capTableVersionId) { }
		public DataProceduresBase(int clientId, AllClientData data, int capTableVersionId)
		{
			ClientId = clientId;			
			ClientData = data != null ? data : new AllClientData(clientId, capTableVersionId);
			if (data != null && data.LoadTime.Seconds == 0)
            {
				ClientData = new AllClientData(clientId, data.capControlsRepository);
			}
			CapTableVersionId = capTableVersionId;
		}

		[Transaction]
		public static DataTable ToDataTable<T>(List<T> items)
		{
			var table = new DataTable();

			//	Get the Properties
			var properties = typeof(T).GetProperties().ToList();
			//	Create columns
			properties.ForEach(p =>
			{
				//	For nullables, we need to get the base type
				Type t = p.PropertyType.GenericTypeArguments.FirstOrDefault();
				if (t == null)  //	No base-type, so use PropertyType
					t = p.PropertyType;
				table.Columns.Add(p.Name, t);
			});
			//	Add the rows
			items.ForEach(item => table.Rows.Add(properties.Select(p => p.GetValue(item)).ToArray()));

			table.AcceptChanges();
			return table;
		}

		[Transaction]
		public static List<T> FromDataTable<T>(DataTable table) where T : new()
		{
			//	Get the Properties
			var properties = typeof(T).GetProperties().ToList();

			//	Convert to list
			return table.Rows.Cast<DataRow>().Select(r =>
			{
				var x = new T();
				properties.ForEach(p =>
				{
					var val = r[p.Name];
					if (val == DBNull.Value)
						val = null;
					p.SetValue(x, val);
				});
				return x;
			}).ToList();

		}
	}
}