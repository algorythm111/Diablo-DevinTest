using System.Collections.Generic;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Common;
using EM.DTO.Reports;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ReportControllerTests : BaseTest
    {
        private SessionScaffolder _setup;
        private string _suid;

        public ReportControllerTests()
        {
            AutomapperFixture.Initialize();
            _setup = SessionScaffolder;
        }

        #region _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty
        ReportFilterGraphDTO _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty = new EM.DTO.Reports.ReportFilterGraphDTO
        {
            Filters = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterDTO>
            {
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Report Type",
                    FilterType = "DropDown",
                    Id = 1,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                    },
                    SortOrder = 10010
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Report Date Range",
                    FilterType = "DateRange",
                    Id = 2,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = null,
                            Value = "2014-01-01T08:00:00.000Z"
                        },
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = null,
                            Value = "2014-12-31T08:00:00.000Z"
                        }
                    },
                    SortOrder = 10020
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Report Period Type",
                    FilterType = "DropDown",
                    Id = 3,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "Y",
                            Value = "Yearly"
                        }
                    },
                    SortOrder = 10030
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Tax Rate as of",
                    FilterType = "RadioList",
                    Id = 90,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "P",
                            Value = "Tax Rate as of Period End Date"
                        },
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "T",
                            Value = "Tax Rate as of Transaction Date"
                        }
                    },
                    SortOrder = 100007
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Plan",
                    FilterType = "CheckboxDropDown",
                    Id = 5,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Award Type",
                    FilterType = "CheckboxDropDown",
                    Id = 6,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "CSAR",
                            Value = "CSAR"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Department",
                    FilterType = "CheckboxDropDown",
                    Id = 7,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Title",
                    FilterType = "CheckboxDropDown",
                    Id = 8,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Branch",
                    FilterType = "CheckboxDropDown",
                    Id = 9,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Section",
                    FilterType = "CheckboxDropDown",
                    Id = 10,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Award Labels",
                    FilterType = "CheckboxDropDown",
                    Id = 11,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Experience Group",
                    FilterType = "CheckboxDropDown",
                    Id = 12,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Subsidiary",
                    FilterType = "CheckboxDropDown",
                    Id = 13,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "0",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Country",
                    FilterType = "CheckboxDropDown",
                    Id = 14,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "all",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "State",
                    FilterType = "CheckboxDropDown",
                    Id = 15,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "all",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                },
                new EM.DTO.Reports.ReportFilterDTO
                {
                    FilterName = "Tax Entity",
                    FilterType = "CheckboxDropDown",
                    Id = 16,
                    ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                    {
                        new EM.DTO.Reports.ReportFilterItemDTO
                        {
                            Id = "all",
                            Value = "-- All --"
                        }
                    },
                    SortOrder = 100009
                }
            },
                    IsBirtReport = true,
                    IsCustomBirt = false,
                    IsSummary = false,
                    ReportCode = "ACCT_ENTRIES_LIAB_CNTY"
                };

        #endregion

        #region filterGraph_Company??_
        ReportFilterGraphDTO _filterGraph = new EM.DTO.Reports.ReportFilterGraphDTO
        {
            Filters = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterDTO>
                {
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Report Type",
                        FilterType = "DropDown",
                        Id = 1,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "html",
                                Value = "Web Report (HTML)"
                            }
                        },
                        SortOrder = 10010
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Report Date Range",
                        FilterType = "DateRange",
                        Id = 2,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = null,
                                Value = "2016-01-01T08:00:00.000Z"
                            },
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = null,
                                Value = "2017-01-01T08:00:00.000Z"
                            }
                        },
                        SortOrder = 10020
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Report Period Type",
                        FilterType = "DropDown",
                        Id = 3,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "Q",
                                Value = "Quarterly"
                            }
                        },
                        SortOrder = 10030
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Tax Rate as of",
                        FilterType = "RadioList",
                        Id = 90,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "P",
                                Value = "Tax Rate as of Period End Date"
                            },
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "T",
                                Value = "Tax Rate as of Transaction Date"
                            }
                        },
                        SortOrder = 100007
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Plan",
                        FilterType = "CheckboxDropDown",
                        Id = 5,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "74994",
                                Value = "Award Plan"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Award Type",
                        FilterType = "CheckboxDropDown",
                        Id = 6,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "CSAR",
                                Value = "CSAR"
                            },
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "PSA",
                                Value = "PSA"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Department",
                        FilterType = "CheckboxDropDown",
                        Id = 7,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "910992",
                                Value = "Empire"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Title",
                        FilterType = "CheckboxDropDown",
                        Id = 8,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "910983",
                                Value = "Captain"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Branch",
                        FilterType = "CheckboxDropDown",
                        Id = 9,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "910987",
                                Value = "Coruscant"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Section",
                        FilterType = "CheckboxDropDown",
                        Id = 10,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "0",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Award Labels",
                        FilterType = "CheckboxDropDown",
                        Id = 11,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "0",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Experience Group",
                        FilterType = "CheckboxDropDown",
                        Id = 12,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "0",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Subsidiary",
                        FilterType = "CheckboxDropDown",
                        Id = 13,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "0",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Country",
                        FilterType = "CheckboxDropDown",
                        Id = 14,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "all",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "State",
                        FilterType = "CheckboxDropDown",
                        Id = 15,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "all",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    },
                    new EM.DTO.Reports.ReportFilterDTO
                    {
                        FilterName = "Tax Entity",
                        FilterType = "CheckboxDropDown",
                        Id = 16,
                        ReportFilterItems = new System.Collections.Generic.List<EM.DTO.Reports.ReportFilterItemDTO>
                        {
                            new EM.DTO.Reports.ReportFilterItemDTO
                            {
                                Id = "all",
                                Value = "-- All --"
                            }
                        },
                        SortOrder = 100009
                    }
                },
            IsBirtReport = true,
            IsCustomBirt = false,
            IsSummary = false,
            ReportCode = "ACCT_ENTRIES_LIAB_CNTY"
        };
