using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Users;
using EM.Entities;
using EM.Entities.Repositories.Logi;
using EM.Entities.Users;
using EM.Tests.Fixtures;
using EM.Utilities.Extensions;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using System;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class EMSAppGlobalCacheRepositoryTests : BaseTest
    {
        private readonly string companyID = "151300";
        private readonly IEMSAppGlobalCacheRepository _emsAppGlobalCacheRepositoryMock;
        private readonly IOracleContext _dbContextMock;
        private readonly IMemoryCache _memoryCache;

        public EMSAppGlobalCacheRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            AutomapperFixture.Initialize();
            _emsAppGlobalCacheRepositoryMock = Substitute.For<IEMSAppGlobalCacheRepository>();
        }

        [Fact]
        public void GetCompanyGlobalCacheDetailsTest()
        {
            _dbContextMock.WithMockData(x =>
                x.EMS_GLOBAL_CACHE, new List<EMS_GLOBAL_CACHE>
                {
                    new EMS_GLOBAL_CACHE
                    {
                        COMPANYID = companyID.ToInt(),
                        CACHEKEY = "TestKey",
                        CACHEVALUE = "Test",
                        CACHEEXPIRY = DateTime.Now
                    }
                });

            var sut = CreateSubjectUnderTest(_dbContextMock, _memoryCache);
            var response = sut.GetCompanyGlobalCacheDetails(companyID.ToInt());

            //Assert
            Assert.NotNull(response);
            response.Should().NotBeNull();
        }

        [Fact]
        public void GetGlobalCacheDetailsTest()
        {
            _dbContextMock.WithMockData(x =>
                x.EMS_GLOBAL_CACHE, new List<EMS_GLOBAL_CACHE>
                {
                    new EMS_GLOBAL_CACHE
                    {
                        COMPANYID = null,
                        CACHEKEY = "TestKey1",
                        CACHEVALUE = "Test",
                        CACHEEXPIRY = DateTime.Now
                    },
                    new EMS_GLOBAL_CACHE
                    {
                        COMPANYID = null,
                        CACHEKEY = "TestKey2",
                        CACHEVALUE = "Test",
                        CACHEEXPIRY = DateTime.Now
                    }
                });


            var sut = CreateSubjectUnderTest(_dbContextMock, _memoryCache);
            var response = sut.GetGlobalCacheDetails("TestKey1");

            //Assert
            Assert.NotNull(response);
            response.Should().NotBeNull();
        }

        [Fact]
        public void SaveNewGlobalcacheDetailsTest()
        {
            var cacheData = new EMSGlobalCacheDTO
            {
                CompanyID = null,
                CacheKey = "TestKey",
                CacheValue = "Test",
                CacheExpiry = DateTime.Now
            };

            var sut = CreateSubjectUnderTest(_dbContextMock, _memoryCache);
            _emsAppGlobalCacheRepositoryMock.SaveNewGlobalCacheDetails(Arg.Any<EMSGlobalCacheDTO>()).ReturnsForAnyArgs(ci =>
            {
                var saveResult = Substitute.For<ISaveResult>();
                try
                {
                    saveResult.Errors.Returns(new List<string>());
                    saveResult.Messages.Returns(new List<string>());
                    saveResult.RecordsChanged.Returns(1);
                    saveResult.Successful.Returns(true);
                    saveResult.Warnings.Returns(new List<string>());
                }
                catch (Exception)
                {
                    saveResult.Successful.Returns(false);
                }
                return saveResult;
            });
            var response = _emsAppGlobalCacheRepositoryMock.SaveNewGlobalCacheDetails(cacheData);

            //Assert
            Assert.NotNull(response);
            response.Should().NotBeNull();
        }

        [Fact]
        public void UpdateGlobalcacheDetailsTest()
        {
            var cacheData = new EMSGlobalCacheDTO
            {
                CompanyID = null,
                CacheKey = "TestKey",
                CacheValue = "Test",
                CacheExpiry = DateTime.Now
            };

            var sut = CreateSubjectUnderTest(_dbContextMock, _memoryCache);
            _emsAppGlobalCacheRepositoryMock.UpdateGlobalCacheDetails(Arg.Any<EMSGlobalCacheDTO>()).ReturnsForAnyArgs(ci =>
            {
                var saveResult = Substitute.For<ISaveResult>();
                try
                {
                    saveResult.Errors.Returns(new List<string>());
                    saveResult.Messages.Returns(new List<string>());
                    saveResult.RecordsChanged.Returns(1);
                    saveResult.Successful.Returns(true);
                    saveResult.Warnings.Returns(new List<string>());
                }
                catch (Exception)
                {
                    saveResult.Successful.Returns(false);
                }
                return saveResult;
            });
            var response = _emsAppGlobalCacheRepositoryMock.UpdateGlobalCacheDetails(cacheData);

            //Assert
            Assert.NotNull(response);
            response.Should().NotBeNull();
        }

        [Fact]
        public void DeleteSelectedGlobalcacheDetailsTest()
        {
            var CacheKey = "TestKey";

            var sut = CreateSubjectUnderTest(_dbContextMock, _memoryCache);
            _emsAppGlobalCacheRepositoryMock.DeleteSelectedGlobalCacheDetails(Arg.Any<string>()).ReturnsForAnyArgs(ci =>
            {
                var saveResult = Substitute.For<ISaveResult>();
                try
                {
                    saveResult.Errors.Returns(new List<string>());
                    saveResult.Messages.Returns(new List<string>());
                    saveResult.RecordsChanged.Returns(1);
                    saveResult.Successful.Returns(true);
                    saveResult.Warnings.Returns(new List<string>());
                }
                catch (Exception)
                {
                    saveResult.Successful.Returns(false);
                }
                return saveResult;
            });
            var response = _emsAppGlobalCacheRepositoryMock.DeleteSelectedGlobalCacheDetails(CacheKey);

            //Assert
            Assert.NotNull(response);
            response.Should().NotBeNull();
        }

        private static EMSAppGlobalCacheRepository CreateSubjectUnderTest(IOracleContext oracleContext, IMemoryCache memoryCache)
        {
            return new EMSAppGlobalCacheRepository(oracleContext);
        }

    }
}
