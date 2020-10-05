declare type ScenarioAdjustment = {
  adjustmentName?: string;
  adjustmentAmount?: number;
}

declare type OutcomeScenario = {
  name?: string;
  exitDate?: Date;
  enterpriseValue?: number;
  scenarioAdjustmentList?: ScenarioAdjustment[];
}
