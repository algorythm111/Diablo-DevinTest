using EM.BusinessLogic.Securities.Enums;
using EM.DTO.Equityholders;
using EM.DTO.Securities;
using EM.Entities.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Settings
{
    [Priority(4)]
    [Category(TestCategory.ActiveBug)] // [ActiveBug("Bug 32189:UX - New Security Save And Exit does not return to Security list")]
    public class Security : BaseDiabloTest
    {
        bool CleanupLastSecurity { get; set; }
        public Dictionary<LookupCategory, List<string>> Options { get; set; }

        [SetUp]
        public void SetUp()
        {
            SecuritiesList.Load();
        }

        [TearDown]
        public void TearDown()
        {
            SecuritiesList.Load();
            if (CleanupLastSecurity)
            {
                // (!) All test securities, created in this suite have names, started from "DBA ", so they deleted here
                var ids = ApiClient.GetSecuritiesList()
                    .Where(s => s.SecurityName.StartsWith("DBA ")).Select(s => s.Id);
                foreach (var id in ids)
                {
                    ApiClient.DeleteSecurity(id);
                }
            }
        }

        //[Trait("Category", "BVT")] // Uses DataBase access, can't run on production
        [Test]
        // Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)"
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void CreateCommonStockSecurityTest_TC18479_TC18086()
        {
            CleanupLastSecurity = true;
            CreateSecurity(SecurityType.CommonStock);
        }

        [Test]
        // Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S009_UpdateCommonStockSecurityTest_TC18480()
        {
            CleanupLastSecurity = true;
            UpdateSecurity(SecurityType.CommonStock);
        }

        [Test]
        // Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)
        // [ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S010_CreateConvertibleDebtSecurityTest_TC18481()
        {
            CleanupLastSecurity = true;
            CreateSecurity(SecurityType.ConvertibleDebt);
        }

        [Test]
        //[Fact(Skip = "Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)")]
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S011_UpdateConvertibleDebtSecurityTest_TC18482()
        {
            CleanupLastSecurity = true;
            UpdateSecurity(SecurityType.ConvertibleDebt);
        }

        [Test]
        //[Fact(Skip = "Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)")]
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S012_CreatePreferredStockConvertibleSecurityTest_TC18483()
        {
            CleanupLastSecurity = true;
            CreateSecurity(SecurityType.PreferredStockConvertible);
        }

        [Test]
        //[Fact(Skip = "Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)")]
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S013_UpdatePreferredStockConvertibleSecurityTest_TC18484()
        {
            CleanupLastSecurity = true;
            UpdateSecurity(SecurityType.PreferredStockConvertible);
        }

        [Test]
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        //[Fact(Skip = "Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)")]
        public void S014_CreatePreferredStockNonConvertibleSecurityTest_TC18485()
        {
            CleanupLastSecurity = true;
            CreateSecurity(SecurityType.PreferredStockNonConvertible);
        }

        [Test]
        //[Fact(Skip = "Bug 25774 : UX - Changes to Security alters the Date Created Field to Current Date (1 test)")]
        //[ActiveBug("Bug 30994:UX - error saving security after adding a blackout period")]
        public void S015_UpdatePreferredStockNonConvertibleSecurityTest_TC18486()
        {
            CleanupLastSecurity = true;
            UpdateSecurity(SecurityType.PreferredStockNonConvertible);
        }

        [Test]
        [Priority(2)]
        public void ChangeSecurity_TC18085()
        {
            if (Options == null || Options.Count == 0)
                Options = GetLookupData();
            var factory = new SecurityDTOFactory();
            var dto = factory.CreateSecurityData(SecurityType.CommonStock, Options);
            NewSecurity.Load().EnterData(dto);
            NewSecurity.Load();
            NewSecurity.EnterOriginalPrice("0.01");
            CleanupLastSecurity = true;
            SecurityDetailsActions.SaveNew();

            NewSecurity.Load();
            NewSecurity.EnterSeriesClass("C");
            NewSecurity.EnterTickerSymbol(PublicSecurityCode.Intel.TickerSymbol);
            NewSecurity.EnterIsin(PublicSecurityCode.Intel.ISIN);
            NewSecurity.SelectStockExchange(StockExchange.NASDAQ);
            NewSecurity.EnterSecurityName("DBA Common");
            NewSecurity.EnterNextCertificateNumber("9001");
            NewSecurity.EnterDateCreated("04/01/2012");
            NewSecurity.EnterClientSecurityId("DBA1");
            NewSecurity.EnterCertificatePrefix("C");
            SecurityDetailsActions.SaveAndExit();
        }

        bool CheckForValidation()
        {
            Driver.WaitForDiabloSpinner();
            new Alert(Driver, output).Load().Close();
            return ErrorsOnPage().ToList().Count > 0;
        }

        void CreateSecurity(SecurityType securityType)
        {
            if (Options == null || Options.Count == 0)
                Options = GetLookupData();
            NewSecurity.Load();
            var dto = GenerateData(securityType);
            SecurityDetailsActions.SaveNew();
            Asserts(dto);
        }

        void UpdateSecurity(SecurityType securityType)
        {
            if (Options == null || Options.Count == 0)
                Options = GetLookupData();

            NewSecurity.Load();
            var dto = GenerateData(securityType);
            var list = SecurityDetailsActions.SaveAndExit();
            var securityName = dto.SecurityType == SecurityType.ConvertibleDebt.GetDescription() ? dto.SecurityName : dto.DisplaySecurityName;
            list.Open(securityName);
            dto = UpdateData(securityType);
            SecurityDetailsActions.SaveAndExit();
            Asserts(dto);
        }

        SecurityDTO GenerateData(SecurityType securityType)
        {
            var dto = new SecurityDTOFactory().CreateSecurityData(securityType, Options);

            NewSecurity.EnterData(dto);

            var Prices = SecurityDetailsTabBar.OpenPrices();
            Prices.MappingData(dto);

            var AuthorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            AuthorizedShares.EnterData(dto);

            var Splits = SecurityDetailsTabBar.OpenSplits();
            var splitsDetails = Splits.ClickRequestNew();
            SplitsDataProcessor.GenerateData(dto, splitsDetails);

            var BlackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
            BlackoutPeriods.EnterData(dto);

            return dto;
        }

        SecurityDTO UpdateData(SecurityType securityType)
        {
            var factory = new SecurityDTOFactory();
            var dto = factory.CreateSecurityData(securityType, Options, SecurityDTOFactory.SecurityAutomatedTestingOperation.Update);
            NewSecurity.EnterData(dto, true);
            var Prices = SecurityDetailsTabBar.OpenPrices();
            Prices.MappingData(dto);
            var AuthorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            AuthorizedShares.UpdateData(dto);
            var Splits = SecurityDetailsTabBar.OpenSplits();
            if (Splits.Items.Count != 0)
            {
                var splitEditModal = Splits.Items.Last().ClickEdit();
                SplitsDataProcessor.UpdateData(dto, splitEditModal);
            }
            var BlackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
            BlackoutPeriods.UpdateData(dto);
            return dto;
        }

        void Asserts(SecurityDTO dto)
        {
            SecuritiesList.Load();
            var filter = dto.SecurityType == SecurityType.ConvertibleDebt.GetDescription() ? dto.SecurityName : dto.DisplaySecurityName;
            SecuritiesList.Grid.FilterBy("SECURITY NAME", filter);
            SecuritiesList.Grid.ClickRow(SecuritiesList.Grid.Count - 1);
            Driver.WaitForDiabloSpinner();

            if (dto.SecurityName != null)
                Assert.AreEqual(dto.SecurityName, NewSecurity.SecurityName);

            if (dto.DateCreated != null)
                Assert.AreEqual(dto.DateCreated, NewSecurity.DateCreatedAsDateTime);

            if (dto.OriginalPrice != null)
                Assert.AreEqual(dto.OriginalPrice, NewSecurity.OriginalPriceAsDecimal);

            var validator = new SecurityPricesValidator(dto).Validate(SecurityDetailsTabBar.OpenPrices());
            Assert.True(validator.IsValid, string.Join("; ", validator.Errors));

            validator = new AuthorizedSharesSaveValidator(dto).Validate(SecurityDetailsTabBar.OpenAuthorizedShares());
            Assert.True(validator.IsValid, string.Join("; ", validator.Errors));

            validator = new SplitsTabValidator(dto).Validate(SecurityDetailsTabBar.OpenSplits());
            Assert.True(validator.IsValid, string.Join("; ", validator.Errors));
            var Blackouts = SecurityDetailsTabBar.OpenBlackoutPeriods();
            Assert.True(Blackouts.AssertsOnSave(dto).Count == 0);
        }

        bool ValidationTest(bool exit)
        {
            var factory = new SecurityDTOFactory();
            var dto = factory.CreateSecurityData(SecurityType.CommonStock, Options);
            SaveValidator(exit);
            Assert.True(CheckForValidation());
            NewSecurity.SelectSecurityType(SecurityTypes.PreferredStockConvertible);
            SaveValidator(exit);
            Assert.True(CheckForValidation());
            NewSecurity.SelectSecurityType(SecurityTypes.PreferredStockNonconvertible);
            SaveValidator(exit);
            Assert.True(CheckForValidation());
            NewSecurity.SelectSecurityType(SecurityTypes.ConvertibleDebt);
            SaveValidator(exit);
            Assert.True(CheckForValidation());
            NewSecurity.EnterData(dto);
            var Prices = SecurityDetailsTabBar.OpenPrices();
            Prices.ClickAddNew();
            Assert.True(CheckForValidation());
            Prices.MappingData(dto);
            var AuthShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            AuthShares.AddNew();
            Assert.True(CheckForValidation());
            AuthShares.EnterData(dto);
            var Splits = SecurityDetailsTabBar.OpenSplits();
            var splitDetails = Splits.ClickRequestNew();
            splitDetails.SaveAndCloseExpectingError();
            Assert.True(CheckForValidation());
            var SplitsL = splitDetails.Cancel();
            Driver.WaitForDiabloSpinner();
            var splitsDetails = Splits.ClickRequestNew();
            SplitsDataProcessor.GenerateData(dto, splitsDetails);
            var BlackoutPeriodsL = SecurityDetailsTabBar.OpenBlackoutPeriods();
            BlackoutPeriodsL.AddNew();
            Assert.True(CheckForValidation());

            var blackoutPeriod = Enumerable.FirstOrDefault(dto.BlackoutPeriods);
            if (blackoutPeriod != null)
            {
                blackoutPeriod.BlackoutStart = new DateTime(2016, 1, 1);
                blackoutPeriod.BlackoutEnd = new DateTime(2016, 1, 1);
                BlackoutPeriodsL.GenerateDataForValidation(dto);
                BlackoutPeriodsL.AddNew();
            }
            return true;
        }

        void SaveValidator(bool exit)
        {
            if (exit)
                SecurityDetailsActions.SaveAndExitExpectingError();
            else
                SecurityDetailsActions.SaveExpectingError();
        }

        void CleanupLastRowFromListPageSecurity()
        {
            SecuritiesList.Grid.FilterBy("SECURITY NAME", "DBA ");
            Driver.WaitForDiabloSpinner();
            SecuritiesList.Grid.SelectAllWhere("SECURITY NAME", "DBA Common");
            var dialog = SecuritiesListActions.DeleteSelected();
            dialog.Ok();
        }

        Dictionary<LookupCategory, List<string>> GetLookupData()
        {
            LookupCategory[] categories = { LookupCategory.Department, LookupCategory.Section, LookupCategory.Branch, LookupCategory.JobTitle, LookupCategory.ExperienceGroup };
            var options = new Dictionary<LookupCategory, List<string>>();
            foreach (LookupCategory category in categories)
            {
                var values = ApiClient.GetLookupCategory((int)category).LookupValues.Select(v => v.Value).ToList();
                options.Add(category, values);
            }
            return options;
        }

        public ICollection<IWebElement> ErrorsOnPage()
        {
            return Driver.FindElements(By.XPath("//label[@class='form-label label-invalid']"));
        }
    }

    [Obsolete("Use SecurityFactory")]
    public class SecurityDTOFactory
    {
        public enum SecurityAutomatedTestingOperation
        {
            Add,
            Update
        }

        public SecurityDTO CreateSecurityData(SecurityType securityType, Dictionary<LookupCategory, List<string>> options, SecurityAutomatedTestingOperation operation = SecurityAutomatedTestingOperation.Add)
        {
            var sec = new SecurityDTO();
            switch (securityType)
            {
                case SecurityType.CommonStock:
                    sec.SecurityType = SecurityType.CommonStock.GetDescription();
                    sec.SecurityName = "DBA Common";
                    break;
                case SecurityType.ConvertibleDebt:
                    sec.SecurityType = SecurityType.ConvertibleDebt.GetDescription();
                    sec.SecurityName = "DBA Debtit";
                    break;
                case SecurityType.PreferredStockConvertible:
                    sec.SecurityType = SecurityType.PreferredStockConvertible.GetDescription();
                    sec.SecurityName = "DBA Pref C";
                    break;
                case SecurityType.PreferredStockNonConvertible:
                    sec.SecurityType = SecurityType.PreferredStockNonConvertible.GetDescription();
                    sec.SecurityName = "DBA Pref NC";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(securityType), securityType, null);
            }

            switch (operation)
            {
                case SecurityAutomatedTestingOperation.Add:
                    sec.Series = "A";
                    sec.TickerSymbol = PublicSecurityCode.AdvantageOilAndGas.TickerSymbol;
                    sec.ISIN = PublicSecurityCode.AdvantageOilAndGas.ISIN;
                    sec.StockExchange = new StockExchangeDTO { ExchangeId = "XNYS", Name = "New York Stock Exchange" };
                    sec.NextCertificateNumber = 2000;
                    sec.DateCreated = new DateTime(2016, 01, 01);
                    sec.ClientSecurityId = "ClientId001";
                    sec.OriginalPrice = 110;
                    sec.CertificatePrefix = "P0001";
                    sec.ConversionPrice = 10;
                    sec.CurrentAuthorizedShares = 5000;
                    sec.ConversionSecurityId = TestData.SecurityId.OptionShares;
                    sec.TreasuryShares = 200;
                    sec.ConversionShares = sec.OriginalPrice / sec.ConversionPrice;
                    sec.TotalOutstandingShares = 4000;
                    sec.AdditionalConversionCostPerShare = 5;
                    sec.VotingRights = true;
                    sec.ParValue = 130;
                    sec.CurrentDividendRate = 1.25m;
                    sec.PrinicipalSum = 500000;
                    sec.CurrentDividendAmount = 150;
                    sec.InterestRate = 2.5m;
                    sec.TermMonths = 24;
                    sec.IncludeInBrokerInterface = true;
                    sec.GeneratedStockCertLink = true;
                    sec.GeneralBasis = "C";

                    sec.MarketPrices = new List<MarketPriceDTO>
                    {
                        new MarketPriceDTO
                        {
                            PriceDate = new DateTime(2016, 1, 1),
                            HighPrice = 50,
                            LowPrice = 41,
                            ClosePrice = 48,
                            SpecialPrice = 45.75m
                        }
                    };

                    sec.AuthorizedShares = new List<AuthorizedSharesDTO>
                    {
                        new AuthorizedSharesDTO
                        {
                            AuthorizationDate = new DateTime(2016, 01, 01),
                            Shares = 10000,
                            Comment = "Test Comment for Automation Testing"
                        }
                    };

                    sec.StockSplits = new List<StockSplitDTO>
                    {
                        new StockSplitDTO
                        {
                            SplitRecordDate = new DateTime(2016, 01, 01),
                            ConversionFactorPostSplit = 2,
                            ConversionFactorPreSplit = 1,
                            FractionalShareRounding = "Up",
                            StockPriceRounding = "Up",
                            PriceRoundingPrecision = 6,
                            DeclarationDate = new DateTime(2016, 1, 15),
                            PayableDate = new DateTime(2016, 1, 15),
                            ExDate = new DateTime(2016, 1, 15),
                        }
                    };

                    var partipantGroups = new List<ParticipantGroupDTO>();
                    options.ForEach(a => a.Value.ForEach(b =>
                    {
                        partipantGroups.Add(new ParticipantGroupDTO { LookUpId = (int)a.Key, GroupName = b });
                    }));

                    sec.BlackoutPeriods = new List<BlackoutPeriodDTO>
                    {
                        new BlackoutPeriodDTO
                        {
                            Name = "Blackout Period 001",
                            BlackoutStart = new DateTime(2016, 1, 10),
                            BlackoutEnd = new DateTime(2016, 1, 15),
                            IgnoreTerminationNonSection16Insiders = false,
                            BlackoutAssignment = new BlackoutAssignmentDTO {Insiders = true, Section16Insiders = true},
                            ParticipantGroups = partipantGroups,
                            BlackoutMethods = new List<string> {"Sell All", "Sell Remaining"}
                        }
                    };

                    break;
                case SecurityAutomatedTestingOperation.Update:
                    sec.Series = "B";
                    sec.TickerSymbol = PublicSecurityCode.SiriusXMRadio.TickerSymbol;
                    sec.ISIN = PublicSecurityCode.SiriusXMRadio.ISIN;
                    sec.StockExchange = sec.StockExchange = new StockExchangeDTO { ExchangeId = "XNAS", Name = "NASDAQ" };
                    sec.NextCertificateNumber = 2500;
                    sec.DateCreated = new DateTime(2016, 01, 01);
                    sec.ClientSecurityId = "ClientId001";
                    sec.OriginalPrice = 110;
                    sec.CertificatePrefix = "U1111";
                    sec.ConversionPrice = 15;
                    sec.CurrentAuthorizedShares = 5000;
                    sec.ConversionSecurityId = 67504;
                    sec.TreasuryShares = 200;
                    sec.ConversionShares = sec.OriginalPrice / sec.ConversionPrice;
                    sec.TotalOutstandingShares = 4000;
                    sec.AdditionalConversionCostPerShare = 10;
                    sec.VotingRights = false;
                    sec.ParValue = 135;
                    sec.CurrentDividendRate = 1.3m;
                    sec.PrinicipalSum = 500500;
                    sec.CurrentDividendAmount = 140;
                    sec.InterestRate = 2.125m;
                    sec.TermMonths = 36;
                    sec.IncludeInBrokerInterface = false;
                    sec.GeneratedStockCertLink = false;
                    sec.GeneralBasis = "A";

                    sec.MarketPrices = new List<MarketPriceDTO> { new MarketPriceDTO { PriceDate = new DateTime(2016, 1, 1), HighPrice = 55, LowPrice = 42, ClosePrice = 46, SpecialPrice = 43.125m } };

                    sec.AuthorizedShares = new List<AuthorizedSharesDTO> { new AuthorizedSharesDTO { AuthorizationDate = new DateTime(2016, 01, 01), Shares = 10500, Comment = "Updated - Test Comment for Automation Testing" } };

                    sec.StockSplits = new List<StockSplitDTO>
                    {
                        new StockSplitDTO
                        {
                            SplitRecordDate = new DateTime(2016, 01, 01),
                            ConversionFactorPostSplit = 3,
                            ConversionFactorPreSplit = 1,
                            FractionalShareRounding = "Down",
                            StockPriceRounding = "Down",
                            PriceRoundingPrecision = 5,
                            DeclarationDate = new DateTime(2016, 1, 15),
                            PayableDate = new DateTime(2016, 1, 20),
                            ExDate = new DateTime(2016, 1, 25),
                        }
                    };

                    partipantGroups = new List<ParticipantGroupDTO>();
                    options.ForEach(a => a.Value.ForEach(b =>
                    {
                        partipantGroups.Add(new ParticipantGroupDTO { LookUpId = (int)a.Key, GroupName = b });
                    }));

                    var firstDepartment = partipantGroups.FirstOrDefault(a => a.LookUpId == (int)LookupCategory.Department);
                    var departments = new ParticipantGroupDTO
                    {
                        LookUpId = (int)LookupCategory.Department,
                        GroupName = firstDepartment?.GroupName
                    };

                    var firstTitle = partipantGroups.FirstOrDefault(a => a.LookUpId == (int)LookupCategory.JobTitle);
                    var jobTitles = new ParticipantGroupDTO
                    {
                        LookUpId = (int)LookupCategory.JobTitle,
                        GroupName = firstTitle?.GroupName
                    };

                    var firstBranch = partipantGroups.FirstOrDefault(a => a.LookUpId == (int)LookupCategory.Branch);
                    var branches = new ParticipantGroupDTO
                    {
                        LookUpId = (int)LookupCategory.Branch,
                        GroupName = firstBranch?.GroupName
                    };

                    var firstSection = partipantGroups.FirstOrDefault(a => a.LookUpId == (int)LookupCategory.Section);
                    var sections = new ParticipantGroupDTO
                    {
                        LookUpId = (int)LookupCategory.Section,
                        GroupName = firstSection?.GroupName
                    };

                    var firstExperienceGroups = partipantGroups.FirstOrDefault(a => a.LookUpId == (int)LookupCategory.ExperienceGroup);
                    var experienceGroups = new ParticipantGroupDTO
                    {
                        LookUpId = (int)LookupCategory.ExperienceGroup,
                        GroupName = firstExperienceGroups?.GroupName
                    };

                    var updatePartipantGroups = new List<ParticipantGroupDTO>();
                    updatePartipantGroups.AddRange(new[] { departments, jobTitles, branches, sections, experienceGroups });

                    sec.BlackoutPeriods = new List<BlackoutPeriodDTO>
                    {
                        new BlackoutPeriodDTO
                        {
                            Name = "Updated - Blackout Period 001",
                            BlackoutStart = new DateTime(2016, 1, 12),
                            BlackoutEnd = new DateTime(2016, 1, 23),
                            IgnoreTerminationNonSection16Insiders = true,
                            BlackoutAssignment = new BlackoutAssignmentDTO {Insiders = false, Section16Insiders = true, Directors = true, NamedExecutives = true},
                            ParticipantGroups = updatePartipantGroups,
                            BlackoutMethods = new List<string> {"Sell All", "Sell To Cover", "Cash"}
                        }
                    };

                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
            }
            return sec;
        }
    }
}
