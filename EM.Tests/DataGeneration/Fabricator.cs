using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;

namespace EM.Tests.DataGeneration
{
    public class Fabricator : IDisposable
    {
        public Company Company { get; }
        public StockIncentivePlan Plan { get; private set; }
        public Security Security { get; private set; }

        public List<PerformanceCycleParameter> PerformanceCycleParameters { get; private set; }
        public List<VestingTemplate> VestingTemplates { get; private set; }
        public List<EquityHolder> EquityHolders { get; private set; }
        public List<IAward> Awards { get; private set; }
        public List<OptionExercise> Exercises { get; private set; }
        public List<Warrant> Warrants { get; private set; }

        private readonly BaseTest _source;        

        private readonly bool _newCompany;
        private CompanyGenerator _companyGen;
        private SecurityGenerator _secGen;
        private PlanGenerator _planGen;
        private VestingTemplateGenerator _vestingGen;
        private EquityHolderGenerator _eqhGen;
        private AwardGenerator _awardGen;
        private PerformanceCycleGenerator _perfCycleGen;
        private WarrantGenerator _warrantGen;
        private ExerciseGenerator _exerGen;


        /// <summary>
        /// The IOC wiring from the underlying test will be used to generate the datasets. A brand new company will be created.
        /// </summary>
        /// <param name="sourceTest"></param>
        public Fabricator(BaseTest sourceTest)
        {
            _source = sourceTest;
            _newCompany = true;
            InitializeGenerators();
            Company = _companyGen.GenerateCompany();
            AlwaysGenerate();                     
        }

        /// <summary>
        /// The IOC wiring from the underlying test will be used to generate the datasets. An existing company will be used.
        /// </summary>
        /// <param name="sourceTest"></param>
        /// <param name="companyId"></param>
        public Fabricator(BaseTest sourceTest, int companyId)
        {
            _source = sourceTest;
            Company = _source.CompanyRepository.GetCompanyById(companyId);
            _newCompany = false;
            InitializeGenerators();
            AlwaysGenerate();
        }

        /// <summary>
        /// Creates an equityholder and stores them in the internally tracked collection
        /// </summary>
        /// <returns></returns>
        public EquityHolder GenerateEquityHolder()
        {
            var eqh = _eqhGen.GenerateEquityHolder(Company.Id);
            EquityHolders.Add(eqh);
            return eqh;
        }

        /// <summary>
        /// Creates a performance cycle for use with performance awards.
        /// </summary>
        /// <returns></returns>
        public PerformanceCycleParameter GeneratePerformanceCycleParameter()
        {
            var perfCycle = _perfCycleGen.GeneratePerformanceCycleParameter(Plan.CompanyId, Plan);
            PerformanceCycleParameters.Add(perfCycle);
            return perfCycle;
        }

        public VestingTemplate GenerateVestingTemplate()
        {
            var template = _vestingGen.GenerateVestingTemplate(Company.Id);
            VestingTemplates.Add(template);
            return template;
        }

        public Warrant GenerateWarrant(EquityHolder equityHolder = null)
        {
            if (!EquityHolders.Any())
            {
                GenerateEquityHolder();
            }
            var warrant = _warrantGen.GenerateWarrant(equityHolder ?? EquityHolders.First(),Security);
            Warrants.Add(warrant);
            return warrant;
        }

        public IStockOption GenerateOption(EquityHolder equityHolder = null, VestingTemplate template = null)
        {
            if (!VestingTemplates.Any())
            {
                GenerateVestingTemplate();
            }
            if (!EquityHolders.Any())
            {
                GenerateEquityHolder();               
            }
            var award = _awardGen.GenerateNQSO(equityHolder ?? EquityHolders.First(), Plan, template ?? VestingTemplates.First());
            Awards.Add(award);
            return award;
        }

        public IPerformanceStockOption GeneratePerformanceOption(EquityHolder equityHolder = null, VestingTemplate template = null, PerformanceCycleParameter perfCycle = null)
        {
            if (!VestingTemplates.Any())
            {
                VestingTemplates.Add(_vestingGen.GenerateVestingTemplate(Company.Id));
            }
            if (!EquityHolders.Any())
            {
                GenerateEquityHolder();
            }
            if (!PerformanceCycleParameters.Any())
            {
                GeneratePerformanceCycleParameter();
            }
            var award = _awardGen.GeneratePNQ(equityHolder ?? EquityHolders.First(), Plan, template ?? VestingTemplates.First(), perfCycle ?? PerformanceCycleParameters.First());
            Awards.Add(award);
            return award;
        }

