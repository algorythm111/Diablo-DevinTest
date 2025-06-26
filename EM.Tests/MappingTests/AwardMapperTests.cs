using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Awards;
using EM.Entities.Helpers;
using EM.Tests.Fixtures;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class AwardMapperTests 
    {
        public AwardMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void AwardInheritenceMappingTest()
        {
            var iso = new ISO();
            iso.AwardNumber = "somenum";
            iso.TaxAsNQSO = true;
            iso.GrantDate = DateTime.Now;

            var option = Mapper.Map<ISODTO>(iso);

            var isodto = Mapper.Map<ISO>(option);

            Assert.Equal(iso.AwardNumber, isodto.AwardNumber);
            Assert.Equal(iso.TaxAsNQSO, isodto.TaxAsNQSO);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleToDTOMappingTest()
        {
            var schedule = new VestingSchedule
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = false,
                IsPerformanceStockOptionsLocked = false,
                GrantType = VestGrantType.StockOptions,
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegment
                {
                    SegmentNumber = 1,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegment
                {
                    SegmentNumber = 2,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = false
                },
            });

            var dto = Mapper.Map<VestingScheduleDTO>(schedule);
            Assert.Equal(schedule.Id, dto.Id);
            Assert.Equal(schedule.VestingStart, dto.VestingStart);
            Assert.Equal(schedule.Shares, dto.Shares);
            Assert.Equal(250, dto.Shares);
            Assert.Equal(schedule.IsOriginal, dto.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, dto.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, dto.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, dto.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, dto.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.LockAll, dto.LockAll);
            Assert.False(dto.LockAll);
            Assert.Equal(schedule.GrantType.GetDescription(), dto.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleToDTOMappingLockAllIsTrueBecauseAwardIsLockedTest()
        {
            var schedule = new VestingSchedule
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = true,
                IsPerformanceStockOptionsLocked = false,
                GrantType = VestGrantType.StockOptions,
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegment
                {
                    SegmentNumber = 1,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegment
                {
                    SegmentNumber = 2,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = false
                },
            });

            var dto = Mapper.Map<VestingScheduleDTO>(schedule);
            Assert.Equal(schedule.Id, dto.Id);
            Assert.Equal(schedule.VestingStart, dto.VestingStart);
            Assert.Equal(schedule.Shares, dto.Shares);
            Assert.Equal(250, dto.Shares);
            Assert.Equal(schedule.IsOriginal, dto.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, dto.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, dto.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, dto.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, dto.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.LockAll, dto.LockAll);
            Assert.True(dto.LockAll);
            Assert.Equal(schedule.GrantType.GetDescription(), dto.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleToDTOMappingLockAllIsTrueBecauseAllProcessIsTrueTest()
        {
            var schedule = new VestingSchedule
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = false,
                IsPerformanceStockOptionsLocked = false,
                GrantType = VestGrantType.StockOptions,
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegment
                {
                    SegmentNumber = 1,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegment
                {
                    SegmentNumber = 2,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
            });

            var dto = Mapper.Map<VestingScheduleDTO>(schedule);
            Assert.Equal(schedule.Id, dto.Id);
            Assert.Equal(schedule.VestingStart, dto.VestingStart);
            Assert.Equal(schedule.Shares, dto.Shares);
            Assert.Equal(250, dto.Shares);
            Assert.Equal(schedule.IsOriginal, dto.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, dto.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, dto.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, dto.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, dto.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.LockAll, dto.LockAll);
            Assert.True(dto.LockAll);
            Assert.Equal(schedule.GrantType.GetDescription(), dto.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleFromDTOMappingTest()
        {
            var schedule = new VestingScheduleDTO
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = false,
                IsPerformanceStockOptionsLocked = false,
                GrantType = "StockOptions",
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 1,
                    VestFrequency = "Once at End",
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 2,
                    VestFrequency = "Once at End",
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = false
                },
            });

            var bo = Mapper.Map<VestingSchedule>(schedule);
            Assert.Equal(schedule.Id, bo.Id);
            Assert.Equal(schedule.VestingStart, bo.VestingStart);
            Assert.Equal(schedule.VestingSegments.Sum(a=>a.Shares), bo.Shares);
            Assert.Equal(250, bo.Shares);
            Assert.Equal(schedule.IsOriginal, bo.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, bo.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, bo.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, bo.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, bo.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.LockAll, bo.LockAll);
            Assert.False(bo.LockAll);
            Assert.Equal(VestGrantType.StockOptions, bo.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleAndVestingSegmentFromDTOMappingTest()
        {
            var schedule = new VestingScheduleDTO
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = false,
                IsPerformanceStockOptionsLocked = false,
                GrantType = "StockOptions",
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 1,
                    VestFrequency = "Once at End",
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true,
                    RetirementEligibleShares = 20,
                },
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 2,
                    VestFrequency = "Once at End",
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = false,
                    RetirementEligibleShares = 0,
                },
            });

            var bo = Mapper.Map<VestingSchedule>(schedule);
            Assert.Equal(schedule.Id, bo.Id);
            Assert.Equal(schedule.VestingStart, bo.VestingStart);
            Assert.Equal(schedule.VestingSegments.Sum(a => a.Shares), bo.Shares);
            Assert.Equal(250, bo.Shares);
            Assert.Equal(schedule.IsOriginal, bo.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, bo.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, bo.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, bo.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, bo.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.LockAll, bo.LockAll);
            Assert.False(bo.LockAll);
            Assert.Equal(VestGrantType.StockOptions, bo.GrantType);
            Assert.Equal(schedule.VestingSegments.Count, bo.VestingSegments.Count);
            Assert.Equal(schedule.VestingSegments.First().RetirementEligibleShares, bo.VestingSegments.First().RetirementEligibleShares);
            Assert.Equal(schedule.VestingSegments.Last().RetirementEligibleShares, bo.VestingSegments.Last().RetirementEligibleShares);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleFromDTOMappingLockAllIsTrueBecauseAwardIsLockedTest()
        {
            var schedule = new VestingScheduleDTO
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = true,
                IsPerformanceStockOptionsLocked = false,
                GrantType = "StockOptions",
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 1,
                    VestFrequency = "Once at End",
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 2,
                    VestFrequency = "Once at End",
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = false
                },
            });

            var bo = Mapper.Map<VestingSchedule>(schedule);
            Assert.Equal(schedule.Id, bo.Id);
            Assert.Equal(schedule.VestingStart, bo.VestingStart);
            Assert.Equal(schedule.VestingSegments.Sum(a=>a.Shares), bo.Shares);
            Assert.Equal(250, bo.Shares);
            Assert.Equal(schedule.IsOriginal, bo.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, bo.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, bo.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, bo.IsAwardLocked);
            Assert.True(bo.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, bo.IsPerformanceStockOptionsLocked);
            Assert.True(bo.LockAll);
            Assert.Equal(VestGrantType.StockOptions, bo.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingScheduleFromDTOMappingLockAllIsTrueBecauseAllProcessIsTrueTest()
        {
            var schedule = new VestingScheduleDTO
            {
                Id = 1,
                VestingStart = DateTime.Now.Date,
                IsOriginal = true,
                IsGAAPModified = false,
                IsISONonComplicance = false,
                IsAwardLocked = false,
                IsPerformanceStockOptionsLocked = false,
                GrantType = "PerformanceRestrictedAwards",
            };

            schedule.VestingSegments.AddRange(new[]
            {
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 1,
                    VestFrequency = "Once at End",
                    Shares = 100,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
                new VestingScheduleSegmentDTO
                {
                    SegmentNumber = 2,
                    VestFrequency = "Once at End",
                    Shares = 150,
                    VestDate = DateTime.Now,
                    DatePerformanceFactorApplied = null,
                    Processed = true
                },
            });

            var bo = Mapper.Map<VestingSchedule>(schedule);
            Assert.Equal(schedule.Id, bo.Id);
            Assert.Equal(schedule.VestingStart, bo.VestingStart);
            Assert.Equal(schedule.VestingSegments.Sum(a=>a.Shares), bo.Shares);
            Assert.Equal(250, bo.Shares);
            Assert.Equal(schedule.IsOriginal, bo.IsOriginal);
            Assert.Equal(schedule.IsGAAPModified, bo.IsGAAPModified);
            Assert.Equal(schedule.IsISONonComplicance, bo.IsISONonComplicance);
            Assert.Equal(schedule.IsAwardLocked, bo.IsAwardLocked);
            Assert.Equal(schedule.IsPerformanceStockOptionsLocked, bo.IsPerformanceStockOptionsLocked);
            Assert.Equal(schedule.VestingSegments.Count == schedule.VestingSegments.Count(a=>a.Processed), bo.LockAll);
            Assert.True(bo.LockAll);
            Assert.Equal(VestGrantType.PerformanceRestrictedAwards, bo.GrantType);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingSegmentToDTOMappingTest()
        {
            var segment = new VestingScheduleSegment
            {
                SegmentNumber = 1,
                VestFrequency = VestFrequency.OnceAtEnd,
                Shares = 100,
                VestDate = DateTime.Now,
                DatePerformanceFactorApplied = null,
                Processed = false
            };


            var dto = Mapper.Map<VestingScheduleSegmentDTO>(segment);

            Assert.Equal(segment.SegmentNumber, dto.SegmentNumber);
            Assert.Equal(segment.Shares, dto.Shares);
            Assert.Equal(segment.VestFrequency.GetDescription(), dto.VestFrequency);
            Assert.Null(dto.DatePerformanceFactorApplied);
            Assert.False(dto.Processed);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingSegmentFromDTOMappingTest()
        {
            var scheduleSegmentDTO = new VestingScheduleSegmentDTO
            {
                SegmentNumber = 1,
                VestFrequency = "Once at End",
                Shares = 100,
                VestDate = DateTime.Now,
                DatePerformanceFactorApplied = null,
                Processed = true
            };


            var bo = Mapper.Map<VestingScheduleSegment>(scheduleSegmentDTO);

            Assert.Equal(scheduleSegmentDTO.SegmentNumber, bo.SegmentNumber);
            Assert.Equal(scheduleSegmentDTO.Shares, bo.Shares);
            Assert.Equal(VestFrequency.OnceAtEnd, bo.VestFrequency);
            Assert.Equal(scheduleSegmentDTO.VestDate, bo.VestDate);
            Assert.Null(bo.DatePerformanceFactorApplied);
            Assert.True(bo.Processed);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingTemplateSegmentDTOMapping()
        {

            var bo = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnitType = CommonDateType.Days,
                PeriodicUnits = 12,
                VestFrequency = VestFrequency.OnceAtEnd,
                VestingPercent = 100
            };

            var dto = Mapper.Map<VestingTemplateSegmentDTO>(bo);
            Assert.NotNull(dto);
            Assert.Equal(bo.SegmentNumber, dto.SegmentNumber);
            Assert.Equal("days", dto.PeriodicUnitType);
            Assert.Equal(bo.PeriodicUnits, dto.PeriodicUnits);
            Assert.Equal("Once at End", dto.VestFrequency);
            Assert.Equal(bo.VestingPercent, dto.VestingPercent);

            bo = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnitType = CommonDateType.Months,
                PeriodicUnits = 12,
                VestFrequency = VestFrequency.Periodically,
                VestingPercent = 100
            };

            dto = Mapper.Map<VestingTemplateSegmentDTO>(bo);
            Assert.NotNull(dto);
            Assert.Equal(bo.SegmentNumber, dto.SegmentNumber);
            Assert.Equal("months", dto.PeriodicUnitType);
            Assert.Equal(bo.PeriodicUnits, dto.PeriodicUnits);
            Assert.Equal("Periodically", dto.VestFrequency);
            Assert.Equal(bo.VestingPercent, dto.VestingPercent);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void VestingTemplateSegmenFromDTOMapping()
        {

            var dto = new VestingTemplateSegmentDTO
            {
                SegmentNumber = 1,
                PeriodicUnitType = "Days",
                PeriodicUnits = 12,
                VestFrequency = "Once at End",
                VestingPercent = 100
            };

            var bo = Mapper.Map<VestingTemplateSegment>(dto);

            Assert.NotNull(bo);
            Assert.Equal(dto.SegmentNumber, bo.SegmentNumber);
            Assert.Equal(CommonDateType.Days, bo.PeriodicUnitType);
            Assert.Equal(bo.PeriodicUnits, bo.PeriodicUnits);
            Assert.Equal(VestFrequency.OnceAtEnd, bo.VestFrequency);
            Assert.Equal(bo.VestingPercent, bo.VestingPercent);


            dto = new VestingTemplateSegmentDTO
            {
                SegmentNumber = 1,
                PeriodicUnitType = "Quarters",
                PeriodicUnits = 12,
                VestFrequency = "Periodically",
                VestingPercent = 100
            };

            bo = Mapper.Map<VestingTemplateSegment>(dto);

            Assert.NotNull(bo);
            Assert.Equal(dto.SegmentNumber, bo.SegmentNumber);
            Assert.Equal(CommonDateType.Quarters, bo.PeriodicUnitType);
            Assert.Equal(bo.PeriodicUnits, bo.PeriodicUnits);
            Assert.Equal(VestFrequency.Periodically, bo.VestFrequency);
            Assert.Equal(bo.VestingPercent, bo.VestingPercent);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void AwardProcessingDefaultsToMappingTest()
        {
            var bo = new AwardProcessingDefault()
            {
                TaxEvent = TransactionType.FullRSTax,
                TaxPaymentMethod = AwardPaymentMethod.Loan,
                ElectionMethod = ElectionMethod.HoldAll,
                ShareElection = ShareElectionMethod.HoldAll
            };

            var dto = Mapper.Map<AwardProcessingDefaultDTO>(bo);

            Assert.NotNull(dto);
            Assert.Equal("Normal Vesting w/ Release", dto.TaxEvent);
            Assert.Equal("Hold All", dto.ElectionMethod);
            Assert.Equal("Loan", dto.TaxPaymentMethod);
            Assert.Equal("Hold All", dto.ShareElection);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void AwardProcessingDefaultsFromMappingTest()
        {
            var dto = new AwardProcessingDefaultDTO()
            {
                TaxEvent = "Normal Vesting w/ Release",
                ElectionMethod = "Hold All",
                TaxPaymentMethod = "Loan",
                ShareElection = "Hold All"
            };

            var bo = Mapper.Map<AwardProcessingDefault>(dto);

            Assert.NotNull(dto);
            Assert.Equal(TransactionType.FullRSTax, bo.TaxEvent);
            Assert.Equal(ElectionMethod.HoldAll, bo.ElectionMethod);
            Assert.Equal(AwardPaymentMethod.Loan, bo.TaxPaymentMethod);
            Assert.Equal(ShareElectionMethod.HoldAll, bo.ShareElection);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PIUToMappingTest()
        {
            var bo = new PIU
            {
                GrantPrice = 0.1M,
                PiuDistributionMethod = PiuDistributionMethod.Cash
            };

            var dto = Mapper.Map<PIUDTO>(bo);
            Assert.Equal("PIU", dto.AwardType);
            Assert.Equal(bo.GrantPrice, dto.GrantPrice);
            Assert.Equal("Time Based", dto.PiuVestingType);
            Assert.Equal("Cash", dto.PiuDistributionMethod);

            bo.PiuDistributionMethod = PiuDistributionMethod.Stock;
            dto = Mapper.Map<PIUDTO>(bo);
            Assert.Equal("Stock", dto.PiuDistributionMethod);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PIUFromMappingTest()
        {
            var basePiu = new PIU();
            var dto = Mapper.Map<PIUDTO>(basePiu);

            dto.GrantPrice = 0.1M;
            dto.PiuVestingType = "Time Based";
            dto.PiuDistributionMethod = "Cash";

            var bo = Mapper.Map<PIU>(dto);
            Assert.Equal(AwardType.PIU, bo.AwardType);
            Assert.Equal(dto.GrantPrice, bo.GrantPrice);
            Assert.Equal(PiuVestingType.TimeBased, bo.PiuVestingType);
            Assert.Equal(PiuDistributionMethod.Cash, bo.PiuDistributionMethod);

            dto.PiuDistributionMethod = "Stock";
            bo = Mapper.Map<PIU>(dto);
            Assert.Equal(PiuDistributionMethod.Stock, bo.PiuDistributionMethod);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PerformancePIUToMappingTest()
        {
            var bo = new PPIU()
            {
                GrantPrice = 0.1M,
                PiuDistributionMethod = PiuDistributionMethod.Cash
            };

            var dto = Mapper.Map<PPIUDTO>(bo);
            Assert.Equal("PIU", dto.AwardType);
            Assert.Equal(bo.GrantPrice, dto.GrantPrice);
            Assert.Equal("Performance Based", dto.PiuVestingType);
            Assert.Equal("Cash", dto.PiuDistributionMethod);

            bo.PiuDistributionMethod = PiuDistributionMethod.Stock;
            dto = Mapper.Map<PPIUDTO>(bo);
            Assert.Equal("Stock", dto.PiuDistributionMethod);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PerformancePIUFromMappingTest()
        {
            var basePiu = new PPIU();
            var dto = Mapper.Map<PPIUDTO>(basePiu);

            dto.GrantPrice = 0.1M;
            dto.PiuVestingType = "Performance Based";
            dto.PiuDistributionMethod = "Cash";

            var bo = Mapper.Map<PPIU>(dto);
            Assert.Equal(AwardType.PIU, bo.AwardType);
            Assert.Equal(dto.GrantPrice, bo.GrantPrice);
            Assert.Equal(PiuVestingType.PerformanceBased, bo.PiuVestingType);
            Assert.Equal(PiuDistributionMethod.Cash, bo.PiuDistributionMethod);

            dto.PiuDistributionMethod = "Stock";
            bo = Mapper.Map<PPIU>(dto);
            Assert.Equal(PiuDistributionMethod.Stock, bo.PiuDistributionMethod);
        }

    }

}
