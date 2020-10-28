using System;
using Newtonsoft.Json;
using System.Collections.Generic;


namespace EM.BusinessLogic.CapControls
{
	public class CapTableSeriesBase
	{
		public string SeriesName { get; set; }
		[JsonIgnore]
		public Guid? SeriesGUID { get; set; }
		[JsonIgnore]
		public List<LeadInvestor> LeadInvestors { get; set; }
		[JsonIgnore]
		public string LeadInvestorsString { get; set; }
		public int? SeriesID { get; set; }
		internal int ClientID { get; set; }
		internal int AffiliateID { get; set; }
		internal string InvestorName { get; set; }
	}
	public class LeadInvestor
	{
		public string Name { get; set; }
		public string InvestorID { get; set; }
	}
}
