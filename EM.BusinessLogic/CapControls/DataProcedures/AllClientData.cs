using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ProcedureMapping;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Caching;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
    public class AllClientData
	{
		public bool ScenarioProcessed { get; private set; }
		private int? _scenarioIdLast;
		public int? ScenarioId { get; private set; }
		//	Processed data members
		private List<CertificateIssueTable> _certificateIssueBase;
		private List<CertificateIssueTable> _certificateIssueChanged;
		private List<DebtTable> _debtChanged;
		private List<DebtIssueTable> _debtIssueBase;
		private List<DebtIssueTable> _debtIssueChanged;
		private List<GrantIssueTable> _grantIssueBase;
		private List<GrantIssueTable> _grantIssueChanged;
		private List<SARIssueTable> _sarIssueBase;
		private List<SARIssueTable> _sarIssueChanged;
		private List<SeriesIssueTable> _seriesIssueBase;
		private List<SeriesIssueTable> _seriesIssueChanged;
		private List<SeriesIssueScheduleTable> _seriesIssueScheduleBase;
		private List<SeriesIssueScheduleTable> _seriesIssueScheduleChanged;
		private List<WarrantTable> _warrantChanged;
		private List<SeriesIssueInclusionDatesTable> _seriesIssueInclusionDatesBase;
		private List<SeriesIssueInclusionDatesTable> _seriesIssueInclusionDatesChanged;

		//	Processed data properties
		public List<CertificateIssueTable> morphCertificateIssueData
		{ get { return ScenarioId == null ? _certificateIssueBase : _certificateIssueChanged; } }
		public List<DebtIssueTable> morphDebtIssueData
		{ get { return ScenarioId == null ? _debtIssueBase : _debtIssueChanged; } }
		public List<GrantIssueTable> morphGrantIssueData
		{ get { return ScenarioId == null ? _grantIssueBase : _grantIssueChanged; } }
		public List<SARIssueTable> morphSARIssueData
		{ get { return ScenarioId == null ? _sarIssueBase : _sarIssueChanged; } }
		public List<SeriesIssueTable> morphSeriesIssueData
		{ get { return ScenarioId == null ? _seriesIssueBase : _seriesIssueChanged; } }
		public List<SeriesIssueScheduleTable> morphSeriesIssueScheduleData
		{ get { return ScenarioId == null ? _seriesIssueScheduleBase : _seriesIssueScheduleChanged; } }
		public List<WarrantTable> morphWarrantData
		{ get { return _warrantChanged; } }
		public List<DebtTable> morphDebtData
		{ get { return ScenarioId == null ? v_cc_DebtWithProposedData : _debtChanged; } }
		public List<SeriesIssueInclusionDatesTable> morphSeriesIssueInclusionDatesData // Table established by spGetSeriesIssueInclusionDatesNew, updated by spSetupIssueTables
		{
			get { return ScenarioId == null ? _seriesIssueInclusionDatesBase : _seriesIssueInclusionDatesChanged; }
			set { _seriesIssueInclusionDatesBase = value; }
		}

		//	Base tables
		public List<CertificateIssueTable> v_cc_certificate_issueData
		{ get { return _certificateIssueBase; } }
		public List<DebtIssueTable> v_cc_debtissueData
		{ get { return _debtIssueBase; } }
		public List<SeriesIssueTable> v_cc_series_issueData
		{ get { return _seriesIssueBase; } }
		public List<SARIssueTable> v_cc_SAR_issueData
		{ get { return _sarIssueBase; } }
		public List<GrantIssueTable> v_cc_grant_issueData
		{ get { return _grantIssueBase; } }
		public List<SeriesIssueScheduleTable> v_cc_SeriesIssueScheduleData
		{ get { return _seriesIssueScheduleBase; } }

		public List<ClientTable> v_cc_clientData { get; private set; }
		public List<ClientAffiliateTable> v_cc_client_affiliateData { get; private set; }
		public List<ClientAffiliateControllingPartyTable> ClientAffiliateControllingPartyData { get; private set; }
		public List<ClientAffiliateGroupTable> ClientAffiliateGroupData { get; private set; }
		public List<ClientAuthorizedSharesOverTimeTable> ClientAuthorizedSharesOverTimeData { get; private set; }
		public ClientConfigurationTable ClientConfigurationData { get; private set; }
		public List<ClientOutcomeScenarioTable> v_cc_outcome_scenarioData { get; private set; }
		public List<ClientOutcomeScenarioOverrideTable> v_cc_ClientOutcomeScenarioOverrideData { get; private set; }
		public List<ClientOutcomeScenarioScheduleTable> v_cc_ClientOutcomeScenarioScheduleData { get; private set; }
		public List<ClientOutcomeScenarioSeriesTable> v_cc_clientoutcomescenarioseriesData { get; private set; }
		public List<ClientScenarioAdjustmentsTable> v_cc_ClientScenarioAdjustmentsData { get; private set; }
		public List<DebtTable> v_cc_debtData { get; private set; }
		public List<EmployeeTable> v_cc_employeeData { get; private set; }
		public List<ExerciseTransferLedgerTable> v_cc_ExerciseTransferLedgerData { get; private set; }
		public List<OptionProposalGrantTable> OptionProposalGrantData { get; private set; }
		public List<OptionPlanTable> v_cc_OptionPlanData { get; private set; }
		public List<OptionPlanTable> v_cc_ProposedOptionPlanData { get; private set; }
		public List<PreferredTable> v_cc_ProposedPreferredData { get; private set; }
		public List<SecuritySeriesTable> v_cc_ProposedSecuritySeriesData { get; private set; }
		public List<ProposedStockAppreciationRightTable> v_cc_ProposedStockAppreciationRightData { get; private set; }
		public List<WarrantTable> v_cc_ProposedWarrantData { get; private set; } 
		public List<ScheduleTable> v_cc_ScheduleData { get; private set; }
		public List<ScheduleDefinitionTable> v_cc_ScheduleDefinitionData { get; private set; }
		public List<SecuritySeriesTable> v_cc_securityseriesData { get; private set; }
		public List<SeriesIssueLedgerTable> v_cc_SeriesIssueLedgerData { get; private set; }
		public List<SeriesIssueTransactionTable> v_cc_SeriesIssueTransactionData { get; private set; }
		public List<StockAppreciationRightTable> v_cc_stock_appreciation_rightData { get; private set; }
		public List<WarrantTable> v_cc_WarrantData { get; private set; }
		public List<ClientOutcomeScenarioSeniorityTable> v_cc_ClientOutcomeScenarioSeniorityWithProposedData { get; private set; }
		public List<ConvertibleTable> v_cc_ConvertibleWithProposedData { get; private set; }
		public List<DebtTable> v_cc_DebtWithProposedData { get; private set; }
		public List<DividendTable> v_cc_DividendWithProposedData { get; private set; }
		public List<OptionPlanTable> v_cc_OptionPlanWithProposedData { get; private set; }
		public List<PreferenceTable> v_cc_PreferenceWithProposedData { get; private set; }
		public List<PreferredTable> v_cc_preferred_with_proposedData { get; private set; }
		public List<RedemptionTable> v_cc_RedemptionWithProposedData { get; private set; }
		public List<SecuritySeriesScheduleTable> v_cc_SecuritySeriesScheduleWithProposedData { get; private set; }
		public List<SecuritySeriesTable> v_cc_security_series_with_proposedData { get; private set; }
		public List<StockAppreciationRightTable> v_cc_StockAppreciationRightWithProposedData { get; private set; }
		public List<WarrantTable> v_cc_WarrantWithProposedData { get; private set; }
		public List<SAR_FairMarketValueTable> v_cc_SAR_FMVData { get; private set; }
		public List<ClientAttachmentsTable> ClientAttachmentsData { get; private set; }
		public List<OptionGrantTypeTable> EMS_CC_OptionGrantTypeData { get; private set; }
		public List<SeriesIssueStatTable> ems_cc_SeriesIssueStatusData { get; private set; }
		public List<SecurityIssueMacroTypeTable> SecurityIssueMacroTypeData { get; private set; }
		public List<SecurityIssueTypeTable> ems_cc_security_issue_typeData { get; private set; }
		public List<FrequencyTable> EMS_CC_FrequencyData { get; private set; }
		public List<VestedUnitsIssueLevelTable> VestedUnitsIssueLevelData { get; set; }
		public List<CarveOutTable> v_cc_carve_out_with_proposedData { get; private set; }
		public List<EmploymentGroupTable> EmploymentGroupData { get; private set; }
		public List<OptionPlanningAllocationTable> OptionPlanningAllocationData { get; private set; }
		public List<ClientOutcomeScenarioCarveOutTable> ClientOutcomeScenarioCarveOutData { get; private set; }
		public List<PreferredTable> v_cc_preferredData { get; private set; }
		public List<CarveOutTable> v_cc_carve_outData { get; private set; }
		//public List<ClientUserTable> v_cc_client_userData { get; private set; }
		public List<MembershipUsersTable> MembershipUsersData { get; private set; }
		public List<SecuritySeriesCertificateInformationTable> v_cc_SecuritySeriesCertificateInformationWithProposedData { get; private set; }
		public List<CallProvisionTable> vCallProvisionWithProposedData { get; private set; }
		public List<SecuritySeriesScheduleTable> v_cc_securitySeriesScheduleData { get; private set; }
		public List<CarveOutAllocationTable> v_cc_CarveOutAllocationWithProposedData { get; private set; }
		public List<CarveoutRangesTable> v_cc_carve_out_ranges_with_proposedData { get; private set; }
		public List<ConvertibleTable> v_cc_ConvertibleData { get; private set; }
		public List<SeriesIssueNotesTable> SeriesIssueNotesData { get; private set; }
		public ICapControlsRepository capControlsRepository { get; set; }

		public int ClientId { get; private set; }
		public int CapTableVersionId { get; set; }
		public TimeSpan LoadTime { get; private set; }
		private ProcedureDependency _mapping;
		private Dictionary<TableNames, bool> _pulledData;
		const string ProcedureDependencyMap = "ProcedureDependencyMap";
        public DateTime exitDateForReport { get; set; }
        public char includePIUFilterValue { get; set; }
        public int? scenarioIdForReport { get; set; }
        private static string GetNumbers(string input)
        {
            return new string(input.Where(c => char.IsDigit(c)).ToArray());
        }

		public AllClientData(ICapControlsRepository capControlsRep)
		{
			capControlsRepository = capControlsRep;
		}

		public AllClientData(int clientId, ICapControlsRepository capControlsRep)
		{
			capControlsRepository = capControlsRep;
			//	Cache Mapping so XML doesn't need to be parsed and validated each time
			_mapping = (ProcedureDependency)MemoryCache.Default[ProcedureDependencyMap];
			if (_mapping == null)
			{
				_mapping = new ProcedureDependency();
				MemoryCache.Default[ProcedureDependencyMap] = _mapping;
			}
			ClientId = clientId;
			CapTableVersionId = 0;
			_pulledData = new Dictionary<TableNames, bool>();
			_seriesIssueInclusionDatesBase = new List<SeriesIssueInclusionDatesTable>();
			VestedUnitsIssueLevelData = new List<VestedUnitsIssueLevelTable>();
			ResetLoadTime();
		}

		public AllClientData(int clientId, int capTableVersionId)
		{
			//const string ProcedureDependencyMap = "ProcedureDependencyMap";
			//	Cache Mapping so XML doesn't need to be parsed and validated each time
			_mapping = (ProcedureDependency)MemoryCache.Default[ProcedureDependencyMap];
			if (_mapping == null)
			{
				_mapping = new ProcedureDependency();
				MemoryCache.Default[ProcedureDependencyMap] = _mapping;
			}
			ClientId = clientId;
			CapTableVersionId = capTableVersionId;
			_pulledData = new Dictionary<TableNames, bool>();
			_seriesIssueInclusionDatesBase = new List<SeriesIssueInclusionDatesTable>();
			VestedUnitsIssueLevelData = new List<VestedUnitsIssueLevelTable>();
			ResetLoadTime();
		}
		public void PullAllData()
		{
			PullData(ProcedureNames.AllData);
		}
		public void PullData(params ProcedureNames[] procedures)
		{
			PullData(procedures.ToList(), null);
		}
		public void PullData(params TableNames[] tables)
		{
			PullData(null, tables.ToList());
		}
		public void PullData(ProcedureNames[] procedures, TableNames[] tables)
		{
			PullData(procedures.ToList(), tables.ToList());
		}
		public void PullData(Type classType)
		{
			PullData(null, _mapping.GetTablesNeeded(classType));
		}
		private void PullData(List<ProcedureNames> procedures, List<TableNames> tables)
		{
			var start = DateTime.Now;			
			try
			{
				List<string> tableList = new List<string>();
				string tableParameter = null;
				Dictionary<TableNames, int> tableDict = null;

				//_mapping = (ProcedureDependency)MemoryCache.Default[ProcedureDependencyMap];

				//	If procedures were passed and any of them are "AllData" get all tables
				bool allTables = procedures != null && procedures.Any(procedure => procedure == ProcedureNames.AllData);
				if (!allTables && procedures != null)
				{					
					procedures.ForEach(procedure =>
						tableList.AddRange(_mapping.GetTablesNeeded(procedure)
							.Where(pt => { var pte = _mapping.TableNameToValue(pt); return !_pulledData.ContainsKey(pte) || !_pulledData[pte]; }))
					);
				}

				//	Check table list
				if (tables != null)
					tableList.AddRange(tables.Where(pt => !_pulledData.ContainsKey(pt) || !_pulledData[pt]).Select(pt => pt.ToString()));

				//	Get unique list and create table parameter
				if (!allTables)
				{
					//	Get unique list
					tableList = tableList.Distinct().ToList();

					//	If All data is already pulled, exit
					if (tableList.Count == 0)
						return;

					tableDict = tableList.ToDictionary(k => _mapping.TableNameToValue(k), v => 0);
					tableParameter = string.Join(",", tableList);
				}

				//	Get the data
				DataSet data = capControlsRepository.ReturnCompanyData(ClientId, tableParameter, scenarioIdForReport, exitDateForReport, includePIUFilterValue);				

				//	Get each table
				if (System.Diagnostics.Debugger.IsAttached)
				{
					var message = new string[] { "", "" };
					if (procedures != null)
						message[0] = string.Join(",", procedures);
					if (tables != null)
						message[1] = string.Join(",", tables);
					System.Diagnostics.Debug.Print("Pulling data for: " + string.Join(",", message));
				}
				GetTablesFromDataSet(tableDict, allTables, data);
			}
			finally
			{
				LoadTime += DateTime.Now - start;
			}
		}

		private void GetTablesFromDataSet(Dictionary<TableNames, int> tableDict, bool allTables, DataSet data)
		{
			//The order in which the tables are fetched from the dataset should match to the order or the ref cursors returned in 
			//AnalyticsReportRepository.
			TableNames name;
			int i = 0;

			name = TableNames.v_cc_carve_out;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_carve_outData = CarveOutTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_certificate_issue;
			if (allTables || tableDict.ContainsKey(name))
			{
				_certificateIssueBase = CertificateIssueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_client;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_clientData = ClientTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_client_affiliate;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_client_affiliateData = ClientAffiliateTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ClientConfiguration;
			if (allTables || tableDict.ContainsKey(name))
			{
				ClientConfigurationData = ClientConfigurationTable.FromDataTable(data.Tables[i++]).First();
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_outcome_scenario;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_outcome_scenarioData = ClientOutcomeScenarioTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
            name = TableNames.v_cc_ClientOutcomeScenarioOverride;
            if (allTables || tableDict.ContainsKey(name))
            {
                v_cc_ClientOutcomeScenarioOverrideData = ClientOutcomeScenarioOverrideTable.FromDataTable(data.Tables[i++]);
                _pulledData[name] = true;
            }
            name = TableNames.v_cc_ClientOutcomeScenarioSchedule;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ClientOutcomeScenarioScheduleData = ClientOutcomeScenarioScheduleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_clientoutcomescenarioseries;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_clientoutcomescenarioseriesData = ClientOutcomeScenarioSeriesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ClientScenarioAdjustments;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ClientScenarioAdjustmentsData = ClientScenarioAdjustmentsTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			//name = TableNames.v_cc_client_user;
			//if (allTables || tableDict.ContainsKey(name))
			//{
			//	v_cc_client_userData = ClientUserTable.FromDataTable(data.Tables[i++]);
			//	_pulledData[name] = true;
			//}
			name = TableNames.v_cc_debt;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_debtData = DebtTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_debtissue;
			if (allTables || tableDict.ContainsKey(name))
			{
				_debtIssueBase = DebtIssueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_employee;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_employeeData = EmployeeTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ExerciseTransferLedger;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ExerciseTransferLedgerData = ExerciseTransferLedgerTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_grant_issue;
			if (allTables || tableDict.ContainsKey(name))
			{
				_grantIssueBase = GrantIssueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.OptionProposalGrant;
			if (allTables || tableDict.ContainsKey(name))
			{
				OptionProposalGrantData = OptionProposalGrantTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_OptionPlan;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_OptionPlanData = OptionPlanTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_preferred; //.Preferred;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_preferredData = PreferredTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ProposedOptionPlan;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ProposedOptionPlanData = OptionPlanTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ProposedPreferred;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ProposedPreferredData = PreferredTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ProposedSecuritySeries;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ProposedSecuritySeriesData = SecuritySeriesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
            name = TableNames.v_cc_ProposedStockAppreciationRight;
            if (allTables || tableDict.ContainsKey(name))
            {
                v_cc_ProposedStockAppreciationRightData = ProposedStockAppreciationRightTable.FromDataTable(data.Tables[i++]);
                _pulledData[name] = true;
            }
            name = TableNames.v_cc_ProposedWarrant;
            if (allTables || tableDict.ContainsKey(name))
            {
                v_cc_ProposedWarrantData = WarrantTable.FromDataTable(data.Tables[i++]);
                _pulledData[name] = true;
            }
            name = TableNames.v_cc_SAR_issue;
			if (allTables || tableDict.ContainsKey(name))
			{
				_sarIssueBase = SARIssueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_Schedule;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ScheduleData = ScheduleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ScheduleDefinition;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ScheduleDefinitionData = ScheduleDefinitionTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_securityseries;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_securityseriesData = SecuritySeriesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_securitySeriesSchedule;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_securitySeriesScheduleData = SecuritySeriesScheduleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_series_issue;
			if (allTables || tableDict.ContainsKey(name))
			{
				_seriesIssueBase = SeriesIssueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_SeriesIssueLedger;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_SeriesIssueLedgerData = SeriesIssueLedgerTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_SeriesIssueSchedule;
			if (allTables || tableDict.ContainsKey(name))
			{
				_seriesIssueScheduleBase = SeriesIssueScheduleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_SeriesIssueTransaction;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_SeriesIssueTransactionData = SeriesIssueTransactionTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_stock_appreciation_right;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_stock_appreciation_rightData = StockAppreciationRightTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			//name = TableNames.vCallProvisionWithProposed;
			//if (allTables || tableDict.ContainsKey(name))
			//{
			//	vCallProvisionWithProposedData = CallProvisionTable.FromDataTable(data.Tables[i++]);
			//	_pulledData[name] = true;
			//}
			name = TableNames.v_cc_CarveOutAllocationWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_CarveOutAllocationWithProposedData = CarveOutAllocationTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_carve_out_ranges_with_proposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_carve_out_ranges_with_proposedData = CarveoutRangesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_carve_out_with_proposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_carve_out_with_proposedData = CarveOutTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ClientOutcomeScenarioSeniorityWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ClientOutcomeScenarioSeniorityWithProposedData = ClientOutcomeScenarioSeniorityTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_ConvertibleWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ConvertibleWithProposedData = ConvertibleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_DebtWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_DebtWithProposedData = DebtTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_DividendWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_DividendWithProposedData = DividendTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_OptionPlanWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_OptionPlanWithProposedData = OptionPlanTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_PreferenceWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_PreferenceWithProposedData = PreferenceTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_preferred_with_proposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_preferred_with_proposedData = PreferredTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_RedemptionWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_RedemptionWithProposedData = RedemptionTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
            name = TableNames.v_cc_SecuritySeriesCertificateInformationWithProposed;
            if (allTables || tableDict.ContainsKey(name))
            {
                v_cc_SecuritySeriesCertificateInformationWithProposedData = SecuritySeriesCertificateInformationTable.FromDataTable(data.Tables[i++]);
                _pulledData[name] = true;
            }
            name = TableNames.v_cc_SecuritySeriesScheduleWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_SecuritySeriesScheduleWithProposedData = SecuritySeriesScheduleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_security_series_with_proposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_security_series_with_proposedData = SecuritySeriesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_StockAppreciationRightWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_StockAppreciationRightWithProposedData = StockAppreciationRightTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_WarrantWithProposed;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_WarrantWithProposedData = WarrantTable.FromDataTable(data.Tables[i++]);
				//	ALWAYS set warrant Changed to v_cc_WarrantWithProposedData
				_warrantChanged = v_cc_WarrantWithProposedData.Select(baseData => baseData.Clone()).ToList();
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_Warrant;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_WarrantData = WarrantTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.v_cc_SAR_FMV;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_SAR_FMVData = SAR_FairMarketValueTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ClientAttachments;
			if (allTables || tableDict.ContainsKey(name))
			{
				ClientAttachmentsData = ClientAttachmentsTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ClientAffiliateControllingParty;
			if (allTables || tableDict.ContainsKey(name))
			{
				ClientAffiliateControllingPartyData = ClientAffiliateControllingPartyTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ClientAffiliateGroup;
			if (allTables || tableDict.ContainsKey(name))
			{
				ClientAffiliateGroupData = ClientAffiliateGroupTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ClientAuthorizedSharesOverTime;
			if (allTables || tableDict.ContainsKey(name))
			{
				ClientAuthorizedSharesOverTimeData = ClientAuthorizedSharesOverTimeTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.EMS_CC_OptionGrantType;
			if (allTables || tableDict.ContainsKey(name))
			{
				EMS_CC_OptionGrantTypeData = OptionGrantTypeTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.ems_cc_SeriesIssueStatus;
			if (allTables || tableDict.ContainsKey(name))
			{
				ems_cc_SeriesIssueStatusData = SeriesIssueStatTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
            name = TableNames.ems_cc_security_issue_type;
            if (allTables || tableDict.ContainsKey(name))
            {
                ems_cc_security_issue_typeData = SecurityIssueTypeTable.FromDataTable(data.Tables[i++]);
                _pulledData[name] = true;
            }
            name = TableNames.EMS_CC_Frequency;
			if (allTables || tableDict.ContainsKey(name))
			{
				EMS_CC_FrequencyData = FrequencyTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.SecurityIssueMacroType;
			if (allTables || tableDict.ContainsKey(name))
			{
				SecurityIssueMacroTypeData = SecurityIssueMacroTypeTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			//name = TableNames.MembershipUsers;
			//if (allTables || tableDict.ContainsKey(name))
			//{
			//	MembershipUsersData = MembershipUsersTable.FromDataTable(data.Tables[i++]);
			//	_pulledData[name] = true;
			//}
			name = TableNames.EmploymentGroup;
			if (allTables || tableDict.ContainsKey(name))
			{
				EmploymentGroupData = EmploymentGroupTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.OptionPlanningAllocation;
			if (allTables || tableDict.ContainsKey(name))
			{
				OptionPlanningAllocationData = OptionPlanningAllocationTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			//name = TableNames.ClientOutcomeScenarioCarveOut;
			//if (allTables || tableDict.ContainsKey(name))
			//{
			//	ClientOutcomeScenarioCarveOutData = ClientOutcomeScenarioCarveOutTable.FromDataTable(data.Tables[i++]);
			//	_pulledData[name] = true;
			//}
			name = TableNames.v_cc_Convertible;
			if (allTables || tableDict.ContainsKey(name))
			{
				v_cc_ConvertibleData = ConvertibleTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
			name = TableNames.SeriesIssueNotes;
			if (allTables || tableDict.ContainsKey(name))
			{
				SeriesIssueNotesData = SeriesIssueNotesTable.FromDataTable(data.Tables[i++]);
				_pulledData[name] = true;
			}
		}

		//	This procedure (method) is not in CalcProcedures because it manipulates internal data to this class
		public List<AnalyticsCalculation.NewIssues> spSetupIssueTables(int? scenarioId, StepTimer timer)
		{

			//	Don't process the same scenario twice
			if (ScenarioId == scenarioId)
				return new List<AnalyticsCalculation.NewIssues>();

			//	Use null internally if -99 was passed
			if (scenarioId == -99)
				scenarioId = null;

			//	Save the scenario processed
			ScenarioId = scenarioId;
			//	If this is the same scenario we last processed, there's nothing to do
			if (scenarioId != null && scenarioId == _scenarioIdLast)
				return new List<AnalyticsCalculation.NewIssues>();

			//	If there's no scenario, exit
			if (scenarioId == null)
				return new List<AnalyticsCalculation.NewIssues>();

			//	If we got here, we have a non-null (or non -99) scenario different from the last one we processed,
			//	so reset the last Id (this is so if we switch from 12 to null back to 12 we don't have to recopy
			_scenarioIdLast = scenarioId;

			//	Create changed from base data
			_warrantChanged = v_cc_WarrantWithProposedData.Select(baseData => baseData.Clone()).ToList();
			_certificateIssueChanged = _certificateIssueBase.Select(baseData => baseData.Clone()).ToList();
			_debtChanged = v_cc_DebtWithProposedData.Select(baseData => baseData.Clone()).ToList();
			_debtIssueChanged = _debtIssueBase.Select(baseData => baseData.Clone()).ToList();
			_grantIssueChanged = _grantIssueBase.Select(baseData => baseData.Clone()).ToList();
			_sarIssueChanged = _sarIssueBase.Select(baseData => baseData.Clone()).ToList();
			_seriesIssueChanged = _seriesIssueBase.Select(baseData => baseData.Clone()).ToList();
			_seriesIssueScheduleChanged = _seriesIssueScheduleBase.Select(baseData => baseData.Clone()).ToList();
			_seriesIssueInclusionDatesChanged = _seriesIssueInclusionDatesBase.Select(baseData => baseData.Clone()).ToList();
			if (timer != null) timer.AddStep("Save Base Data");

            //TODO:  Commenting for now since this code is  related to overrides. Can be cleaned up if it is not needed after testing.  
            #region "Overrides code commented"
            //Should understand the logic here since a big chunk of code needs to be commented/removed.			

            var csoData = v_cc_ClientOutcomeScenarioOverrideData.Where(cso => cso.ScenarioID == scenarioId)
                .Select(cso => new { cso.OrgSecuritySeriesID, cso.OvrSecuritySeriesID })
                .ToList();

            //	Update security series id for any overrides
            _seriesIssueChanged.Join(
                csoData,
                si => si.SecuritySeriesID,
                cso => cso.OrgSecuritySeriesID,
                (si, cso) => new { si, cso.OvrSecuritySeriesID })
                .ToList()
                .ForEach(j => j.si.SecuritySeriesID = j.OvrSecuritySeriesID);

            //	Update Debt converts series in case the convert series is overridden
            _debtChanged.Join(
					   csoData,
					   d => d.ConvertSeriesID,
					   cso => cso.OrgSecuritySeriesID,
					   (d, cso) => new { d, cso.OvrSecuritySeriesID })
					   .ToList()
					   .ForEach(j => j.d.ConvertSeriesID = j.OvrSecuritySeriesID);
            if (timer != null) timer.AddStep("Handle Overrides");

            #endregion "Overrides code commented"

            var ids = new Dictionary<int, int>();
            var idss = new Dictionary<string, string>();

            //	Get Overrides with aggregates
             idss = _seriesIssueChanged.Join(
				v_cc_ProposedSecuritySeriesData.Where(ss => (ss.PoExerciseStartDate.HasValue || ss.PoUnitsIssued.HasValue) && ss.Override),
				si => si.SecuritySeriesID,
				ss => ss.SecuritySeriesID,
				(si, ss) => si.IssueID)
				.Distinct()
				.ToDictionary(k => k); 

			//	Remove original certificate issues for overrides with aggregates
			_certificateIssueChanged = _certificateIssueChanged.Where(ci => !idss.ContainsKey(ci.IssueID)).ToList();

			//	Remove original grant issues for overrides with aggregates
			_grantIssueChanged = _grantIssueChanged.Where(gi => !idss.ContainsKey(gi.IssueID)).ToList();

			//	Remove original SAR issues for overrides with aggregates
			_sarIssueChanged = _sarIssueChanged.Where(si => !idss.ContainsKey(si.IssueID)).ToList();

			//	Remove original debt issues for overrides with aggregates
			idss = _seriesIssueChanged.Join(
				v_cc_ProposedSecuritySeriesData.Where(ss => ((ss.PoExerciseStartDate.HasValue || ss.PoUnitsIssued.HasValue) && (SecurityIssueTypes)ss.SecurityIssueTypeID == SecurityIssueTypes.ConDebt) && ss.Override),
				si => si.SecuritySeriesID,
				ss => ss.SecuritySeriesID,
				(si, ss) => si.IssueID)
				.Distinct()
				.ToDictionary(k => k);
			_debtIssueChanged = _debtIssueChanged.Where(di => !idss.ContainsKey(di.IssueID)).ToList();

			//	Remove original series issues for overrides with aggregates
			idss = v_cc_ProposedSecuritySeriesData
				.Where(ss => (ss.PoExerciseStartDate.HasValue || ss.PoUnitsIssued.HasValue || ss.PoDebtIssued.HasValue) && ss.Override)
				.Select(ss => ss.SecuritySeriesID)
				.Distinct()
				.ToDictionary(k => k);
			_seriesIssueChanged = _seriesIssueChanged.Where(si => !idss.ContainsKey(si.SecuritySeriesID)).ToList();
			if (timer != null) timer.AddStep("Handle Removals");

			DateTime minDate = new DateTime(1900, 1, 1);

			#region getOriginalIssueDate
			Func<bool, byte, DateTime?, DateTime?, DateTime?> getOriginalIssueDate = (original, securityIssueTypeID, closedDate, poExerciseStartDate) =>
			{
				DateTime? val = null;
				switch ((SecurityIssueTypes)securityIssueTypeID)
				{
					case SecurityIssueTypes.PreferredStock: //	2
					case SecurityIssueTypes.PreferredUnits: //	5
						val = closedDate;
						break;
					case SecurityIssueTypes.Common: //	1
					case SecurityIssueTypes.RestrictedStock: //	3
					case SecurityIssueTypes.CommonUnits: //	4
					case SecurityIssueTypes.RestrictedUnits: //	6
					case SecurityIssueTypes.OptionPlan: //	7
					case SecurityIssueTypes.Warrant: //	8
					case SecurityIssueTypes.Debt: //	9
					case SecurityIssueTypes.ConDebt: //	11
					case SecurityIssueTypes.StockAppreciationRight: //	12
						val = original ? (poExerciseStartDate ?? minDate) : poExerciseStartDate;
						break;
				}
				return val;
			};
			#endregion
			#region getGiExercisePrice
			Func<byte, decimal?, decimal?, decimal?> getGrantIssueExercisePrice = (securityIssueTypeID, exercisePrice, poExercisePrice) =>
			{
				decimal? val = null;
				switch ((SecurityIssueTypes)securityIssueTypeID)
				{
					case SecurityIssueTypes.Warrant: //	8
						val = exercisePrice;
						break;
					case SecurityIssueTypes.OptionPlan: //	7
						val = poExercisePrice;
						break;
				}
				return val;
			};
			#endregion

			var maxIssueId = _seriesIssueChanged.Count == 0 ? 0 : _seriesIssueChanged.Max(si => Convert.ToInt32(GetNumbers(si.IssueID)));
			maxIssueId = 2000000000 - 1;    // TODO: Remove the 2,000,000,000 once testing is complete

            //TODO:  Commenting for now since this is joining with csoData which is related to overrides
            var newIssues = csoData
                .Join(
                    v_cc_ProposedSecuritySeriesData
                        .Where(ss => (ss.PoExerciseStartDate.HasValue || ss.PoUnitsIssued.HasValue || ss.PoDebtIssued.HasValue) && ss.Override),
                    cso => cso.OvrSecuritySeriesID,
                    ss => ss.SecuritySeriesID,
                    (cso, ss) => new { cso, ss })
                .Join(
                    ems_cc_security_issue_typeData,
                    j1 => j1.ss.SecurityIssueTypeID,
                    sit => sit.SecurityIssueTypeID,
                    (j1, sit) => new { j1.cso, j1.ss, sit })
                .LeftJoin(
                    v_cc_ProposedPreferredData,
                    j2 => j2.ss.SecuritySeriesID,
                    p => p.SecuritySeriesID,
                    (j2, p) => new { j2.cso, j2.ss, j2.sit, p })
                .LeftJoin(
                    v_cc_ProposedOptionPlanData,
                    j3 => j3.ss.SecuritySeriesID,
                    op => op.SecuritySeriesID,
                    (j3, op) => new { j3.cso, j3.ss, j3.sit, j3.p, op })
                .LeftJoin(
                    v_cc_ProposedWarrantData,
                    j4 => j4.ss.SecuritySeriesID,
                    w => w.SecuritySeriesID,
                    (j4, w) => new { j4.cso, j4.ss, j4.sit, j4.p, j4.op, w })
                .LeftJoin(
                    _debtChanged,
                    j5 => j5.ss.SecuritySeriesID,
                    d => d.SecuritySeriesID,
                    (j5, d) => new { j5.cso, j5.ss, j5.sit, j5.p, j5.op, j5.w, d })
                .LeftJoin(
                    v_cc_ProposedStockAppreciationRightData,
                    j6 => j6.ss.SecuritySeriesID,
                    sar => sar.SecuritySeriesID,
                    (j6, sar) => new { j6.ss, j6.sit, j6.p, j6.op, j6.w, j6.d, sar })

                //	Union All
                .Concat(v_cc_clientoutcomescenarioseriesData.Where(cso => cso.ScenarioID == scenarioId)
				.Join(
					v_cc_ProposedSecuritySeriesData
						.Where(ss => (ss.PoExerciseStartDate.HasValue || ss.PoUnitsIssued.HasValue || ss.PoDebtIssued.HasValue) &&
							ss.Proposed && !ss.Existing && !ss.Override),
					cso => cso.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(cso, ss) => new { cso, ss })
				.Join(
					ems_cc_security_issue_typeData,
					j1 => j1.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j1, sit) => new { j1.cso, j1.ss, sit })
				.LeftJoin(
					v_cc_ProposedPreferredData,
					j2 => j2.ss.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.cso, j2.ss, j2.sit, p })
				.LeftJoin(
					v_cc_ProposedOptionPlanData,
					j3 => j3.ss.SecuritySeriesID,
					op => op.SecuritySeriesID,
					(j3, op) => new { j3.cso, j3.ss, j3.sit, j3.p, op })
				.LeftJoin(
					v_cc_ProposedWarrantData,
					j4 => j4.ss.SecuritySeriesID,
					w => w.SecuritySeriesID,
					(j4, w) => new { j4.cso, j4.ss, j4.sit, j4.p, j4.op, w })
				.LeftJoin(
					_debtChanged,
					j5 => j5.ss.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j5, d) => new { j5.cso, j5.ss, j5.sit, j5.p, j5.op, j5.w, d })
				.LeftJoin(
					v_cc_ProposedStockAppreciationRightData,
					j6 => j6.ss.SecuritySeriesID,
					sar => sar.SecuritySeriesID,
					(j6, sar) => new { j6.ss, j6.sit, j6.p, j6.op, j6.w, j6.d, sar })
				)
				.Select(j =>
				{
					var closedDate = j.p != null ? (DateTime?)j.p.ClosedDate : null;
					var exercisePrice = j.w != null ? (decimal?)j.w.ExercisePrice : null;
					var securityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID;
					return new AnalyticsCalculation.NewIssues()
					{
						SecuritySeriesID = j.ss.SecuritySeriesID,
						AffiliateID = 0,
						UnitsIssued = j.ss.PoUnitsIssued ?? 0,
						ClientProvidedID = (string)null,
						OriginalIssueDate = getOriginalIssueDate(true, j.ss.SecurityIssueTypeID, closedDate, j.ss.PoExerciseStartDate),
						CancellationDate = (DateTime?)null,
						SeriesIssueStatusID = 1,
						VestStartDate = getOriginalIssueDate(false, j.ss.SecurityIssueTypeID, closedDate, j.ss.PoExerciseStartDate),
						AttachmentGroupID = (int?)null,
						TaxID = (string)null,
						LegalName = "",
						CostBasis = (decimal?)null,
						IsRestricted = false,
						CiOriginalIssueDate = (DateTime?)null,
						GiExpirationDate = (DateTime?)null,
						GiTerminationDate = (DateTime?)null,
						GiExercisePrice = getGrantIssueExercisePrice(j.ss.SecurityIssueTypeID, exercisePrice, j.ss.PoExercisePrice),
						SecurityIssueMacroTypeID = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID,
						SecurityIssueTypeID = (SecurityIssueTypes)j.sit.SecurityIssueTypeID,
						PoOWScheduleID = j.ss.PoOWScheduleID,
						SariExpirationDate = (DateTime?)null,
						SariExercisePrice = securityIssueTypeID == SecurityIssueTypes.StockAppreciationRight ? j.ss.PoExercisePrice : null,
						SariType = securityIssueTypeID == SecurityIssueTypes.StockAppreciationRight ? (byte?)j.sar.ExerciseType : null,
						DiDebtIssued = j.ss.PoDebtIssued,
						IssueID = "X" + ++maxIssueId,
						IssueGUID = Guid.NewGuid()
					};
				})
				.ToList();
			if (timer != null) timer.AddStep("Get NewIssue Data");

			_seriesIssueChanged.AddRange(newIssues.Select(ni => new SeriesIssueTable()
			{
				IssueID = ni.IssueID,
				SecuritySeriesID = ni.SecuritySeriesID,
				AffiliateID = ni.AffiliateID,
				UnitsIssued = ni.UnitsIssued,
				ClientProvidedID = ni.ClientProvidedID,
				OriginalIssueDate = ni.OriginalIssueDate,
				CancellationDate = ni.CancellationDate,
				SeriesIssueStatusID = ni.SeriesIssueStatusID,
				VestStartDate = ni.VestStartDate,
				IssueGUID = ni.IssueGUID
			}));

			_certificateIssueChanged.AddRange(newIssues.Where(ni => ni.SecurityIssueMacroTypeID == SecurityMacTypes.Equity)
				.Select(ni => new CertificateIssueTable()
				{
					IssueID = ni.IssueID,
					TaxID = ni.TaxID,
					LegalName = ni.LegalName,
					CostBasis = ni.CostBasis,
					IsRestricted = ni.IsRestricted,
					OriginalIssueDate = ni.OriginalIssueDate
				}));

			_grantIssueChanged.AddRange(newIssues.Where(ni => ni.SecurityIssueMacroTypeID == SecurityMacTypes.Option || ni.SecurityIssueMacroTypeID == SecurityMacTypes.Warrant)
				.Select(ni => new GrantIssueTable()
				{
					IssueID = ni.IssueID,
					ExpirationDate = ni.GiExpirationDate,
					TerminationDate = ni.GiTerminationDate,
					ExercisePrice = ni.GiExercisePrice
				}));

			_debtIssueChanged.AddRange(newIssues.Where(ni => ni.SecurityIssueMacroTypeID == SecurityMacTypes.Debt || ni.SecurityIssueMacroTypeID == SecurityMacTypes.ConDebt)
				.Select(ni => new DebtIssueTable()
				{
					IssueID = ni.IssueID,
					DebtIssued = ni.DiDebtIssued
				}));

			_sarIssueChanged.AddRange(newIssues.Where(ni => ni.SecurityIssueMacroTypeID == SecurityMacTypes.StockAppreciationRight)
				.Select(ni => new SARIssueTable()
				{
					IssueID = ni.IssueID,
					ExpirationDate = ni.SariExpirationDate,
					ExercisePrice = ni.SariExercisePrice,
					ExercisedType = (byte?)ni.SariType
				}));

            //	Update #Warrant ConvertsIntoSeriesID's with Overrides
            //TODO:  Commented code related to overrides
            _warrantChanged.Join(
                csoData,
                w => w.ConvertsIntoSeriesID,
                cso => cso.OrgSecuritySeriesID,
                (w, cso) => new { w, cso.OvrSecuritySeriesID })
            .ToList()
            .ForEach(j => j.w.ConvertsIntoSeriesID = j.OvrSecuritySeriesID);

            _seriesIssueScheduleChanged.AddRange(newIssues
				.Where(ni =>
					(
						ni.SecurityIssueMacroTypeID.In(SecurityMacTypes.Option, SecurityMacTypes.Warrant, SecurityMacTypes.StockAppreciationRight) ||
						ni.SecurityIssueTypeID.In(SecurityIssueTypes.Common, SecurityIssueTypes.RestrictedStock, SecurityIssueTypes.CommonUnits, SecurityIssueTypes.RestrictedUnits)
					) && !string.IsNullOrEmpty(ni.PoOWScheduleID))
				.Select(ni => new SeriesIssueScheduleTable()
				{
					IssueID = ni.IssueID,
					ScheduleID = ni.PoOWScheduleID
				}));

			if (timer != null) timer.AddStep("Inserts");

			var csosData = v_cc_ClientOutcomeScenarioScheduleData.Where(cso => cso.ScenarioID == scenarioId).ToList();

			//	Get SeriesIssueSchedule.IssueID's that are marked ignore
			idss = _seriesIssueScheduleChanged.Join(
				_seriesIssueChanged,
				sis => sis.IssueID,
				si => si.IssueID,
				(sis, si) => new { si.SecuritySeriesID, sis.IssueID })
				.Join(
					csosData.Where(cso => cso.Ignore),
					j => j.SecuritySeriesID,
					cso => cso.OvrSecuritySeriesID,
					(j, cso) => j.IssueID)
				.Distinct()
				.ToDictionary(k => k);

			//	Keep only those NOT marked ignore
			_seriesIssueScheduleChanged = _seriesIssueScheduleChanged.Where(sis => !idss.ContainsKey(sis.IssueID)).ToList();

			//	Materialize SeriesIssueSchedule joined to SeriesIssue for re-use
			var sissi = _seriesIssueScheduleChanged.Join(
				_seriesIssueChanged,
				sis => sis.IssueID,
				si => si.IssueID,
				(sis, si) => new { sis, si }).ToList();

			//	Get "new issue" Id's NOT to update
			idss = sissi
				.Join(newIssues.Where(ni =>
					(ni.SecurityIssueMacroTypeID.In(SecurityMacTypes.Option, SecurityMacTypes.Warrant, SecurityMacTypes.StockAppreciationRight) ||
					ni.SecurityIssueTypeID.In(SecurityIssueTypes.Common, SecurityIssueTypes.RestrictedStock, SecurityIssueTypes.CommonUnits, SecurityIssueTypes.RestrictedUnits)) &&
					!string.IsNullOrEmpty(ni.PoOWScheduleID)),
					j1 => j1.sis.IssueID,
					ni => ni.IssueID,
					(j1, ni) => ni.PoOWScheduleID)
				.Distinct()
				.ToDictionary(k => k);

			//	Update the ScheduleID to the Override value
			sissi.Where(j1 => !idss.ContainsKey(j1.sis.ScheduleID))
				.Join(
					csosData,
					j1 => new { j1.si.SecuritySeriesID, j1.sis.ScheduleID },
					cso => new { SecuritySeriesID = cso.OvrSecuritySeriesID, ScheduleID = cso.OrgScheduleID },
					(j1, cso) => new { j1.sis, cso.OvrScheduleID })
				.ToList().ForEach(j2 => j2.sis.ScheduleID = j2.OvrScheduleID);
			if (timer != null) timer.AddStep("Update SeriesIssueSchedule Id's");

			//	Get Issue Id's NOT to insert
			idss = newIssues.Join(
				_seriesIssueInclusionDatesChanged,
				ni => ni.IssueID,
				siid => siid.IssueID,
				(ni, siid) => ni.IssueID)
				.Distinct()
				.ToDictionary(k => k);

			//	Insert inclusion dates
			var maxDate = new DateTime(9999, 12, 31);
			_seriesIssueInclusionDatesChanged
				.AddRange(newIssues.Where(siid => !idss.ContainsKey(siid.IssueID))
				.Select(ni => new SeriesIssueInclusionDatesTable()
				{
					IssueID = ni.IssueID,
					StartDate = ni.OriginalIssueDate,
					EndDate = maxDate,
					SeriesIssueStatusID = SeriesIssueStatus.Active,
					UnitsExercised = 0
				}));

			if (timer != null) timer.AddStep("Insert Inclusion Dates");

			//	Only returned for testing.  The "newIssues" content is only used locally
			return newIssues;

		}
		public void ResetPulledData()
		{
			_pulledData.Clear();
		}
		public void ResetLoadTime()
		{
			LoadTime = TimeSpan.FromTicks(0);
		}
	}

}