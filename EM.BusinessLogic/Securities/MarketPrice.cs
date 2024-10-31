using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Validation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Securities
{
    public class MarketPrice
    {
        public int SecurityId { get; set; }
        public DateTime PriceDate { get; set; }
        public decimal DefaultPrice { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        private decimal _averagePrice;
        public decimal AveragePrice
        {
            get
            {
                if (LowPrice == 0) return 0;
                _averagePrice = (HighPrice + LowPrice)/2;
                return _averagePrice;
            }
            set { _averagePrice = value; }
        }

        public decimal ClosePrice { get; set; }
        public decimal SpecialPrice { get; set; }

        [Trace]
        public ISaveResult Save(int companyId, ISecuritiesRepository securitiesRepository)
        {
            var validator = new MarketPriceValidator();
            var result = validator.Validate(this);
            if (result.IsValid)
            {
                return securitiesRepository.SaveMarketPrice(companyId, this);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }
    }
}
