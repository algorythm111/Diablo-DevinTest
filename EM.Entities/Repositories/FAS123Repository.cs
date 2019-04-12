using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Taxes;
using EM.Utilities.Extensions;

namespace EM.Entities.Repositories
{
    public class FAS123Repository : BaseRepository, IFAS123Repository
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public FAS123Repository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        #region SFAS123R Setup

        public SFAS123RSetup GetSFAS123RSetup(int companyId)
        {
            var entity = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                SFAS123REffectiveDate = x.SFAS123REFFECTIVEDATE,
                Pre123RForfeitureMethod = x.PRE123RFORFEITURETREATMENT,
                TransitionMethod = x.TRANSITIONMETHOD,
                PreFasValuationMethod = x.PREFASEXPVALMETHOD,
                ApicPoolCalculationMethod = x.APICCALCMETHOD,
                DtaReversalCalculation = x.DTAREVERSALTAXRATEASOF,
                UseEntireTaxBenefitinCalcOfCEDilutedEPS = x.USEENTIRETAXBENEFITINCEDLTN,
                IgnoreCETaxBenefitOrDeficiency = x.IGNOREIFRSTAXBENEFIT,
                DefaultEPFPercentage = x.DEFAULTEPFPERCENTAGE,
                UseFIFOforExpenseReversal = x.USEFIFO4EXPENSEREVERSAL,
                UseHyperbolicForfeitureCalculation = x.USEHYPERBOLICFORFCALC,
                DefaultEffectiveTaxRate = x.FEDTAXBRACKET,
                UseSalePriceOnProxyExerciseReporting = x.USESALEPRICEONPROXYREPORTS
            }).FirstOrDefault();

            if (entity == null)
            {
                return null;
            }

            var setup = new SFAS123RSetup();

            // forfeiture method
            if (entity.Pre123RForfeitureMethod != null)
            {
                setup.Pre123RForfeitureMethod = entity.Pre123RForfeitureMethod.ToLower() == "e" ? Pre123RForfeitureMethod.Estimated : Pre123RForfeitureMethod.Actual;    
            }

            // transition method to FAS123 from the old way
            if (entity.TransitionMethod != null)
            {
                switch (entity.TransitionMethod.ToLower())
                {
                    case "mpa":
                        setup.TransitionMethod = TransitionMethod.ModifiedProspectiveApplication;
                        break;
                    case "mra":
                        setup.TransitionMethod = TransitionMethod.ModifiedRetrospectiveApplication;
                        break;
                    case "pa":
                        setup.TransitionMethod = TransitionMethod.ProspectiveApplication;

                        break;
                }
            }

            // Pre-FAS valuation method to determine old account method for expense recognition
            if (entity.PreFasValuationMethod != null)
            {
                setup.PreAdoptionExpenseRecognized = entity.PreFasValuationMethod == "apb";
                setup.PreAdoptionExpenseMethod = entity.PreFasValuationMethod == "apb" ? PreAdoptionExpenseMethod.APB25 : PreAdoptionExpenseMethod.MinimumValue;
            }

            // APIC pool calculation method
            setup.ApicPoolCalculationMethod = APICPoolCalculationMethod.Regular;
            if (entity.ApicPoolCalculationMethod != null)
            {
                if (entity.ApicPoolCalculationMethod == "a") setup.ApicPoolCalculationMethod = APICPoolCalculationMethod.Alternative;
            }

            // DTA reversal calculation
            if (entity.DtaReversalCalculation != null)
            {
                if (entity.DtaReversalCalculation.ToLower() == "p") setup.DtaReversalCalculation = DTAReversalCalculation.TaxRateAsOfPeriodEndDate;
                if (entity.DtaReversalCalculation.ToLower() == "t") setup.DtaReversalCalculation = DTAReversalCalculation.TaxRateAsOfTransactionDate;
            }

            // normal fields
            if (entity.UseEntireTaxBenefitinCalcOfCEDilutedEPS != null)
            {
                setup.UseEntireTaxBenefitinCalcOfCEDilutedEPS = entity.UseEntireTaxBenefitinCalcOfCEDilutedEPS.ToLower() == "y";
            }

            if (entity.IgnoreCETaxBenefitOrDeficiency != null)
            {
                setup.IgnoreCETaxBenefitOrDeficiency = entity.IgnoreCETaxBenefitOrDeficiency.ToLower() == "y";
            }

            if (entity.UseFIFOforExpenseReversal != null)
            {
                setup.UseFIFOforExpenseReversal = entity.UseFIFOforExpenseReversal.ToLower() == "y";
            }

            if (entity.UseSalePriceOnProxyExerciseReporting != null)
            {
                setup.UseSalePriceOnProxyExerciseReporting = entity.UseSalePriceOnProxyExerciseReporting.ToLower() == "y";
            }

            setup.DefaultEPFPercentage = entity.DefaultEPFPercentage.ToDecimal();
            setup.DefaultEffectiveTaxRate = entity.DefaultEffectiveTaxRate.ToDecimal();

            return setup;
        }

        public void CreateSFAS123RSetup(int companyId, SFAS123RSetup sfas123RSetup)
        {
            throw new NotImplementedException();
        }

        public void DeleteSFAS123RSetup(int companyId, SFAS123RSetup sfas123RSetup)
        {
            throw new NotImplementedException();
        }

        public void UpdateSFAS123RSetup(int companyId, SFAS123RSetup sfas123RSetup)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Fiscal Periods

        public IList<FiscalPeriod> ListFiscalPeriods(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public FiscalPeriod FindFiscalPeriodByID(int fiscalPeriodID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateFiscalPeriod(FiscalPeriod volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteFiscalPeriod(FiscalPeriod volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateFiscalPeriod(FiscalPeriod updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Tax Entities

        public IList<TaxEntity> ListTaxEntities(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public TaxEntity FindTaxEntityByID(int TaxEntityID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateTaxEntity(TaxEntity volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteTaxEntity(TaxEntity volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateTaxEntity(TaxEntity updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Volatility Rates

        public IList<VolatilityRate> ListVolatilityRates(int companyID, int securityID, int pageSize, int page)
        {

            var entities = (from e in context.EMS_VOLATILITY_RATES
                            from d in context.BS__EMS_SECURITIES
                            where e.SECURITYID == d.SECURITYID
                                   && d.COMPANYID == companyID
                                  && d.SECURITYID == securityID
                            select new
                            {
                                VolatilityRateID = e.VOLATILITYRATEID,
                                VolatilityDate = e.VOLATILITYDATE,
                                SecurityId = e.SECURITYID,
                                VolatilityRateAmt = e.VOLATILITYRATEID,
                                ExpectedLife = e.EXPECTEDLIFE,
                                AllExpectedLives = e.ALLEXPECTEDLIVES,
                                SampleExpectedLife = e.SAMPLEEXPECTEDLIFE,
                                BeginDate = e.BEGINDATE,
                                LastModDatetime = e.LASTMODDATETIME,
                                LastModUserID = e.LASTMODUSERID,
                                StatisticalVolatilityRate = e.STATISTICALVOLATILITYRATE
                            }).Skip(pageSize * (page - 1)).Take(pageSize).ToList();


            //return entities.Select(entity => new VolatilityRate()
            //{
            //    VolatilityRateID = entity.VolatilityRateID,
            //    VolatilityDate = entity.VolatilityDate,
            //    SecurityID = entity.SecurityId,
            //    VolatilityRateAmt = entity.VolatilityRateAmt,
            //    ExpectedLife = entity.ExpectedLife,
            //    AllExpectedLives = entity.AllExpectedLives,
            //    SampleExpectedLife = entity.SampleExpectedLife,
            //    BeginDate = entity.BeginDate,
            //    LastModDatetime = entity.LastModDatetime,
            //    LastModUserID = entity.LastModUserID,
            //    StatisticalVolatilityRate = entity.StatisticalVolatilityRate
            //}).ToList();
            return null;
        }

        public IList<ExpectedPerformanceFactor> ListExpectedPerformanceFactor(int companyID, int pageSize, int page)
        {

            

            var entities = (from e in context.EMS_CE_PERFORMANCES
                            from d in context.BS__EMS_STOCK_OPTION_PLANS
                            from s in context.BS__EMS_SECURITIES
                            where e.STOCKOPTIONPLANID == d.STOCKOPTIONPLANID &&
                                  d.SECURITYID == s.SECURITYID &&
                                  s.COMPANYID == companyID
                            select new
                            {
                                GrantDate = e.GRANTDATE,
                                AwardType = e.AWARDTYPE,
                                Plan = "hello",
                                GrantPackageCode = e.GRANTPACKAGECODEID,
                                PerformanceFactor = e.PERFORMANCEFACTOR,
                                AwardNumber = e.AWARDNUMBER,
                                AsOfDate = e.ASOFDATE
                            }).OrderBy(x=>x.GrantDate).Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var perfFactors = new List<ExpectedPerformanceFactor>();
            foreach(var entity in entities)
            {
                var item = new ExpectedPerformanceFactor
                {
                    AwardNumber = entity.AwardNumber,
                    AsOfDate = entity.AsOfDate.ToDateTime(),
                    Plan = null,
                    GrantDate = entity.GrantDate.ToDateTime(),
                    GrantPackageCode = entity.GrantPackageCode.ToString(),
                    PerformanceFactor = entity.PerformanceFactor.ToDecimal()
                };
                AwardType awardType;
                Enum.TryParse(entity.AwardType, true, out awardType);
                item.AwardType = awardType;
                
                perfFactors.Add(item);
            }

            return perfFactors;
        }

        public VolatilityRate FindVolatilityRateByID(int volatilityRateID, int companyId)
        {
            // note that we are matching company ID to prevent data leaks into other companies
            var data = (from v in context.EMS_VOLATILITY_RATES
                        from s in context.BS__EMS_SECURITIES.DefaultIfEmpty()
                        where v.SECURITYID == s.SECURITYID
                              && s.COMPANYID == companyId
                              && v.VOLATILITYRATEID == volatilityRateID
                        select new
                        {
                            VolatilityRate = v
                        }).FirstOrDefault();

            if (data == null) return null;

            var volatityrate = new VolatilityRate();

            //volatityrate.VolatilityRateID = data.VolatilityRate.VOLATILITYRATEID.ToInt();
            //volatityrate.VolatilityDate = data.VolatilityRate.VOLATILITYDATE;
            //volatityrate.SecurityID = data.VolatilityRate.SECURITYID.ToInt();
            //volatityrate.VolatilityRateAmt = data.VolatilityRate.VOLATILITYRATE;
            //volatityrate.ExpectedLife = data.VolatilityRate.EXPECTEDLIFE;
            //volatityrate.AllExpectedLives = data.VolatilityRate.ALLEXPECTEDLIVES;
            //volatityrate.SampleExpectedLife = data.VolatilityRate.SAMPLEEXPECTEDLIFE;
            //volatityrate.BeginDate = data.VolatilityRate.BEGINDATE;
            //volatityrate.LastModDatetime = data.VolatilityRate.LASTMODDATETIME;
            //volatityrate.LastModUserID = data.VolatilityRate.LASTMODUSERID;
            //volatityrate.StatisticalVolatilityRate = data.VolatilityRate.STATISTICALVOLATILITYRATE;
            return volatityrate;
        }

        public void CreateVolatilityRate(VolatilityRate volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteVolatilityRate(VolatilityRate volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateVolatilityRate(VolatilityRate updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Dividend Rates

        public IList<DividendRate> ListDividendRates(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public DividendRate FindDividendRateByID(int DividendRateID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateDividendRate(DividendRate volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteDividendRate(DividendRate volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateDividendRate(DividendRate updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Expected Life

        public IList<ExpectedLife> ListExpectedLifes(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public ExpectedLife FindExpectedLifeByID(int ExpectedLifeID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateExpectedLife(ExpectedLife volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteExpectedLife(ExpectedLife volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateExpectedLife(ExpectedLife updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Forfeiture Percentages

        public IList<ForfeiturePercentage> ListForfeiturePercentages(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public ForfeiturePercentage FindForfeiturePercentageByID(int ForfeiturePercentageID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateForfeiturePercentage(ForfeiturePercentage volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteForfeiturePercentage(ForfeiturePercentage volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateForfeiturePercentage(ForfeiturePercentage updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region EVF - Performance Factor

        public IList<EVFPerformanceFactor> ListEVFPerformanceFactors(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public EVFPerformanceFactor FindEVFPerformanceFactorByID(int EVFPerformanceFactorID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateEVFPerformanceFactor(EVFPerformanceFactor volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteEVFPerformanceFactor(EVFPerformanceFactor volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateEVFPerformanceFactor(EVFPerformanceFactor updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Expected Performance Factor

        public IList<ExpectedPerformanceFactor> ListExpectedPerformanceFactors(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public ExpectedPerformanceFactor FindExpectedPerformanceFactorByID(int ExpectedPerformanceFactorID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreateExpectedPerformanceFactor(ExpectedPerformanceFactor volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeleteExpectedPerformanceFactor(ExpectedPerformanceFactor volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdateExpectedPerformanceFactor(ExpectedPerformanceFactor updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Performance Flags



        public PerformanceFlag FindPerformanceFlagByID(int PerformanceFlagID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreatePerformanceFlag(PerformanceFlag volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeletePerformanceFlag(PerformanceFlag volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdatePerformanceFlag(PerformanceFlag updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Modeling


        #endregion

        #region Peer Group Volatility

        public IList<PeerGroupVolatility> ListPeerGroupVolatilitys(int companyID, int pageSize, int page, DateTime asOfDate)
        {
            throw new NotImplementedException();
        }

        public PeerGroupVolatility FindPeerGroupVolatilityByID(int PeerGroupVolatilityID, int companyId)
        {
            throw new NotImplementedException();
        }

        public void CreatePeerGroupVolatility(PeerGroupVolatility volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void DeletePeerGroupVolatility(PeerGroupVolatility volatilityRate)
        {
            throw new NotImplementedException();
        }

        public void UpdatePeerGroupVolatility(PeerGroupVolatility updatedRate)
        {
            throw new NotImplementedException();
        }

        #endregion





    }
}
