using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Helpers;
using EM.Entities.Results;
using System;
using System.Collections.Generic;
using EM.Utilities.Extensions;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class AnalyticsRepository : SessionInfoRepository, IAnalyticsRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IUserRepository _userRepository;

        //TODO: Remove after implement DB
        private static decimal nextScenarioId = 2;
        private static IList<OutcomeScenario> outcomeScenarios = new List<OutcomeScenario>()
        {
            new OutcomeScenario()
            {
                EnterpriseValue = 100,
                ExitDate = DateTime.Now.Date,
                Name = "Scenario 1",
                ScenarioId = 1,
                ScenarioAdjustmentList = new List<ScenarioAdjustment>()
                {
                    new ScenarioAdjustment()
                    {
                        AdjustmentAmount = -50,
                        AdjustmentId = 1,
                        AdjustmentName = "Adjustment 1"
                    }
                }
            }
        };

        public AnalyticsRepository(
            IOracleContext databaseContext,
            IUserRepository userRepository
         )
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
            _userRepository = userRepository;
        }

        #region Outcome Scenario
        public IEnumerable<OutcomeScenario> GetOutcomeScenarioList(int companyId)
        {
            System.Threading.Thread.Sleep(800);
            return outcomeScenarios;
        }

        public OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId)
        {
            System.Threading.Thread.Sleep(800);
            foreach (var scenario in outcomeScenarios)
            {
                if (scenario.ScenarioId == scenarioId)
                    return scenario;
            }
            return null;
        }

        public ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId)
        {
            System.Threading.Thread.Sleep(800);
            var scenarioId = nextScenarioId++;
            scenario.ScenarioId = scenarioId;
            scenario.CompanyId = companyId;
            scenario.CreateDate = DateTime.Now.Date;
            scenario.ModifyDate = DateTime.Now.Date;
            scenario.CreateUserId = userId;
            scenario.ModifyUserId = userId;
            outcomeScenarios.Add(scenario);

            return new SaveResult() { CreatedIds = new List<int>() { (int)scenarioId } };
        }

        public ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId)
        {
            System.Threading.Thread.Sleep(800);
            var scenario = GetOutcomeScenario(scenarioId, companyId);
            if (scenario == null)
                return new SaveResult() { Errors = new string[] { $"Outcome Scenario with ID {scenarioId} not found" } };

            scenario.Name = newScenario.Name;
            scenario.ExitDate = newScenario.ExitDate;
            scenario.EnterpriseValue = newScenario.EnterpriseValue;
            scenario.ScenarioAdjustmentList = newScenario.ScenarioAdjustmentList;
            scenario.ModifyUserId = userId;
            scenario.ModifyDate = DateTime.Now.Date;

            return new SaveResult() { RecordsChanged = (int)scenarioId };
        }

        public ISaveResult DeleteOutcomeScenario(decimal scenarioId, int companyId)
        {
            System.Threading.Thread.Sleep(800);
            var scenario = GetOutcomeScenario(scenarioId, companyId);
            if (scenario == null)
                return new SaveResult() { Errors = new string[] { $"Outcome Scenario with ID {scenarioId} not found" } };

            outcomeScenarios.Remove(scenario);

            return new SaveResult() { RecordsChanged = (int)scenarioId };
        }
        #endregion

        #region Management Carve-Out
        public List<ManagementCarveOut> GetManagementCarveOutList(int companyId)
        {
            return new List<ManagementCarveOut>() { 
                new ManagementCarveOut() {
                    Id = 0,
                    CarveOutName = "Carve-Out Variable #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.VariableAmount,
                    TotalAllocated = 68.58m,
                    CreatedBy = "ADMIN123",
                    CreateDate = new DateTime(2019, 4, 1)
                },
                new ManagementCarveOut() {
                    Id = 1,
                    CarveOutName = "Carve-Out Fix #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedAmount,
                    TotalAllocated = 29.65m,
                    CreatedBy = "ADMIN9876",
                    CreateDate = new DateTime(2019, 9, 30)
                },
                new ManagementCarveOut() {
                    Id = 2,
                    CarveOutName = "Carve-Out Fix #2",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                    TotalAllocated = 72.36m,
                    CreatedBy = "CEO9998",
                    CreateDate = new DateTime(2019, 3, 31)
                },
                new ManagementCarveOut() {
                    Id = 3,
                    CarveOutName = "Carve-Out Fix #3",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedAmount,
                    TotalAllocated = 0m,
                    CreatedBy = "ADMIN9876",
                    CreateDate = new DateTime(2019, 9, 30)
                },
                new ManagementCarveOut() {
                    Id = 4,
                    CarveOutName = "Carve-Out Fix #4",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                    TotalAllocated = 0m,
                    CreatedBy = "CEO9998",
                    CreateDate = new DateTime(2019, 3, 31)
                },
            };
        }

        public ManagementCarveOutSecurity GetManagementCarveOut(int managementCarveOutId)
        {
            return new ManagementCarveOutSecurity()
            {
                Id = managementCarveOutId,
                CarveOutName = "Carve-Out Fix #2",
                CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                CreatedBy = "CEO9998",
                CreateDate = new DateTime(2019, 31, 3),
                Amount = 100,
                IssueDate = new DateTime(2019, 31, 3),
                PayoutBasis = BusinessLogic.Analytics.Enums.PayoutBasis.DistributableEquity
            };
        }

        public ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId)
        {
            var saveResult = new SaveResult();
            return saveResult;
        }
        #endregion

         #region Waterfall Analysis

        public WaterfallAnalysisOptions GetWaterfallAnalysisOptions(int companyId)
        {
            var waterfallAnalysisOptions = new WaterfallAnalysisOptions();
            var securities = new List<Dictionary<int, string>>();
            var securityEntities = context.BS__EMS_SECURITIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                securityID = x.SECURITYID,
                name = x.SECURITYNAME
            });
            foreach (var security in securityEntities)
            {
                var item = new Dictionary<int, string>
                {
                    {security.securityID.ToInt(), security.name}
                };
                securities.Add(item);
            }
            waterfallAnalysisOptions.Securities = securities;
            var participants = new List<Dictionary<int, string>>();
            var participantEntities = context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                participantID = x.EQUITYHOLDERID,
                lastname = x.LASTNAME,
                firstname = x.FIRSTNAME
            });
            foreach (var participant in participantEntities)
            {
                var item = new Dictionary<int, string>
                {
                    {participant.participantID.ToInt(), participant.lastname + ", " + participant.firstname}
                };
                participants.Add(item);
            }
            waterfallAnalysisOptions.Participants = participants;
            var outcomeScenario = new List<Dictionary<int, string>>();
            outcomeScenario.Add(new Dictionary<int, string> { { 1, "Carve-Out Variable #1" } });
            outcomeScenario.Add(new Dictionary<int, string> { { 2, "Carve-Out Fix #1" } });
            outcomeScenario.Add(new Dictionary<int, string> { { 3, "Carve-Out Fix #2" } });
            waterfallAnalysisOptions.OutcomeScenario = outcomeScenario;
            return waterfallAnalysisOptions;
        }
        #endregion
    }
}