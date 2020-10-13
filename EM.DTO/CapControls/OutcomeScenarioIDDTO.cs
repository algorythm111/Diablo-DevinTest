using System;
namespace EM.DTO.CapControls
{
	public class OutcomeScenarioIDDTO
	{
		public int ScenarioID { get; set; }
		public Guid ScenarioGUID { get; set; }

		public OutcomeScenarioIDDTO(int scenarioID, Guid scenarioGUID)
		{
			ScenarioID = scenarioID;
			ScenarioGUID = scenarioGUID;
		}
	}
}
