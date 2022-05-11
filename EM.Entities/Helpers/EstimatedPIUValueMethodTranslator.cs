using System;
using EM.BusinessLogic.Companies.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class EstimatedPIUValueMethodTranslator
    {
        [Transaction]
        public static EstimatedPIUValueMethod TranslateEstimatedPIUValueMethod(string estimatedPIUMethod)
        {
            if (estimatedPIUMethod.ToUpper().Trim() == "G") return EstimatedPIUValueMethod.Gross;
            if (estimatedPIUMethod.ToUpper().Trim() == "N") return EstimatedPIUValueMethod.Net;
            throw new ArgumentException("Cannot translate " + estimatedPIUMethod + " to a Estimated PIU Value enum");
        }

        [Transaction]
        public static string TranslateEstimatedPIUValueMethod(EstimatedPIUValueMethod estimatedPIUMethod)
        {
            if (estimatedPIUMethod == EstimatedPIUValueMethod.Gross) return "G";
            if (estimatedPIUMethod == EstimatedPIUValueMethod.Net) return "N";
            throw new ArgumentException("Cannot translate " + estimatedPIUMethod + " to a Estimated PIU Value string");
        }
    }
}