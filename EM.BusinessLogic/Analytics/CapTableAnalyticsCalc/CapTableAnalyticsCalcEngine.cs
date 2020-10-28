using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using System;
using System.Collections.Generic;
using System.Data;

namespace EM.BusinessLogic.Analytics.CapTableAnalyticsCalc
{
    public class CapTableAnalyticsCalcEngine
    {
        #region Private Variables
            private Outcomes outcomes;
            private Adjustments adjustments;
            private decimal TotalDebtAdjust;
            private int capTableVersionId = 0;
        #endregion
        public int CompanyId { get; set; } // TODO:  Was ClientID in WICalc class
        public int ScenarioID { get; set; }
        public OutcomeScenarioForReports Scenario { get; set; }
        public decimal EnterpriseValue { get; set; }
        public DateTime ExitDate { get; set; } //TODO:  was CloseDate in WICalc
        public CapControls.Common.Exercises ExercisesObj { get; set; }
        public Dictionary<string, Outcome> Outcomes { get { return outcomes.SeriesChoiceList; } }
        public Dictionary<decimal, Exercise> Exercises { get { return ExercisesObj.ExerciseList; } }
        public Dictionary<decimal, Exercise> ExercisesOptions { get { return ExercisesObj.OptionAggListWorking; } }
        public Dictionary<decimal, Exercise> ExercisesWarrants { get { return ExercisesObj.WarrantAggListWorking; } }
        public Dictionary<decimal, Exercise> ExercisesSARS { get { return ExercisesObj.SARSAggListWorking; } }
        public Dictionary<decimal, Exercise> ExercisesDebt { get { return ExercisesObj.DebtAggListWorking; } }
        public List<Adjustment> Adjustments { get { return adjustments.AdjustmentList; } }
        public int TotalPositiveAdj { get { return adjustments.TotalPositive; } }
        public int TotalNegativeAdj { get { return adjustments.TotalNegative; } }
        public decimal TAEV { get { return adjustments.TotalAdjustedEnterpriseValue; } }
        public bool Liquidation { get; set; }
        public Adjustments AdjustmentsObj { get { return adjustments; } }
        public decimal DistE
        {
            get
            {
                decimal de = 0;
                de = adjustments.TotalAdjustedEnterpriseValue;

                if (Liquidation)
                {
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }
                else
                {
                    de += ExercisesObj.TotalProceedsFromOptInclude;
                    de += ExercisesObj.TotalProceedsFromWarInclude;
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }

                if (de < 0)
                    de = 0;
                return de;
            }
        }        
        public decimal DistD
        {
            get
            {
                decimal de = 0;
                de = DistE;
                if (AdjustmentsObj.TotalNonConDebtBySeries > 0)
                    de += AdjustmentsObj.GetNonConDebtAmount();

                if (AdjustmentsObj.TotalConDebtBySeries > 0)
                    de += ExercisesObj.TotalConDebtToPay;

                //if (Scenario.CarveOuts.Count > 0)
                //{
                //    foreach (OutcomeScenarioCarveOut ocs in Scenario.CarveOuts)
                //    {
                //        de += (Liquidation) ? ocs.AllocationAmount : ocs.TotalAdjustment;
                //    }                    
                //}

                return de;
            }
        }
        public decimal PricePerCommonShare { get; set; }
        public decimal TotalCommonAfterConversions { get; set; }
        private decimal totalAvailableToCommon;
        public decimal CommonShares { get; set; }
        public decimal RestrictedCommon { get; set; }
        public decimal TotalPreferredConvertedToCommon { get; set; }
        public string ScenarioName { get; set; }
        public bool forEV { get; set; }
        public bool LiquidationCommon { get; set; }
        public Dictionary<int, decimal> GrpTotal { get; set; }
        public Dictionary<int, decimal> GrpPayout { get; set; }
        public Dictionary<int, Guid> SeriesGuids = new Dictionary<int, Guid>();
        public AllClientData ClientData { get; set; }

        public CapTableAnalyticsCalcEngine(int companyId, int scenarioID)
        {
            CompanyId = companyId;
            ScenarioID = scenarioID;
        }

        public void SetupCalc(int curScenarioID, AllClientData clientData = null)
        {
            ClientData = clientData;
            // Load new scenario
            if ((ScenarioID != curScenarioID) || (Scenario == null))
            {
                Scenario = new OutcomeScenarioForReports(CompanyId, curScenarioID, false, clientData); 
                ScenarioName = Scenario.Description;
            }
            //TODO:  Check if we need OVEnterpriseValue
            //if (OVEnterpriseValue == null)
            //    EnterpriseValue = Scenario.EnterpriseValue;
            //else
            //    EnterpriseValue = (decimal)OVEnterpriseValue;


            DataTable outDT = null;
            DataTable exDT = null;
            DataTable debtDT = null;
            DataTable warDT = null;
            DataTable conDT = null;
            DataTable adjDT = null;
            DataTable debtDetDT = null;

            if ((ExercisesObj == null) || (outcomes == null) || (adjustments == null) || ExitDate != Scenario.CloseDate)
            {
                DataSet ds = new CapControls.AnalyticsCalculation.CalcProcedures(CompanyId, clientData, capTableVersionId).spGetAnalyticsAll(Scenario.CloseDate, (int)Scenario.ScenarioID);

                // Get exerciseable from results
                outDT = ds.Tables[0];
                warDT = ds.Tables[1];
                exDT = ds.Tables[2];
                debtDT = ds.Tables[3];
                conDT = ds.Tables[4];
                adjDT = ds.Tables[5];
                debtDetDT = ds.Tables[6];
            }
            // Load client data
            if ((adjustments == null) || (ScenarioID != curScenarioID) || (ExitDate != Scenario.CloseDate))
                adjustments = new Adjustments(CompanyId, EnterpriseValue, curScenarioID, (DateTime)Scenario.CloseDate, true, 0, adjDT, debtDetDT, capTableVersionId, clientData);
            if ((ExercisesObj == null) || (ExitDate != Scenario.CloseDate))
                ExercisesObj = new CapControls.Common.Exercises(CompanyId, (DateTime)Scenario.CloseDate, adjustments, exDT, debtDT);
            if ((outcomes == null) || (ExitDate != Scenario.CloseDate))
                outcomes = new Outcomes(CompanyId, (DateTime)Scenario.CloseDate, ExercisesObj.DeltaList, ExercisesObj, outDT, warDT, conDT, capTableVersionId, clientData);

            ScenarioID = curScenarioID;
            ExitDate = (DateTime)Scenario.CloseDate;
        }

        public void RunCalc(int curScenarioID, Adjustments curAdjustments, CapControls.Common.Exercises curExercises, Outcomes curOutcomes, OutcomeScenarioForReports scenario, AllClientData clientData = null)
        {
            if (ClientData == null && clientData != null)
                ClientData = clientData;
            // Save scenario
            Scenario = scenario;

            // Save adjustments
            adjustments = curAdjustments;

            // Save outcomes
            outcomes = curOutcomes;

            // Save exercises
            ExercisesObj = curExercises;

            RunCalc(curScenarioID, clientData);
        }

        public void RunCalc(int curScenarioID, AllClientData clientData = null)
        {
            SetupCalc(curScenarioID, clientData);
        }
    }
}
