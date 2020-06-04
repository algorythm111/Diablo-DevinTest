using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.Equityholders;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using NSubstitute;
using NSubstitute.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderRepositoryUnitTests
    {
        [Fact(DisplayName = "")]
        [Trait("Category", "UnitTest")]
        public void X()
        {

            int companyId = 400;
            var participant = new EMS_EQUITYHOLDER()
            {
                EQUITYHOLDERID = 42,
                COMPANYID = companyId
            };

            var taxDistributions = new List<EMS_EQH_TAX_DISTRIBUTION>()
            {
                this.ArrangeTaxDistribution(participant, 1, 10000, new DateTime(2020, 1, 1)),
            };


            IOracleContext db = Substitute.For<IOracleContext>()
                .WithData(c => c.EMS_EQH_TAX_DISTRIBUTIONS, taxDistributions);

            EquityHolderRepository uut = this.CreateRepo(db: db);

        }



        private EMS_EQH_TAX_DISTRIBUTION ArrangeTaxDistribution(
            EMS_EQUITYHOLDER participant,
            int id,
            decimal distributionAmount,
            DateTime distributionDate)
        {
            return new EMS_EQH_TAX_DISTRIBUTION()
            {
                ID = id,
                DISTRIBUTIONAMOUNT = distributionAmount,
                DISTRIBUTIONDATE = distributionDate,
                EMS_EQUITYHOLDER = participant,
                EQUITYHOLDERID = participant.EQUITYHOLDERID
            };
        }

        private EquityHolderRepository CreateRepo(
            IOracleContext db = null,
            IEquityHolderValidationRepository validationRepo = null,
            IBrokerRepository brokerRepo = null,
            IFeatureRepository featureRepo = null)
        {
            return new EquityHolderRepository(
                databaseContext: db,
                equityHolderValidationRepo: validationRepo,
                brokerRepository: brokerRepo,
                featureRepo: featureRepo);
        }
    }
}