        public IRestrictedAward GenerateRestrictedAward(EquityHolder equityHolder = null, VestingTemplate template = null)
        {
            if (!VestingTemplates.Any())
            {
                VestingTemplates.Add(_vestingGen.GenerateVestingTemplate(Company.Id));
            }
            if (!EquityHolders.Any())
            {
                GenerateEquityHolder();
            }
            var award = _awardGen.GenerateRSA(equityHolder ?? EquityHolders.First(), Plan, template ?? VestingTemplates.First());
            Awards.Add(award);
            return award;
        }

        public IPerformanceRestrictedAward GeneratePerformanceRestrictedAward(EquityHolder equityHolder = null, VestingTemplate template = null, PerformanceCycleParameter perfCycle = null)
        {
            if (!VestingTemplates.Any())
            {
                VestingTemplates.Add(_vestingGen.GenerateVestingTemplate(Company.Id));
            }
            if (!EquityHolders.Any())
            {
                GenerateEquityHolder();
            }
            if (!PerformanceCycleParameters.Any())
            {
                GeneratePerformanceCycleParameter();
            }
            var award = _awardGen.GeneratePSUB(equityHolder ?? EquityHolders.First(), Plan, template ?? VestingTemplates.First(), perfCycle ?? PerformanceCycleParameters.First());
            Awards.Add(award);
            return award;
        }

        public OptionExercise GenerateExercise(IStockOption option = null)
        {
            if (!Awards.Any(x => x is IStockOption))
            {
                GenerateOption();
                option = (IStockOption)Awards.Where(x => x is IStockOption).First();
            }
            var exer = _exerGen.GenerateExercise(option);
            Exercises.Add(exer);
            return exer;
        }

        public void CleanupGeneratedData()
        {
            Dispose();
        }

        public void Dispose()
        {
            if (Exercises.Any())
            {
                foreach (var exer in Exercises)
                {
                    _exerGen.CleanupGeneratedData(exer);
                }
            }
            if (Warrants.Any())
            {
                foreach (var warrant in Warrants)
                {
                    _warrantGen.CleanupGeneratedData(warrant, Company.Id);
                }
            }
            if (Awards.Any())
            {
                foreach (var award in Awards)
                {
                    _awardGen.CleanupGeneratedData(award);
                }
            }
            if (PerformanceCycleParameters.Any())
            {
                foreach (var perf in PerformanceCycleParameters)
                {
                    _perfCycleGen.CleanupGeneratedData(perf, Company.Id);
                }
            }
            if (VestingTemplates.Any())
            {
                foreach (var vt in VestingTemplates)
                {
                    _vestingGen.CleanupGeneratedData(vt,Company.Id);
                }
            }
            if (EquityHolders.Any())
            {
                foreach (var eqh in EquityHolders)
                {
                    _eqhGen.CleanupGeneratedData(eqh);
                }
            }
            if (Plan.Id != 0)
            {
                _planGen.CleanupGeneratedData(Plan.Id, Company.Id);
            }
            if (Security.Id != 0)
            {
                _secGen.CleanupGeneratedData(Security.Id, Company.Id);
            }
            if (_newCompany)
            {
                _companyGen.CleanupGeneratedData(Company.Id);
            }
        }

        private void AlwaysGenerate()
        {
            Security = _secGen.GenerateSecurity(Company.Id);
            Plan = _planGen.GeneratePlan(Company.Id, Security.Id);

            PerformanceCycleParameters = new List<PerformanceCycleParameter>();
            VestingTemplates = new List<VestingTemplate>();            
            EquityHolders = new List<EquityHolder>();
            Awards = new List<IAward>();
            Exercises = new List<OptionExercise>();
            Warrants = new List<Warrant>();
        }

        private void InitializeGenerators()
        {
            _companyGen = new CompanyGenerator(_source.CompanyRepository,_source.Database);
            _secGen = new SecurityGenerator(_source.SecuritiesRepository);
            _planGen = new PlanGenerator(_source.PlanRepository, _source.AwardRepository);
            _vestingGen = new VestingTemplateGenerator(_source.AwardRepository, _source.AwardValidationRepository);
            _eqhGen = new EquityHolderGenerator(_source.EquityHolderRepository);
            _awardGen = new AwardGenerator(_source.AwardRepository, _source.AwardValidationRepository,
                _source.PlanRepository);
            _perfCycleGen = new PerformanceCycleGenerator(_source.AwardRepository);
            _warrantGen = new WarrantGenerator(_source.TransactionRepository);
            _exerGen = new ExerciseGenerator(_source.TransactionRepository);
        }



    }
}
