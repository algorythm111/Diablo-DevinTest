using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    public class ChartData
	{       
		[JsonProperty(PropertyName = "EnterpriseValue")]
		public decimal EV { get; set; }
		[JsonProperty(PropertyName = "Outcome")]
		public decimal Val { get; set; }
		[JsonIgnore]
		public string CalcDesc { get; set; }
		[JsonIgnore]
		public decimal Shares { get; set; }
		[JsonIgnore]
		public decimal TotalShares { get; set; }
		[JsonIgnore]
		public decimal InvCostBasis { get; set; }
		[JsonIgnore]
		public decimal PPS { get; set; }
		[JsonIgnore]
		public string IntoDesc { get; set; }
		[JsonIgnore]
		public bool FromWar { get; set; }
		[JsonIgnore]
		public bool FromCon { get; set; }
		[JsonIgnore]
		public decimal Mult
		{
			get
			{
				return InvCostBasis != 0 ? Val / InvCostBasis : 0;
			}
		}

		public ChartData(decimal ev, decimal val, string cDesc, decimal shares, decimal totalShares, decimal pps, string intoDesc, bool fromWar, bool fromCon)
		{
			EV = ev;
			Val = val;
			CalcDesc = cDesc;
			Shares = shares;
			TotalShares = totalShares;
			PPS = pps;
			IntoDesc = intoDesc;
			FromWar = fromWar;
			FromCon = fromCon;
		}
	}

	public class ChartSeries
	{
		public string Name { get; set; }
		public List<ChartData> Data { get; set; }
		[JsonIgnore]
		public byte SecType { get; set; }
		[JsonIgnore]
		public string Color { get; set; }
		[JsonIgnore]
		public decimal SEV { get; set; }
		[JsonIgnore]
		public decimal EEV { get; set; }
		[JsonIgnore]
		public string SeriesGUID { get; set; }
		[JsonIgnore]
		public decimal LastLiq { get; set; }
		[JsonIgnore]
		public string SeriesId { get; set; }
		[JsonIgnore]
		public TAEVTypes Type { get; set; }
	}

	public class BreakPoint
	{
		public decimal EV { get; set; }
		public decimal PPS { get; set; }
		public string SeriesName { get; set; }
		public string Description { get; set; }
	}

	public class SeriesAndBreakPoints
	{
		public IEnumerable<ChartSeries> SeriesData { get; set; }
		public IEnumerable<BreakPoint> BreakPoints { get; set; }
		public static IEnumerable<BreakPoint> FromDataTable(DataTable table)
		{
			return table.Rows.Cast<DataRow>().Select(r => new BreakPoint()
			{
				EV = (decimal)r["EV"],
				PPS = (decimal)r["PPS"],
				SeriesName = (string)r["SeriesName"],
				Description = (string)r["Description"]
			});
		}
	}
}
