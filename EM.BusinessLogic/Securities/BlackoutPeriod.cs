using System;
using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities
{
    public class BlackoutPeriod : BaseEntity
    {
        public string Name { get; set; }
        public DateTime BlackoutStart { get; set; }
        public DateTime BlackoutEnd { get; set; }
        public bool IgnoreTerminationNonSection16Insiders { get; set; }
        public BlackoutAssignment BlackoutAssignment { get; set; }
        public List<BlackoutTransactionType> BlackoutMethods { get; set; }
        public List<ParticipantGroup> ParticipantGroups { get; set; }

        public BlackoutPeriod()
        {
            BlackoutMethods = new List<BlackoutTransactionType>();
            ParticipantGroups = new List<ParticipantGroup>();
        }

        [Transaction]
        public ISaveResult Save(
            ISecuritiesRepository securityRepository, IFeatureRepository featureRepository, int companyId, int securityId, int userId)
        {
            if (IsValid)
            {
                return securityRepository.SaveBlackoutPeriod(this, securityId, userId);
            }
            var result = Validate(featureRepository, companyId);
            if (IsValid)
            {
                return Save(securityRepository, featureRepository, companyId, securityId, userId);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(IFeatureRepository featureRepository, int companyId)
        {
            var validator = new BlackoutPeriodValidator(featureRepository, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
