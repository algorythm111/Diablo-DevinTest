using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Enums;
using EM.Entities.Lookups;
using EM.Entities.Reports;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ReportRepositoryTests : BaseTest
    {

        #region _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty
        ReportFilterGraph filterGraph = new ReportFilterGraph
        {
            EmailAddress = null,
            EmailOnComplete = false,
            Filters = new System.Collections.Generic.List<ReportFilter>
        {
        new ReportFilter
        {
            FilterCode = "ReportType",
            FilterName = "Report Type:",
            FilterType = FilterType.DropDown,
            GridHeader = null,
            Id = 1,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 10010
        },
        new ReportFilter
        {
            FilterCode = "ReportDateRange",
            FilterName = "Report Date Range:",
            FilterType = FilterType.DateRange,
            GridHeader = null,
            Id = 2,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 10020
        },
        new ReportFilter
        {
            FilterCode = "MonthQuarter",
            FilterName = "Monthly/Quarterly/Yearly:",
            FilterType = FilterType.DropDown,
            GridHeader = null,
            Id = 3,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 10030
        },
        new ReportFilter
        {
            FilterCode = "Grantee",
            FilterName = "Participant Name:",
            FilterType = FilterType.SearchAndAdd,
            GridHeader = "NAME (PARTICIPANT ID)",
            Id = 81,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100003
        },
        new ReportFilter
        {
            FilterCode = "EmployeeStatus",
            FilterName = "Participant Status:",
            FilterType = FilterType.DropDown,
            GridHeader = null,
            Id = 56,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100006
        },
        new ReportFilter
        {
            FilterCode = "Div_Aw_NonForf",
            FilterName = "Dividends (Non Forfeitable):",
            FilterType = FilterType.DropDown,
            GridHeader = null,
            Id = 91,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100006
        },
        new ReportFilter
        {
            FilterCode = "TaxRateAsOf",
            FilterName = "Calculate DTA Reversal Using:",
            FilterType = FilterType.RadioList,
            GridHeader = null,
            Id = 90,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100007
        },
        new ReportFilter
        {
            FilterCode = "PlanName",
            FilterName = "Plan:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 5,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "AwardType",
            FilterName = "Grant Type:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 6,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Department",
            FilterName = "Department:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 7,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Title",
            FilterName = "Title:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 8,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Branch",
            FilterName = "Branch/Location:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 9,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Section",
            FilterName = "Section:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 10,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "ExperienceGroup",
            FilterName = "Experience Group:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 12,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Subsidiary",
            FilterName = "Subsidiary:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 13,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "Country",
            FilterName = "Country:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 14,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "State",
            FilterName = "State:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 15,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "TaxEntity",
            FilterName = "Tax Entity:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 16,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        },
        new ReportFilter
        {
            FilterCode = "GranteeType",
            FilterName = "Participant Employment Info:",
            FilterType = FilterType.CheckboxDropDown,
            GridHeader = null,
            Id = 21,
            IsRange = false,
            ReportFilterItems = new System.Collections.Generic.List<ReportFilterItem>
            {
            },
            SortOrder = 100009
        }
        },
            IncludeCSV = false,
            IsBirtReport = true,
            IsCustomBirt = false,
            IsSummary = false,
            ReportCode = "APIC_FAS123_POOL",
            UseLegacyReport = false
        };

        #endregion

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const string DUMMY_REPORT_CODE = "DUMMY_REPORT";
        private const string EXCHANGE_REPORT_CODE = "EXCHANGE_RATE";

        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly IUserRepository _userRepo;

        public ReportRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepo = Substitute.For<IFeatureRepository>();
            _companyRepo = Substitute.For<ICompanyRepository>();
            _userRepo = Substitute.For<IUserRepository>();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetAllReports_When_MultiCurrency_Not_Enabled_Test()
        {
            //Arrange.
            MockData();

            // Mock
            _featureRepo.IsMulticurrencyEnabled(Arg.Any<int>()).Returns(false);
            _companyRepo.IsCapTableAnalyticsEnabled(Arg.Any<int>()).Returns(false);
            _companyRepo.IsPIUEnabled(Arg.Any<int>()).Returns(true);
            _userRepo.IsCapTableAnalyticsEnabled(Arg.Any<int>()).Returns(false);

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepo, _userRepo, _companyRepo);
            var reports = sut.GetAllAvailableReports(COMPANY_ID, ROLE_ID, 0);

            //Assert.
            reports.Should().NotBeNullOrEmpty();
            reports.Count.Should().Be(1);
            reports.First().ReportCode.Should().Be(DUMMY_REPORT_CODE);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetAllReports_When_MultiCurrency_Enabled_Test()
        {
            //Arrange.
            MockData();

            // Mock
            _featureRepo.IsMulticurrencyEnabled(Arg.Any<int>()).Returns(true);
            _companyRepo.IsCapTableAnalyticsEnabled(Arg.Any<int>()).Returns(false);
            _companyRepo.IsPIUEnabled(Arg.Any<int>()).Returns(true);
            _userRepo.IsCapTableAnalyticsEnabled(Arg.Any<int>()).Returns(false);

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepo, _userRepo, _companyRepo);
            var reports = sut.GetAllAvailableReports(COMPANY_ID, ROLE_ID, 0);

            //Assert.
            reports.Should().NotBeNullOrEmpty();
            reports.Count.Should().Be(3);
            reports.First().ReportCode.Should().Be(EXCHANGE_REPORT_CODE);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchReportJobsTest()
        {
            // first create a batch job, then check if exists.
            var companyId = 104131; // 10ADTest Company
            var startDate = new DateTime(1900, 1, 1);
            var endDate = new DateTime(2036, 4, 8);

            var jobs = ReportRepository.GetBatchReportJobs(companyId, startDate, endDate);
            Assert.NotEmpty(jobs);
            // brittle due to existing data. using a range check 
            Assert.True(jobs.Any());

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchReportList()
        {
            var companyId = 104131;
            var roleId = 22;

            var queueEntries = ReportRepository.GetAllBatchReports(companyId, roleId);
            Assert.NotEmpty(queueEntries);
            Assert.True(queueEntries.Any());
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetBatchReportQueueEntryTestasSOA()
        {
            var companyId = 104131;
            var roleId = 22;
            int pageNumber = 1;
            int pageSize = 100;

            var (totalCount, queueEntries) = await ReportRepository.GetBatchQueue(companyId, roleId, pageNumber, pageSize);
            
            Assert.NotEmpty(queueEntries);
            Assert.True(queueEntries.Any());
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetBatchReportQueueEntryTestAsAdmin()
        {
            var companyId = 104131;
            var roleId = 1;
            int pageNumber = 1;
            int pageSize = 100;

            var (totalCount, queueEntries) = await ReportRepository.GetBatchQueue(companyId, roleId, pageNumber, pageSize);
            Assert.NotEmpty(queueEntries);
            Assert.True(queueEntries.Any());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchReportDetail()
        {
            var companyId = 104131;
            var batchReportId = 86294;

            var batchReport = ReportRepository.GetBatchReportById(companyId, batchReportId);
            Assert.NotEmpty(batchReport.BatchName);
            Assert.NotEmpty(batchReport.CompanyName);
            Assert.NotEmpty(batchReport.DestinationFolder);
            Assert.NotEmpty(batchReport.Reports);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchReportEntryDetails()
        {
            var companyId = 104131;
            var batchReportEntryId = 2268;

            var bre = ReportRepository.GetBatchReportEntryDetails(companyId, batchReportEntryId);
            Assert.Equal(2268, bre.Id);
            Assert.NotEmpty(bre.ReportName);
            Assert.NotEmpty(bre.ReportCode);
            Assert.NotEmpty(bre.PrintLayout);
            Assert.NotEmpty(bre.PaperSize);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBatchReportSchedule()
        {
            var companyId = 104131;
            var batchReportId = 86294;

            var schedule = ReportRepository.GetBatchReportSchedule(companyId, batchReportId);
            Assert.NotNull(schedule);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetScheduleBatchOptions()
        {
            var companyId = 104131;
            var batchReportId = 86294;

            var options = ReportRepository.GetScheduleOptions(companyId, batchReportId);
            Assert.NotNull(options);
            Assert.NotNull(options.Frequencies);
            Assert.NotNull(options.PeriodTypes);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAllAvailableReportsTest()
        {
            var setup = new SessionScaffolder();
            var companyId = 104131; // 10ADTest
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var reports = ReportRepository.GetAllAvailableReports(companyId, roleId, userId);
            Assert.NotEmpty(reports);
            Assert.True(reports.Count > 370 && reports.Count < 500); // brittle due to existing data. using a range as a gut check
            var report = reports.FirstOrDefault(x => x.ReportCode == "APIC_FAS123_POOL");
            Assert.NotNull(report);
            Assert.Contains(reports, x => x.IsFavorite);
            Assert.Contains(reports, x => !x.IsFavorite);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFavoriteReportsTest()
        {
            var setup = new SessionScaffolder();
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var reports = ReportRepository.GetFavoriteReports(companyId, roleId, userId);
            Assert.NotEmpty(reports);

            // brittle due to existing data. using a range check 
            Assert.True(reports.Count > 4 && reports.Count < 15);
        }

        // disabled until we can stage data for this
        public void GetRecentReportsTest()
        {
            var setup = new SessionScaffolder();
            var companyId = 100943; // abc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var reports = ReportRepository.GetRecentReports(companyId, roleId, userId);
            Assert.NotEmpty(reports);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFavoriteReportTest()
        {
            var setup = new SessionScaffolder();
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");
            var reportCode = "ACCT_EXPN_RS_CNTRY";

            try
            {
                var result = ReportRepository.UpdateFavoriteReport(companyId, roleId, userId, reportCode, true);
                Assert.True(result.Successful);
            }
            finally
            {
                var entities =
                    Database.EMS_USER_PREFERENCES.Where(
                        x =>
                            x.USERID == userId && x.ROLEID == roleId && x.USERPREFERENCETYPEID == 1 &&
                            x.USERPREFERENCEKEY == reportCode).ToList();
                Database.EMS_USER_PREFERENCES.RemoveRange(entities);
                Database.SaveChanges();
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFiltersTest()
        {
            var companyId = 106371; // abcc
            var reportCode = "DEFTAX_RS_COMP_SUBS";
            var roleId = 22;
            //change the userId = 0 below once the userid control is limited for ems_report_company
            var userId = 0;


            var graph = ReportRepository.GetFilters(companyId, reportCode, roleId, userId);
            Assert.Equal(19, graph.Filters.Count);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetReportTest()
        {
            var setup = new SessionScaffolder();
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");
            string reportCode = "DEFTAX_RS_COMP_SUBS";

            var report = ReportRepository.GetReport(companyId, roleId, userId, reportCode);
            Assert.Equal(reportCode, report.ReportCode);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCategorizationOptionsTest()
        {
            var companyId = 106371; // abcc
            var reportCode = "ACCT_EXPN_RS_CNTRY";

            try
            {
                StageData(companyId, reportCode);
                var options = ReportRepository.GetCategorizationOptions(companyId);

                Assert.NotEmpty(options.Audiences);
                Assert.NotEmpty(options.Frequencies);
            }
            finally
            {
                CleanupData(companyId, reportCode);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void RunStandardReportAsHtml()
        {
            var setup = new SessionScaffolder();
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var runReportResult = ReportRepository.RunStandardReport(suid, roleId, userId, companyId, ReportType.Standard, filterGraph, "html");
            Assert.True(runReportResult.Successful);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void RunStandardReportAsCsv()
        {
            var setup = new SessionScaffolder();
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var runReportResult = ReportRepository.RunStandardReport(suid, roleId, userId, companyId, ReportType.Standard, filterGraph, "csv");
            Assert.True(runReportResult.Successful);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void RunStandardReportAsTxt()
        {
            var setup = new SessionScaffolder();
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var companyId = 106371; // abcc
            var roleId = 22; // SOA
            var userId = setup.GetUserId("ENGR");

            var runReportResult = ReportRepository.RunStandardReport(suid, roleId, userId, companyId, ReportType.Standard, filterGraph, "txt");
            Assert.True(runReportResult.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateCategorizationOptionsTest()
        {
            var companyId = 106371; // abcc
            var reportCode = "ACCT_EXPN_RS_CNTRY";
            var options = new ReportOptions();

            try
            {
                StageData(companyId, reportCode);
                options.Audiences.Add(new ReportAudience
                {
                    Audience = "test audience",
                    Id = Database.BS__LOOKUP_VALUES.Where(
                        y => y.LOOKUPCATEGORYID == (int)LookupCategory.ReportAudience && y.VALUE == "test audience")
                        .Select(y => y.LOOKUPID)
                        .FirstOrDefault().ToLong()
                });
                options.Frequencies.Add(new ReportFrequency
                {
                    Frequency = "test frequency",
                    Id = Database.BS__LOOKUP_VALUES.Where(
                        y => y.LOOKUPCATEGORYID == (int)LookupCategory.ReportFrequency && y.VALUE == "test frequency")
                        .Select(y => y.LOOKUPID)
                        .FirstOrDefault().ToLong()
                });
                var result = ReportRepository.UpdateCategorizationOptions(companyId, reportCode, options);
                Assert.True(result.Successful);
            }
            finally
            {
                CleanupData(companyId, reportCode);
            }
        }

        private void StageData(int companyId, string reportCode)
        {
            CleanupData(companyId, reportCode);

            var audienceEntity = new BS__LOOKUP_VALUE();
            audienceEntity.COMPANYID = companyId;
            audienceEntity.LOOKUPCATEGORYID = (int)LookupCategory.ReportAudience;
            audienceEntity.VALUE = "test audience";
            audienceEntity.LOOKUPID = Database.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NEXTVAL FROM DUAL").FirstOrDefault();
            Database.BS__LOOKUP_VALUES.Add(audienceEntity);

            var freqEntity = new BS__LOOKUP_VALUE();
            freqEntity.COMPANYID = null;
            freqEntity.LOOKUPCATEGORYID = (int)LookupCategory.ReportFrequency;
            freqEntity.VALUE = "test frequency";
            freqEntity.LOOKUPID = Database.Database.SqlQuery<long>("SELECT SEQ_BS__LOOKUP_VALUE.NEXTVAL FROM DUAL").FirstOrDefault();
            Database.BS__LOOKUP_VALUES.Add(freqEntity);

            var stagedAudience = new EMS_REPORT_AUDIENCE();
            stagedAudience.COMPANYID = companyId;
            stagedAudience.REPORTCODE = reportCode;
            stagedAudience.AUDIENCEID = 9999999999;
            stagedAudience.LOOKUPID = audienceEntity.LOOKUPID;
            Database.EMS_REPORT_AUDIENCES.Add(stagedAudience);

            var stagedFreq = new EMS_REPORT_FREQUENCY();
            stagedFreq.COMPANYID = companyId;
            stagedFreq.REPORTCODE = reportCode;
            stagedFreq.FREQUENCYID = 9999999999;
            stagedFreq.LOOKUPID = freqEntity.LOOKUPID;
            Database.EMS_REPORT_FREQUENCIES.Add(stagedFreq);

            Database.SaveChanges();
        }

        private void CleanupData(int companyId, string reportCode)
        {
            var assignedAud = Database.EMS_REPORT_AUDIENCES.Where(x =>
                        x.COMPANYID == companyId && x.REPORTCODE == reportCode && x.LOOKUPID ==
                        Database.BS__LOOKUP_VALUES.Where(
                            y => y.LOOKUPCATEGORYID == (int)LookupCategory.ReportAudience && y.VALUE == "test audience")
                            .Select(y => y.LOOKUPID)
                            .FirstOrDefault());
            if (assignedAud.Any()) Database.EMS_REPORT_AUDIENCES.RemoveRange(assignedAud);

            var assignedFreq = Database.EMS_REPORT_FREQUENCIES.Where(x =>
            x.COMPANYID == companyId && x.REPORTCODE == reportCode && x.LOOKUPID ==
            Database.BS__LOOKUP_VALUES.Where(
                y => y.LOOKUPCATEGORYID == (int)LookupCategory.ReportFrequency && y.VALUE == "test frequency")
                .Select(y => y.LOOKUPID)
                .FirstOrDefault());
            if (assignedFreq.Any()) Database.EMS_REPORT_FREQUENCIES.RemoveRange(assignedFreq);

            var audience = Database.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.VALUE == "test audience").ToList();
            var frequency = Database.BS__LOOKUP_VALUES.Where(x => x.VALUE == "test frequency").ToList();

            if (audience.Any()) Database.BS__LOOKUP_VALUES.RemoveRange(audience);
            if (frequency.Any()) Database.BS__LOOKUP_VALUES.RemoveRange(frequency);

            Database.SaveChanges();
        }

        private static ReportRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null,
            IUserRepository userRepository = null, ICompanyRepository companyRepository = null)
        {
            return new ReportRepository(oracleContext, null, featureRepository, userRepository, companyRepository, null);
        }

        private void MockData()
        {
            _dbContextMock.WithMockData(x =>
                x.EMS_REPORT_CATEGORIES, new List<EMS_REPORT_CATEGORY>());
            _dbContextMock.WithMockData(x =>
                x.EMS_REPORT_SUBCATEGORIES, new List<EMS_REPORT_SUBCATEGORY>());
            _dbContextMock.WithMockData(x =>
                x.EMS_USER_PREFERENCES, new List<EMS_USER_PREFERENCE>());
            _dbContextMock.WithMockData(x =>
                x.EMS_REPORTS, new List<EMS_REPORT>()
            {
                new EMS_REPORT
                {
                    REPORTCODE = EXCHANGE_REPORT_CODE,
                    CAPANALYTICSRELATIVEFLAG = "N",
                    ISDELETED = "N",
                    IsMultiCurrencyReport = "Y",
                    EMS_REPORT_AUDIENCE = new List<EMS_REPORT_AUDIENCE>(),
                    EMS_REPORT_FREQUENCY = new List<EMS_REPORT_FREQUENCY>()
                },
                new EMS_REPORT
                {
                    REPORTCODE = "EXCHANGE_REPORT_CODE",
                    CAPANALYTICSRELATIVEFLAG = "N",
                    ISDELETED = "N",
                    IsMultiCurrencyReport = "Y",
                    EMS_REPORT_AUDIENCE = new List<EMS_REPORT_AUDIENCE>(),
                    EMS_REPORT_FREQUENCY = new List<EMS_REPORT_FREQUENCY>()
                },
                new EMS_REPORT
                {
                    REPORTCODE = DUMMY_REPORT_CODE,
                    CAPANALYTICSRELATIVEFLAG = "N",
                    ISDELETED = "N",
                    IsMultiCurrencyReport = "N",
                    EMS_REPORT_AUDIENCE = new List<EMS_REPORT_AUDIENCE>(),
                    EMS_REPORT_FREQUENCY = new List<EMS_REPORT_FREQUENCY>()
                }
            });
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_COMPANIES, new List<BS__EMS_COMPANY>()
            {
                new BS__EMS_COMPANY
                {
                    COMPANYID = COMPANY_ID,
                    BLOCKESPPFINANCIALREPORTS = "N",
                    SECTION16FILERFLAG = "Y"
                },
                new BS__EMS_COMPANY
                {
                    COMPANYID = COMPANY_ID,
                    BLOCKESPPFINANCIALREPORTS = "N",
                    SECTION16FILERFLAG = "Y"
                }
            });
            _dbContextMock.WithMockData(x =>
                x.EMS_REPORT_COMPANY, new List<EMS_REPORT_COMPANY>()
            {
                new EMS_REPORT_COMPANY
                {
                    COMPANYID = COMPANY_ID,
                    ROLEID = ROLE_ID,
                    USERID = 0,
                    REPORTCODE = EXCHANGE_REPORT_CODE
                },
                new EMS_REPORT_COMPANY
                {
                    COMPANYID = COMPANY_ID,
                    ROLEID = ROLE_ID,
                    USERID = 0,
                    REPORTCODE = "EXCHANGE_REPORT_CODE"
                },
                new EMS_REPORT_COMPANY
                {
                    COMPANYID = COMPANY_ID,
                    ROLEID = ROLE_ID,
                    USERID = 0,
                    REPORTCODE = DUMMY_REPORT_CODE
                }
            });
        }

    }
}

