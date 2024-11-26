using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi.Enums;
using EM.Entities;
using EM.Entities.Datasource;
using EM.Entities.Repositories.Logi;
using EM.Entities.Users;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests.Logi
{
    public class LogiGroupRepositoryTests : BaseTest
    {
        private const int USER_ID = 1;

        private readonly IOracleContext _dbContextMock;

        public LogiGroupRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public async Task GetAllActiveStandardRoleAsync_Test()
        {
            //Mock.
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_ROLES, new BS__EMS_ROLE[]
                {
                    new BS__EMS_ROLE
                    {
                        ROLEID = 1,
                        ROLENAME = "Stock_Option_Admin",
                        ACTIVE = "Y",
                        STANDARDROLE = "Y"
                    },
                    new BS__EMS_ROLE
                    {
                        ROLEID = 2,
                        ROLENAME = "ESPP_Plan_Admin",
                        ACTIVE = "Y",
                        STANDARDROLE = "Y"
                    },
                    new BS__EMS_ROLE
                    {
                        ROLEID = 3,
                        ROLENAME = "EM_Test_Drive",
                        ACTIVE = "N",
                        STANDARDROLE = "Y"
                    },
                    new BS__EMS_ROLE
                    {
                        ROLEID = 4,
                        ROLENAME = "New_Advisor",
                        ACTIVE = "Y",
                        STANDARDROLE = "N"
                    },
                    new BS__EMS_ROLE
                    {
                        ROLEID = 5,
                        ROLENAME = "HR_Admin",
                        ACTIVE = "N",
                        STANDARDROLE = "N"
                    }
                });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.GetAllActiveStandardRoleAsync();

            //Assert.
            result
               .Should()
               .NotBeEmpty();

            result
                .Should()
                .HaveCount(2);
        }

        [Fact]
        public async Task GetAllLogiGroupAsync_Test()
        {
            //Mock.
            _dbContextMock.WithMockData(x =>
                x.LOGI_EMS_ROLE_GROUP_MAPPING, new LOGI_EMS_ROLE_GROUP_MAPPING[]
                {
                    new LOGI_EMS_ROLE_GROUP_MAPPING
                    {
                        RoleId = 1,
                        LogiGroupId = Guid.Empty
                    },
                     new LOGI_EMS_ROLE_GROUP_MAPPING
                    {
                        RoleId =2,
                        LogiGroupId = Guid.NewGuid()
                    }
                });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.GetAllLogiGroupAsync();

            //Assert.
            result
               .Should()
               .NotBeEmpty();

            result
                .Should()
                .HaveCount(2);
        }

        [Fact]
        public async Task SaveLogiGroupsAsync_Test()
        {
            //Arrange.
            var logiGroups = new List<LogiGroupDbOperation>
            {
                new LogiGroupDbOperation
                {
                    RoleId = 1,
                    LogiGroupId = Guid.NewGuid(),
                    GroupName = "Role_Stock_Option_Admin",
                    SecurityLevel = (short) LegacySecurityLevel.ReadWrite,
                    Type = LogiGroupOperationType.Create
                },
                 new LogiGroupDbOperation
                {
                    RoleId = 1,
                    LogiGroupId = Guid.NewGuid(),
                    GroupName = "Role_Stock_Option_Admin_Readonly",
                    SecurityLevel = (short) LegacySecurityLevel.Read,
                    Type = LogiGroupOperationType.Create
                },
                 new LogiGroupDbOperation
                {
                    RoleId = 2,
                    LogiGroupId = Guid.NewGuid(),
                    GroupName = "Role_HR_Admin",
                    SecurityLevel = (short) LegacySecurityLevel.ReadWrite,
                    Type = LogiGroupOperationType.Delete
                },
                 new LogiGroupDbOperation
                {
                    RoleId = 2,
                    LogiGroupId = Guid.NewGuid(),
                    GroupName = "Role_HR_Admin_Readonly",
                    SecurityLevel = (short) LegacySecurityLevel.Read,
                    Type = LogiGroupOperationType.Delete
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
               x.LOGI_EMS_ROLE_GROUP_MAPPING, new LOGI_EMS_ROLE_GROUP_MAPPING());

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.SaveLogiGroupsAsync(logiGroups, USER_ID);

            //Assert.
            result.Successful
                 .Should()
                 .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task AddUpdateDatasourceMappingAsync_Add_Test()
        {
            //Arrange.
            var lstDatasourceDto = new List<LogiDatasourceMappingModel>
            {
                new LogiDatasourceMappingModel
                {

                    DatasourceId = "90e7d8caf65ed107d1202ck1",
                    UserId = USER_ID,
                    RoleId = 99,
                    CompanyId = 151378,
                    SecurityLevel = (short)LegacySecurityLevel.ReadWrite,
                    LastModDateTime = DateTime.UtcNow,
                    LastModUserId = USER_ID
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
               x.LOGI_EMS_DATASOURCE_MAPPING, new LOGI_EMS_DATASOURCE_MAPPING());
            _dbContextMock.SaveChangesAsync().Returns(1);

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.AddUpdateDatasourceMapping(lstDatasourceDto);

            //Assert.
            result.Successful
                 .Should()
                 .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
            result.RecordsChanged.Equals(1);
        }


        [Fact]
        public async Task AddUpdateDatasourceMappingAsync_Update_Test()
        {
            //Arrange.
            var lstDatasourceDto = new List<LogiDatasourceMappingModel>
            {
                new LogiDatasourceMappingModel
                {

                    DatasourceId = "90e7d8caf65ed107d1202ck1",
                    UserId = USER_ID,
                    RoleId = 99,
                    CompanyId = 151378,
                    SecurityLevel = (short)LegacySecurityLevel.ReadWrite,
                    LastModDateTime = DateTime.UtcNow,
                    LastModUserId = USER_ID
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
               x.LOGI_EMS_DATASOURCE_MAPPING, new LOGI_EMS_DATASOURCE_MAPPING
               {
                   Id = 1,
                   DatasourceId = "90e7d8caf65ed107d1202ck1",
                   SecurityLevel = (short)LegacySecurityLevel.ReadWrite,
                   LastModDateTime = DateTime.UtcNow,
                   LastModUserId = USER_ID
               });
            _dbContextMock.SaveChangesAsync().Returns(1);

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.AddUpdateDatasourceMapping(lstDatasourceDto);

            //Assert.
            result.Successful
                 .Should()
                 .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
            result.RecordsChanged.Equals(1);
        }

        [Fact]
        public async Task UpdateComposerGroupPrivilegeFlag_Test()
        {
            //Arrange.
            var logiGroupId = Guid.NewGuid();
            _dbContextMock.WithMockData(x =>
               x.LOGI_EMS_ROLE_GROUP_MAPPING, new LOGI_EMS_ROLE_GROUP_MAPPING
               {
                   Id = 1,
                   LogiGroupId = logiGroupId,
                   ComposerPrivilegesAdded = "N",
                   SecurityLevel = (short)LegacySecurityLevel.ReadWrite,
                   LastModDateTime = DateTime.UtcNow,
                   LastModUserId = USER_ID
               });
            _dbContextMock.SaveChangesAsync().Returns(1);

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_dbContextMock);
            var result = await subjectUnderTest.UpdateComposerGroupPrivilegeFlag(logiGroupId);

            //Assert.
            result.Successful
                 .Should()
                 .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
            result.RecordsChanged.Equals(1);
        }

        private static LogiGroupRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new LogiGroupRepository(oracleContext);
        }
    }
}
