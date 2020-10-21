using System;
namespace EM.BusinessLogic.CapControls.Common
{
	public class OutcomeScenarioID
	{
		public int ScenarioID { get; set; }
		public Guid ScenarioGUID { get; set; }

		public OutcomeScenarioID(int scenarioID, Guid scenarioGUID)
		{
			ScenarioID = scenarioID;
			ScenarioGUID = scenarioGUID;
		}
	}
}