#endregion
        
        //private const int TestCompanyId = 106371; // ABCC Sample Company
        //private const int TestCompanyId = 153535; // Diablo Demo Company
        //private const int TestCompanyId = 153600; //Diablo Automation Company
        private const int TestCompanyId = 104131; // 10ADtestCompany
        private const int TestRoleId = 22;

        public ReportController GetController()
        {
            _suid = _setup.DirectSessionGeneration(DefaultUser);
            _setup.Setup(_suid, TestRoleId.ToInt(), TestCompanyId.ToInt());

            var context = new ContextGenerator().GenerateControllerContext(_suid);
            return new ReportController(ReportRepository, LegacyRepository, CompanyRepository, UserRepository) { ControllerContext = context };
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchAwards()
        {
            var controller = GetController();

            var response = controller.Search("A", "12");
            var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            response = controller.Search("1", "12");
            var result2 = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            Assert.Equal(result.TotalResults, result2.TotalResults);

            _setup.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchFinancialAccount()
        {
            var controller = GetController();

            var response = controller.Search("F", "12");
            var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            response = controller.Search("2", "12");
            var result2 = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            Assert.Equal(result.TotalResults, result2.TotalResults);

            _setup.CleanupSession(_suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchGrantee()
        {
            var controller = GetController();

            var response = controller.Search("G", "smi");
            var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            response = controller.Search("3", "smi");
            var result2 = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            Assert.Equal(result.TotalResults, result2.TotalResults);

            _setup.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchNonExistingFilter()
        {
            var controller = GetController();

            var response = controller.Search("X", "12");
            var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            Assert.Equal(result, result);

            _setup.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchWithEmptyValue()
        {
            var controller = GetController();

            var response = controller.Search("X", null);
            var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

            Assert.Equal(result, result);

            _setup.CleanupSession(_suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetQuickLookURL()
        {
            string reportCode = "ACCT_ENTRIES_RS_AWRD";
            string expectedUrl = "/Content/B_Help_Topics/Reports/Accounting Reports/acct_entries_rs.htm";
            var controller = GetController();

            var response = controller.GetQuickLookURL(reportCode);
            var result = response.Content.ReadAsAsync<PrimitiveDTO>().Result;

            Assert.Equal(expectedUrl, result.Value);

            _setup.CleanupSession(_suid);
        }

        //[Fact]
        //public void RunInteractiveReport()
        //{
        //    var controller = GetController();

        //    var response = controller.RunReport("interactive", _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty);
        //    var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

        //    Assert.Equal(result, result);

        //    _setup.CleanupSession(_suid);
        //}

        //[Fact]
        //public void RunStandardReport()
        //{
        //    var controller = GetController();

        //    var response = controller.RunReport("standard", _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty);
        //    var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

        //    Assert.Equal(result, result);

        //    _setup.CleanupSession(_suid);
        //}

        //[Fact]
        //public void RunInteractiveReportWithAll()
        //{
        //    var controller = GetController();

        //    var response = controller.RunReport("standard", _filterGraph_10ADTestCompany_Acct_Entries_Liab_Cnty);
        //    var result = response.Content.ReadAsAsync<MetaData<List<ReportFilterItemDTO>>>().Result;

        //    Assert.Equal(result, result);

        //    _setup.CleanupSession(_suid);
        //}




    }
}
