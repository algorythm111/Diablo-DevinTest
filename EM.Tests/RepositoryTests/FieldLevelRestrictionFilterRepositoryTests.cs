using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Equityholders;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Repositories;
using LinqKit;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Primitives;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FieldLevelRestrictionFilterRepositoryTests : BaseTest
    {
        private readonly int userId = 1, companyId = 1;
        private readonly IOracleContext _dbContextMock;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public FieldLevelRestrictionFilterRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _fieldLevelRestrictionFilterRepository = new FieldLevelRestrictionFilterRepository(_dbContextMock);

            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_FILTERS, new EMS_EQUITYHOLDER_FILTERS()
                {
                    COMPANYID = companyId,
                    ISDELETED = "N",
                    EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS = new List<EMS_EQUITYHOLDER_FILTER_USER_MAPPING>
                    {
                        new EMS_EQUITYHOLDER_FILTER_USER_MAPPING { USERID = userId }
                    },
                    EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES = new List<EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE>
                    {
                        new EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE {
                            EQUITYHOLDERATTRIBUTEID = 1,
                            EQUITYHOLDERATTRIBUTEVALUE = "Test"
                        }
                    }
                });

            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDERS, new EMS_EQUITYHOLDER()
                {
                    COMPANYID = companyId,
                    EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS = new List<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>
                    {

                        new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING {
                        EQUITYHOLDERATTRIBUTEID = 1, EQUITYHOLDERATTRIBUTEVALUE = "Test"}
                    }
                });
        }

        [Fact]
        public void GetFilterPredicate()
        {
            var predicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            var eq = new List<EMS_EQUITYHOLDER> { new EMS_EQUITYHOLDER()
                {
                    COMPANYID = companyId,
                    EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS = new List<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>
                    {

                        new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING {
                        EQUITYHOLDERATTRIBUTEID = 1, EQUITYHOLDERATTRIBUTEVALUE = "Test"}
                    }
                }
            };
            var exists = eq.AsQueryable().Any(predicate);
            Assert.True(exists);
        }
    }
}
