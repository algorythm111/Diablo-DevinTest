using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EM.BusinessLogic.CapControls
{

	public class OutcomeScenario
	{
		public int? ScenarioID { get; set; }
		[JsonIgnore]
		public Guid? ScenarioGUID { get; set; }
		[JsonProperty(PropertyName = "ScenarioName")]
		public string Description { get; set; }
		[JsonProperty(PropertyName = "ExitDate")]
		public DateTime CloseDate { get; set; }
		public decimal EnterpriseValue { get; set; }
		[JsonIgnore]
		public Guid CreatedBy { get; set; }
		[JsonIgnore]
		public decimal CarveOutTotal { get; set; }
		[JsonIgnore]
		public List<OutcomeScenarioCarveOut> CarveOuts { get; set; }
		[JsonIgnore]
		public Dictionary<int, ProposedSeries> ProposedSeriesList { get; set; } // The key is SecuritySeriesID
		[JsonIgnore]
		public Dictionary<int, SecuritySeriesOverride> SecuritySeriesOverrideList { get; set; }  // The key is SecuritySeriesID
		[JsonIgnore]
		public Dictionary<int, bool> SecuritySeriesOverrideCreatedList { get; set; } // the key is SecuritySeriesID, the value is if we created it (true) or modified it(false). We use the true/false to determine if we should delete the override when the cancel button is pressed.
		[JsonIgnore]
		public decimal? PoAuthorizedShares { get; set; }
		[JsonIgnore]
		public bool OverrideTotalAuthorizedShares { get; set; }
		[JsonIgnore]
		public string CreatedByUserName { get; set; }
		[JsonIgnore]
		public bool CreatedByInternalAdmin { get; set; }
		[JsonIgnore]
		public bool AllCOStatic { get; set; }
		[JsonIgnore]
		public int? UserGroupID { get; set; }
		[JsonIgnore]
		public bool IsPrivate { get { return UserGroupID == null; } }
		[JsonIgnore]
		public bool IsCarveoutInvalid { get; set; }
		[JsonIgnore]
		public bool IsInvalidScenario { get; set; }
		public bool HasProposed { get; set; }
		public bool HasOverrides { get; set; }

		// Local variables
		[JsonIgnore]
		public int ClientID { get; set; }
		//[JsonIgnore]
		//public AllClientData ClientData { get; set; }
	}

}
