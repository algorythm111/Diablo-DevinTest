using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Entities.Companies;
using EM.Entities.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EM.BusinessLogic.Lookup;
using EM.Entities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Data;
using System.Text;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class DataOperations : BaseWebDriverTest
    {
        public DataOperations()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [TestCase(LoginRole.StockOptionAdmin)]
        [TestCase(LoginRole.ESPPPlanAdmin)]
        public void SaveReportMetadata(LoginRole loginRole)
        {
            var fileName = $"Reports_{loginRole}.txt";
            var path = Path.Combine(EnvironmentManager.Instance.CurrentDirectory, fileName);
            var user = EnvironmentManager.Instance.MultipleRolesRW;
            var apiClient = WebApiClient.Login(user.Name, user.Password, (int)loginRole, CompanyId);

            var contents = apiClient.GetAllAvailableReports()
                .Where(x => !x.IsCustomBirt)
                .Select(r =>
                {
                    ReportsEnum reportsEnum;
                    string attributeFileName = null;
                    int attributeColumnsCount = -1;
                    if (Enum.TryParse(r.ReportCode, out reportsEnum))
                    {
                        attributeFileName = reportsEnum.FileName();
                        attributeColumnsCount = reportsEnum.ColumnsCount();
                    }

                    var value = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(r.Name.ToLower());
                    value = Regex.Replace(value, @"\W", "");
                    value = Regex.Replace(value, @"^(?=\d)", "_");
                    return
                        $@"[Report(Code = ""{r.ReportCode}"", Title = ""{r.Name}"", Name = ""{r.Title}"", FileName = ""{attributeFileName}"", ColumnsCount = {attributeColumnsCount})]" +
                        $"{Environment.NewLine}{value},{Environment.NewLine}";
                });

            File.WriteAllLines(path, contents);
        }

        [Test]
        public void RemoveTemporaryCompanies()
        {
            var companies = ApiClient.GetCompanyNames().Where(x => x.Value.StartsWith("~"));

            var username = EnvironmentManager.Instance.MultipleRolesRW.Name;
            var password = EnvironmentManager.Instance.MultipleRolesRW.Password;

            Parallel.ForEach(companies, company =>
                WebApiClient.Login(username, password, (int)LoginRole.StockOptionAdmin, company.Key).DeleteCompany(company.Key).CheckSuccess());
        }

        [Test]
        public void AddPricesToSecurity()
        {
            var securityId = TestData.SecurityId.OptionShares;
            var marketPrices = GetMarketPrices(securityId, 10, 90, 2000, 2000);
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 16 };

            var existingPrices = new HashSet<DateTime>(ApiClient.GetMarketPrices(securityId).Select(p => p.PriceDate));
            marketPrices = marketPrices.Where(p => !existingPrices.Contains(p.PriceDate)).ToList();

            //foreach (var price1 in marketPrices)
            //    ApiClient.CreateMarketPrice(securityId, price1).CheckSuccess();
            Parallel.ForEach(marketPrices, parallelOptions, price => ApiClient.CreateMarketPrice(securityId, price).CheckSuccess());
        }

        private List<MarketPrice> GetMarketPrices(int securityId, int minPrice, int maxPrice, int daysBack, int daysForward)
        {
            var marketPrices = new List<MarketPrice>();
            var previousPrice = decimal.Round((minPrice + maxPrice) / 2m);
            for (int i = -daysBack; i <= daysForward; i++)
            {
                var price = new MarketPrice();
                price.SecurityId = securityId;
                price.PriceDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddDays(i);
                price.ClosePrice = Math.Max(minPrice, Math.Min(maxPrice, previousPrice + StaticRandom.GetInt(0, 5) - 2));
                price.LowPrice = Math.Max(minPrice, Math.Min(maxPrice, price.ClosePrice - StaticRandom.GetInt(0, 6)));
                price.HighPrice = Math.Max(minPrice, Math.Min(maxPrice, price.ClosePrice + StaticRandom.GetInt(0, 6)));
                price.SpecialPrice = StaticRandom.GetInt((int)price.LowPrice, (int)price.HighPrice + 1);
                marketPrices.Add(price);
                previousPrice = price.ClosePrice;
            }
            return marketPrices;
        }

        [TestCase("AUTOM8")]
        [TestCase("ATEST14")]
        [TestCase("READONLY")]
        [TestCase("SREADONLY")]
        public void CreateUser(string loginId)
        {
            if (!Db.Database.BS__EMS_USERS.Any(x => x.LOGINID.ToUpper() == loginId))
            {
                var userId = Db.UserManagementRepository.CreateUser(new User
                {
                    FirstName = StaticRandom.GetString(),
                    LastName = StaticRandom.GetString()
                }, 0).CheckSuccess().CreatedIds.Single();

                var userEntity = Db.Database.BS__EMS_USERS.Single(x => x.USERID == userId);
                userEntity.LOGINID = loginId;
                userEntity.SSOENABLED = "N";
                Db.Database.SaveChanges();
            }
        }

        [Test]
        public void SetUserPassword()
        {
            var multipleRolesRW = EnvironmentManager.Instance.MultipleRolesRW;
            var multipleRolesRO = EnvironmentManager.Instance.MultipleRolesRO;
            var StockOptionAdminRO = EnvironmentManager.Instance.StockOptionAdminRO;
            var SecurityAdmin = EnvironmentManager.Instance.SecurityAdmin;

            ChangePasswordAndEnable(multipleRolesRW.Name, multipleRolesRW.Password);
            if (multipleRolesRO != null)
                ChangePasswordAndEnable(multipleRolesRO.Name, multipleRolesRO.Password);
            if (StockOptionAdminRO != null)
                ChangePasswordAndEnable(StockOptionAdminRO.Name, StockOptionAdminRO.Password);
            if (SecurityAdmin != null)
                ChangePasswordAndEnable(SecurityAdmin.Name, SecurityAdmin.Password);
        }

        [TestCase("ATEST14", LoginRole.SecurityAdmin)]
        [TestCase("SREADONLY", LoginRole.StockOptionAdmin)]
        [TestCase("READONLY", LoginRole.AccountingAnonymous)]
        [TestCase("READONLY", LoginRole.AccountingSetup)]
        [TestCase("READONLY", LoginRole.BatchReportingOnly)]
        [TestCase("READONLY", LoginRole.Broker)]
        [TestCase("READONLY", LoginRole.CustomerServiceRep)]
        [TestCase("READONLY", LoginRole.ESPPPlanAdmin)]
        [TestCase("READONLY", LoginRole.HrAdmin)]
        [TestCase("READONLY", LoginRole.HrWithExercises)]
        [TestCase("READONLY", LoginRole.ImplementationAdmin)]
        [TestCase("READONLY", LoginRole.Modeling)]
        [TestCase("READONLY", LoginRole.ReportsOnly)]
        [TestCase("READONLY", LoginRole.Section16Admin)]
        [TestCase("READONLY", LoginRole.SoaPptRo)]
        [TestCase("READONLY", LoginRole.SoaTransactionsRo)]
        [TestCase("READONLY", LoginRole.StockOptionAdmin)]
        public void AddCompanyRoleUser(string loginId, LoginRole loginRole)
        {
            int roleId = (int)loginRole;

            var userId = Db.Database.BS__EMS_USERS.Single(
                x => x.LOGINID.ToUpper() == loginId.ToUpper()
            ).USERID;

            if (!Db.Database.BS__EMS_COMPANY_ROLES.Any(cr => cr.COMPANYID == CompanyId && cr.ROLEID == roleId))
            {
                Db.Database.BS__EMS_COMPANY_ROLES.Add(new BS__EMS_COMPANY_ROLE
                {
                    COMPANYID = CompanyId,
                    ROLEID = roleId,
                    USENEWUX = "Y"
                });
            }
            Db.Database.SaveChanges();

            if (!Db.Database.BS__EMS_USER_ROLES.Any(ur => ur.USERID == userId && ur.ROLEID == roleId))
            {
                Db.Database.BS__EMS_USER_ROLES.Add(new BS__EMS_USER_ROLE
                {
                    USERID = userId,
                    ROLEID = roleId,
                });
            }
            Db.Database.SaveChanges();

            if (!Db.Database.BS__EMS_COMPANY_ROLE_USERS.Any(cru => cru.COMPANYID == CompanyId && cru.ROLEID == roleId && cru.USERID == userId))
            {
                Db.Database.BS__EMS_COMPANY_ROLE_USERS.Add(new BS__EMS_COMPANY_ROLE_USER
                {
                    USERID = userId,
                    ROLEID = roleId,
                    COMPANYID = CompanyId,
                    SECURITYLEVEL = (int)LegacySecurityLevel.ReadWrite
                });
            }
            Db.Database.SaveChanges();
        }

        [TestCase("Certent Automation Company", LoginRole.BamlEsppApi)]
        public void AssignBamlEsppApiRoleToCompany(string companyName, LoginRole loginRole)
        {
            var companyId = Db.Database.BS__EMS_COMPANIES.Single(
                x => x.COMPANYNAME == companyName
            ).COMPANYID;

            if (!Db.Database.BS__EMS_COMPANY_ROLES.Any(x => x.ROLEID == (int)loginRole && x.COMPANYID == companyId))
            {
                Db.Database.BS__EMS_COMPANY_ROLES.Add(new BS__EMS_COMPANY_ROLE
                {
                    ROLEID = (int)loginRole,
                    COMPANYID = companyId,
                    USENEWUX = "Y",
                    ENABLECLASSICUX = "Y"
                });
                Db.Database.SaveChanges();
            }
        }

        [TestCase("Certent Automation Company")]
        public void EnablePeerGroupVolatility(string companyName)
        {
            var companyEntity = Db.Database.BS__EMS_COMPANIES.Single(x => x.COMPANYNAME == companyName);
            companyEntity.PEERGROUPVOLATILITYENABLEDFLAG = "Y";
            Db.Database.SaveChanges();
        }

        [Test]
        public void AssignRoles()
        {
            var roleIds = new[] {
                LoginRole.Advisor,
                LoginRole.Broker,
                LoginRole.BrokerIntegrator,
                LoginRole.AccountingAnonymous,
                LoginRole.AccountingSetup,
                LoginRole.BatchReportingOnly,
                LoginRole.CustomerServiceRep,
                LoginRole.DashboardEditor,
                LoginRole.DeveloperOperations,
                LoginRole.EmTestDrive,
                LoginRole.ESPPAccountingAdmin,
                LoginRole.ESPPAccountingAnonymous,
                LoginRole.ESPPPlanAdmin,
                LoginRole.ESPPReportsOnly,
                LoginRole.HrAdmin,
                LoginRole.HrWithExercises,
                LoginRole.ImplementationAdmin,
                LoginRole.Modeling,
                LoginRole.ReportsOnly,
                LoginRole.ReportBuilder,
                LoginRole.SoaPptRo,
                LoginRole.SoaTransactionsRo,
                LoginRole.StockOptionAdmin,
                LoginRole.SystemAdministrator,
                LoginRole.Section16Admin,
                LoginRole.SecurityAdmin,
                LoginRole.BamlEsppApi,
            }.Select(x => (decimal)x);

            var userId = Db.Database.BS__EMS_USERS.Single(
                x => x.LOGINID == EnvironmentManager.Instance.MultipleRolesRW.Name.ToUpper()
            ).USERID;

            foreach (var roleId in roleIds)
            {
                if (!Db.Database.BS__EMS_ROLES.Any(r => r.ROLEID == roleId))
                    continue;

                if (!Db.Database.BS__EMS_USER_ROLES.Any(ur => ur.USERID == userId && ur.ROLEID == roleId))
                {
                    Db.Database.BS__EMS_USER_ROLES.Add(new BS__EMS_USER_ROLE
                    {
                        USERID = userId,
                        ROLEID = roleId,
                    });
                    Db.Database.SaveChanges();
                }

                var parameters = new object[]
                {
                    new OracleParameter("roleid", roleId),
                    new OracleParameter("userid", userId),
                    new OracleParameter("securitylevel", (int)LegacySecurityLevel.ReadWrite)
                };
                Db.Database.Database.ExecuteSqlCommand(@"
                    insert into BS__EMS_COMPANY_ROLE_USER 
                    (ROLEID, USERID, COMPANYID, SECURITYLEVEL)
                    select :roleid, :userid, COMPANYID, :securitylevel 
                    from BS__EMS_COMPANY_ROLE
                    where ROLEID = :roleid
                    and COMPANYID not in
                    (
                        select COMPANYID 
                        from BS__EMS_COMPANY_ROLE_USER
                        where USERID = :userid and ROLEID = :roleid
                    )",
                    parameters);

                //var assignedCompanies = Db.Database.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId && x.ROLEID == roleId).Select(x => x.COMPANYID);
                //var companiesToAssign = Db.Database.BS__EMS_COMPANY_ROLES
                //    .Where(cr => cr.ROLEID == roleId)
                //    .Select(cr => cr.COMPANYID)
                //    .Except(assignedCompanies);
                //Db.Database.BS__EMS_COMPANY_ROLE_USERS.AddRange(companiesToAssign.Select(c =>
                //    new BS__EMS_COMPANY_ROLE_USER
                //    {
                //        USERID = userId,
                //        ROLEID = roleId,
                //        COMPANYID = c,
                //        SECURITYLEVEL = (int)LegacySecurityLevel.ReadWrite
                //    }));

                Db.Database.SaveChanges();
            }
        }

        [Test]
        public void GetUserPasswords()
        {
            var multipleRolesRW = EnvironmentManager.Instance.MultipleRolesRW;
            var multipleRolesRO = EnvironmentManager.Instance.MultipleRolesRO;
            var StockOptionAdminRO = EnvironmentManager.Instance.StockOptionAdminRO;
            var SecurityAdmin = EnvironmentManager.Instance.SecurityAdmin;

            var password_multipleRolesRW = Db.GetPassword(multipleRolesRW.Name);
            var password_multipleRolesRO = Db.GetPassword(multipleRolesRO.Name);
            var password_StockOptionAdminRO = Db.GetPassword(StockOptionAdminRO.Name);
            var password_SecurityAdmin = Db.GetPassword(SecurityAdmin.Name);
        }

        [TestCase(999)]
        public void SetWebSiteTimeout(decimal timeoutInMinutes)
        {
            Db.SetWebSiteTimeout(EnvironmentManager.Instance.CompanyId, timeoutInMinutes);
        }

        private void ChangePasswordAndEnable(string loginId, string password)
        {
            loginId = loginId.ToUpper();
            var user = Db.Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == loginId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var p1 = new OracleParameter("password", password);
            var p2 = new OracleParameter("loginid", loginId);
            var parameters = new object[] { p1, p2 };
            var result = Db.Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT(:password) WHERE UPPER(LOGINID) = :loginid", parameters);
            if (result <= 0)
            {
                throw new InvalidOperationException("");
            }

            user.PASSWORDMUSTCHANGE = "N";
            user.PASSWORDMODIFIEDDATE = DateTime.Now;
            user.UNSUCCESSFULLOGINATTEMPTS = 0;
            user.ACCOUNTDISABLED = "N";
            user.PASSWORDNEVEREXPIRES = "Y";
            user.PASSWORDVALIDFORDAYS = 3650;

            Db.Database.SaveChanges();
        }

        [Test]
        public void AddBamlPartnerApiUser()
        {
            var loginId = Db.SchemaPropertiesRepository.GetSchemaPropertyValueByName("PARTNER_API_BAML_USER");
            var roleName = Db.SchemaPropertiesRepository.GetSchemaPropertyValueByName("PARTNER_API_BAML_ROLE");
            var userId = Db.Database.BS__EMS_USERS.Single(u => u.LOGINID == loginId).USERID;
            var roleId = (int)Db.Database.BS__EMS_ROLES.Single(r => r.ROLENAME == roleName).ROLEID;
            Db.AddCompanyRoleUser(CompanyId, roleId, userId);
        }

        [Test]
        public void SetBamlPartnerApiUrls()
        {
            var apiUrl = new Uri(new Uri(EnvironmentManager.Instance.BaseUrl), "em/api/").ToString();
            Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "PARTNER_API_BAML_BASEURL", apiUrl);
            Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "PARTNER_API_BAML_USERMGMT_BASEURL", apiUrl);
        }

        [Test]
        public void EsppEligibilityMaterialization()
        {
            foreach (var offeringPeriod in Db.Database.ESPP_OFFERING_PERIODS)
            {
                //try
                //{
                var eligibilities = Db.Database.ESPP_ELIGIBILITIES.Where(x => x.OFFERINGPERIODID == offeringPeriod.OFFERINGPERIODID);
                var taxId = eligibilities.Select(x => x.TAXID).ToList();
                var materialized = eligibilities.ToList();
                if (materialized.Any())
                    Debug.WriteLine($"Success: OFFERINGPERIODID = {offeringPeriod.OFFERINGPERIODID}");
                else
                    Debug.WriteLine($"No eligibilities: OFFERINGPERIODID = {offeringPeriod.OFFERINGPERIODID}");
                //}
                //catch (InvalidCastException)
                //{
                //    Debug.WriteLine($"InvalidCastException: OFFERINGPERIODID = {offeringPeriod.OFFERINGPERIODID}");
                //}
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void CreateManyConvertibleDebtIssuances()
        {
            var apiClient2 = WebApiClient.Login(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.StockOptionAdmin, EnvironmentManager.Instance.Company2Id);

            var seedCapital = new List<SeedCapital>();
            for (int i = 0; i < 10; ++i)
            {
                seedCapital.Add(SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, SecurityType.ConvertibleDebt, TestData.SecurityId.AwardShares, GetNextName()));
                seedCapital.Last().Id = apiClient2.CreateSeedCapital(seedCapital.Last()).CreatedId();
            }

            var equityHolder = new List<EquityHolder>();
            for (int i = 0; i < 10; ++i)
            {
                equityHolder.Add(EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName()));
                equityHolder.Last().Id = apiClient2.CreateEquityHolder(equityHolder.Last()).CreatedId();
            }

            for (int i = 0; i < 10; ++i)
            {
                for (int j = 0; j < 10; ++j)
                {
                    var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital[i], equityHolder[j].Id, GetNextName());
                    issuance.Id = apiClient2.CreateSeedCapitalTransaction(issuance).CreatedId();
                }
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void CreateStateLookups()
        {
            var states = new[]
            {
                Tuple.Create("AL", "Alabama"),
                Tuple.Create("AK", "Alaska"),
                Tuple.Create("AZ", "Arizona"),
                Tuple.Create("AR", "Arkansas"),
                Tuple.Create("CA", "California"),
                Tuple.Create("CO", "Colorado"),
                Tuple.Create("CT", "Connecticut"),
                Tuple.Create("DC", "District of Columbia"),
                Tuple.Create("DE", "Delaware"),
                Tuple.Create("FL", "Florida"),
                Tuple.Create("GA", "Georgia"),
                Tuple.Create("HI", "Hawaii"),
                Tuple.Create("ID", "Idaho"),
                Tuple.Create("IL", "Illinois"),
                Tuple.Create("IN", "Indiana"),
                Tuple.Create("IA", "Iowa"),
                Tuple.Create("KS", "Kansas"),
                Tuple.Create("KY", "Kentucky"),
                Tuple.Create("LA", "Louisiana"),
                Tuple.Create("ME", "Maine"),
                Tuple.Create("MD", "Maryland"),
                Tuple.Create("MA", "Massachusetts"),
                Tuple.Create("MI", "Michigan"),
                Tuple.Create("MN", "Minnesota"),
                Tuple.Create("MS", "Mississippi"),
                Tuple.Create("MO", "Missouri"),
                Tuple.Create("MT", "Montana"),
                Tuple.Create("NE", "Nebraska"),
                Tuple.Create("NV", "Nevada"),
                Tuple.Create("NH", "New Hampshire"),
                Tuple.Create("NJ", "New Jersey"),
                Tuple.Create("NM", "New Mexico"),
                Tuple.Create("NY", "New York"),
                Tuple.Create("NC", "North Carolina"),
                Tuple.Create("ND", "North Dakota"),
                Tuple.Create("OH", "Ohio"),
                Tuple.Create("OK", "Oklahoma"),
                Tuple.Create("OR", "Oregon"),
                Tuple.Create("PA", "Pennsylvania"),
                Tuple.Create("PR", "Puerto Rico"),
                Tuple.Create("RI", "Rhode Island"),
                Tuple.Create("SC", "South Carolina"),
                Tuple.Create("SD", "South Dakota"),
                Tuple.Create("TN", "Tennessee"),
                Tuple.Create("TX", "Texas"),
                Tuple.Create("UT", "Utah"),
                Tuple.Create("VT", "Vermont"),
                Tuple.Create("VA", "Virginia"),
                Tuple.Create("WA", "Washington"),
                Tuple.Create("WV", "West Virginia"),
                Tuple.Create("WI", "Wisconsin")
            };

            const string countryCode = TestData.CountryCode.UnitedStates;

            var countryLookupId = ApiClient.GetLookupCategory((int)LookupCategory.Country).LookupValues
                .Single(l => l.Value == countryCode).Id;
            var existingStateCodes = new HashSet<string>(ApiClient.GetLookupCategory((int)LookupCategory.State)
                .LookupValues.Where(l => l.ParentLookupValue.Value == countryCode).Select(l => l.Value));
            foreach (var state in states)
            {
                if (!existingStateCodes.Contains(state.Item1))
                {
                    var lookup = new LookupCategoryValueDomain
                    {
                        Id = (int)LookupCategory.State,
                        Value = state.Item1,
                        Description = state.Item2,
                        ParentLookupValueId = countryLookupId
                    };
                    ApiClient.SaveLookup(lookup);
                }
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void CreateStockExchangeLookups()
        {
            var exchanges = new[]
            {
                Tuple.Create("XNAS", "NASDAQ"),
                Tuple.Create("XNYS", "New York Stock Exchange"),
                Tuple.Create("XASE", "NYSE Amex Equities"),
                Tuple.Create("XLON", "London Stock Exchange"),
                Tuple.Create("ARCX", "NYSE Arca"),
                Tuple.Create("XTSE", "Toronto Stock Exchange"),
                Tuple.Create("CBSX", "CBOE Stock Exchange"),
                Tuple.Create("OOTC", "OTC Bulletin Board - Other OTC"),
            };

            var existingExchanges = new HashSet<string>(ApiClient.GetLookupCategory((int)LookupCategory.StockExchanges)
                .LookupValues.Select(l => l.Value));
            foreach (var exchange in exchanges)
            {
                if (!existingExchanges.Contains(exchange.Item1))
                {
                    var lookup = new LookupCategoryValueDomain
                    {
                        Id = (int)LookupCategory.StockExchanges,
                        Value = exchange.Item1,
                        Description = exchange.Item2,
                    };
                    ApiClient.SaveLookup(lookup);
                }
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void SerializeAllDtoClasses()
        {
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.Indented
            };

            var outputFileName = Path.Combine(EnvironmentManager.Instance.CurrentDirectory, "SerializedDto.txt");
            var outputLines = new List<string>();

            var assembly = Assembly.Load("EM.DTO");
            foreach (Type type in assembly.GetTypes())
            {
                Debug.WriteLine(type.Name);
                if (!type.ContainsGenericParameters && type.Name.ToUpper().EndsWith("DTO"))
                {
                    var obj = Activator.CreateInstance(type);

                    var errorsProperty = type.GetProperty("Errors");
                    if (errorsProperty != null && errorsProperty.PropertyType.IsAssignableFrom(typeof(List<string>)))
                    {
                        errorsProperty.SetValue(obj, new List<string>());
                    }

                    try
                    {
                        string serialized = JsonConvert.SerializeObject(obj, jsonSerializerSettings);
                        outputLines.Add($"[{type.Name}]{Environment.NewLine}{serialized}{Environment.NewLine}");
                    }
                    catch (Exception ex)
                    {
                        outputLines.Add($"[{type.Name}]{Environment.NewLine}{ex}{Environment.NewLine}");
                    }
                }
            }

            File.WriteAllLines(outputFileName, outputLines);
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void SetSchemaPropertyInParallel()
        {
            Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_PENDO", "OFF");
            Parallel.For(1, 8, i =>
            {
                for (int j = 0; j < 8; ++j)
                {
                    //TestContext.WriteLine($"Before SetSchemaProperty; i = {i}; j = {j}");
                    Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_PENDO", "OFF");
                    //TestContext.WriteLine($"After SetSchemaProperty; i = {i}; j = {j}");
                }
            });
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void TestPortalInterfaceGrantDetails()
        {
            /*var p1 = new OracleParameter("InCompanyID", 153600);
            var p2 = new OracleParameter("InEquityholderID", 3737035);
            var p3 = new OracleParameter("InOpsCode", "grantdetails");
            var p4 = new OracleParameter("InNVPString", "grantid=7372258|awardtype=o");
            var p5 = new OracleParameter("OutCursor", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4, p5 };

            var sql = @"begin 
                            pkg_ems_portal_interface2.GetRequestedData(
                                InCompanyID => :InCompanyID,
                                InEquityholderID => :InEquityholderID,
                                InOpsCode => :InOpsCode,
                                InNVPString => :InNVPString,
                                OutCursor => :OutCursor);
                        end;";

            var result = Db.Database.Database.ExecuteSqlCommand(sql, parameters);*/

            using (OracleConnection objConn = new OracleConnection(Db.Database.Database.Connection.ConnectionString))
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = objConn;
                cmd.CommandText = "pkg_ems_portal_interface2.GetRequestedData";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("InCompanyID", OracleDbType.Int32).Value = 153600;
                cmd.Parameters.Add("InEquityholderID", OracleDbType.Int32).Value = 3737035;
                cmd.Parameters.Add("InOpsCode", OracleDbType.Varchar2).Value = "grantdetails";
                cmd.Parameters.Add("InNVPString", OracleDbType.Varchar2).Value = "grantid=7372258|awardtype=o";
                cmd.Parameters.Add("OutCursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataSet dataset = new DataSet();
                da.Fill(dataset);
                objConn.Close();
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void SetFtpPassword()
        {
            var company = ApiClient.GetCompany(CompanyId);

            company.FtpProfile.Password = "Password123@";
            company.FtpProfile.ExpirationDate = "8/18/2050 12:00:00 AM";
            ApiClient.UpdateCompany(company).CheckSuccess();

            company = ApiClient.GetCompany(CompanyId);
            company.Validate();
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void ExtractSamlResponses()
        {
            var sql = @"
                SELECT COMPANYNAME, LOGINID, POSTSAML FROM
                (
	                SELECT EMS_SSO_LOG.*,
	                ROW_NUMBER() OVER(PARTITION BY PROVIDER ORDER BY POSTDATE DESC) AS date_ranking
	                FROM EMS_SSO_LOG
	                WHERE POSTSUCCESS = 1 
	                AND POSTDATE > sysdate - 60
                ) sso_log_with_date_ranking
                JOIN BS__EMS_COMPANY
                ON BS__EMS_COMPANY.COMPANYID = sso_log_with_date_ranking.COMPANYID 
                WHERE date_ranking = 1
                ORDER BY PROVIDER, COMPANYNAME
            ";

            var table = new DataTable();
            using (var conn = new OracleConnection(Db.Database.Database.Connection.ConnectionString))
            {
                using (var adapter = new OracleDataAdapter(new OracleCommand(sql, conn)))
                {
                    adapter.Fill(table);
                }
            }

            foreach (var row in table.AsEnumerable())
            {
                var companyName = row.StringField("COMPANYNAME");
                var loginId = row.StringField("LOGINID");
                var saml = row.StringField("POSTSAML");

                var fileName = Regex.Replace(companyName, @"[^a-zA-Z]", "") + "-" + loginId + ".xml";
                var path = Path.Combine(EnvironmentManager.Instance.CurrentDirectory, fileName);
                File.WriteAllText(path, saml, Encoding.UTF8);
            }
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void TestSqlRequestLatency()
        {
            var warmup1 = Db.Database.Database.SqlQuery<DateTime>("select sysdate from dual").Single();
            var warmup2 = Db.Database.EMS_APP_DEPLOYMENTS.Single(x => x.KEYNAME == "CONTEXT").KEYVALUE;

            var watch = Stopwatch.StartNew();
            var str1 = Db.Database.EMS_APP_DEPLOYMENTS.Single(x => x.KEYNAME == "CONTEXT").KEYVALUE;
            TestContext.WriteLine(watch.ElapsedMilliseconds);

            watch = Stopwatch.StartNew();
            var str2 = Db.Database.Database.SqlQuery<string>("select keyvalue from EMS_APP_DEPLOYMENT where keyname = 'CONTEXT'").Single();
            TestContext.WriteLine(watch.ElapsedMilliseconds);

            watch = Stopwatch.StartNew();
            for (int i = 0; i < 10; ++i)
            {
                using (var conn = new OracleConnection(Db.Database.Database.Connection.ConnectionString))
                {
                    conn.Open();
                    using (var cmd =
                        new OracleCommand("select keyvalue from EMS_APP_DEPLOYMENT where keyname = 'CONTEXT'", conn))
                    {
                        var str = cmd.ExecuteScalar();
                    }
                }
            }
            TestContext.WriteLine(watch.ElapsedMilliseconds);
        }

        [Test]
        [Category(TestCategory.SelfTest)]
        public void PostRefreshPreparation()
        {
            // Enable the test users and change their passwords
            SetUserPassword();

            // Give Autom8 access to all the companies
            AssignRoles();

            // This is necessary to test login with pre-recorded SAML responses
            Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "SKIP_TOKEN_AND_TIMESTAMP_CHECK", "ON");

            // Without the FTP password, UpdateCompany will return Error 500
            SetFtpPassword();
        }
    }
}
