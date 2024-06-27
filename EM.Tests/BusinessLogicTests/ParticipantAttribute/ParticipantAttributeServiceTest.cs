using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeServiceTest : BaseTest
    {
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string ParticipantAttributeLimitReachedMessage = "Max 150 Participant Attributes definition limit reached.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string ParticipantTracktoUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int PARTICIPANTATTRIBUTEID = 1;

        private readonly IParticipantAttributeRepository _participantAttributeRepo;
        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;
        private readonly ParticipantAttributeToCreate _paToCreate;
        private readonly ParticipantAttributeToUpdate _paToUpdate;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly List<ParticipantAttributeDisplayOrderToUpdate> _paOrderToUpdate;
        private readonly int _userId;

        public ParticipantAttributeServiceTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeRepo = Substitute.For<IParticipantAttributeRepository>();
            _participantAttributeMappingRepo = Substitute.For<IParticipantAttributeMappingRepository>();
            _paToCreate = Substitute.For<ParticipantAttributeToCreate>();
            _paToUpdate = Substitute.For<ParticipantAttributeToUpdate>();
            _userId = SessionScaffolder.GetUserId("ENGR");
            _fieldLevelRestrictionMaskingRepository = Substitute.For<IFieldLevelRestrictionMaskingRepository>();
            _fieldLevelRestrictionFilterRepository = Substitute.For<IFieldLevelRestrictionFilterRepository>();

        }

        [Theory]
        [InlineData(150)]
        [InlineData(151)]
        public async Task CreateParticipantAttributeAsync_LimitReached_Test(int limitReached)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            var participants = new List<ParticipantAttributeResult>();
            for (var i = 1; i <= limitReached; i++)
            {
                participants.Add(new ParticipantAttributeResult
                {
                    Name = $"PA_{i}",
                    DisplayOrder = i
                });
            }

            // Mock
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(participants);

            // Act
            var result = await sut.CreateParticipantAttributeAsync(_paToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantAttributeLimitReachedMessage);
        }

        [Theory]
        [InlineData("AlreadyExists")]
        [InlineData("ALREADYEXISTS")]
        [InlineData("alreadyexists")]
        public async Task CreateParticipantAttributeAsync_NameExists_Test(string participantName)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            _paToCreate.Name = participantName;

            // Mock
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                {
                    new ParticipantAttributeResult
                    {
                        Name =  "AlreadyExists",
                        DisplayOrder = 1
                    }
                });

            // Act
            var result = await sut.CreateParticipantAttributeAsync(_paToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_Test((string name, int displayOrder) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);

            // Mock
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                    {
                        new ParticipantAttributeResult
                        {
                            Name = paData.name,
                            DisplayOrder = paData.displayOrder
                        }
                    });

            _participantAttributeRepo.CreateParticipantAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _paToCreate)
                 .Returns(new SaveResult());
            _paToCreate.Name = $"{paData.name}_Mock";

            // Act
            var result = await sut.CreateParticipantAttributeAsync(_paToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task UpdatePADisplayOrderAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);

            // Mock           
            _participantAttributeRepo.UpdatePADisplayOrderAsync(_paOrderToUpdate, COMPANY_ID, _userId)
                 .Returns(new SaveResult());

            // Act
            var result = await sut.UpdatePADisplayOrderAsync(_paOrderToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetParticipantAttributesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            //Act
            var result = await sut.GetParticipantAttributesAsync(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> ParticipantAttributeData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return ("PA", 1);
                yield return ("Participant Attribute", 2);
                yield return ("Participant Attribute With Empty Description", 150);
            }
        }

        [Theory]
        [InlineData("AlreadyExists")]
        public async Task UpdateParticipantAttributeAsync_NameExists_Test(string participantName)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);
            _paToUpdate.Name = participantName;
            _paToUpdate.Id = PARTICIPANTATTRIBUTEID;

            // Mock
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                {
                    new ParticipantAttributeResult
                    {
                        Id = 2,
                        Name =  "AlreadyExists",
                        DisplayOrder = 2
                    },
                     new ParticipantAttributeResult
                    {
                        Id = PARTICIPANTATTRIBUTEID,
                        Name =  "AlreadyExists",
                        DisplayOrder = 1
                    }
                });
            _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(PARTICIPANTATTRIBUTEID)
                .Returns(new List<ParticipantAttributeMappingResult>
                {
                    new ParticipantAttributeMappingResult
                    {
                        AttributeId = PARTICIPANTATTRIBUTEID,
                        AsOfDate = System.DateTime.Now
                    }

                });

            // Act
            var result = await sut.UpdateParticipantAttributeAsync(_paToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task UpdateParticipantAttributeAsync_Test((string name, int Id) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            // Mock
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                    {
                        new ParticipantAttributeResult
                        {
                            Name = paData.name,
                            Id = paData.Id
                        }
                    });
            _paToUpdate.Name = $"{paData.name}_Mock";
            _paToUpdate.Id = paData.Id;
            _participantAttributeRepo.UpdateParticipantAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _paToUpdate)
                 .Returns(new SaveResult());
            _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(paData.Id)
                .Returns(new List<ParticipantAttributeMappingResult>
                {
                    new ParticipantAttributeMappingResult
                    {
                        AttributeId = paData.Id,
                        AsOfDate = System.DateTime.Now
                    }

                });

            // Act
            var result = await sut.UpdateParticipantAttributeAsync(_paToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task UpdateParticipantAttributeAsync_IsTracked_Test((string name, int Id) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            // Mock
            _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(paData.Id)
                .Returns(new List<ParticipantAttributeMappingResult>
                {
                    new ParticipantAttributeMappingResult
                    {
                        AttributeId = paData.Id,
                        AsOfDate = System.DateTime.Now
                    }

                });
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                    {
                        new ParticipantAttributeResult
                        {
                            Name = paData.name,
                            Id = paData.Id,
                            IsTracked = true
                        }
                    });
            _paToUpdate.Name = $"{paData.name}_Mock";
            _paToUpdate.Id = paData.Id;
            _paToUpdate.IsTracked = false;
            _participantAttributeRepo.UpdateParticipantAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _paToUpdate)
                 .Returns(new SaveResult());



            // Act
            var result = await sut.UpdateParticipantAttributeAsync(_paToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantTracktoUntrack);
        }

        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task UpdateParticipantAttributeAsync_SecurityMatrix_Test((string name, int Id) paData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            // Mock
            _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(Arg.Any<decimal>())
                .Returns(new List<string> {
                    "Filter1",
                    "Filter2",
                    "Filter3"
                });

            _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(Arg.Any<decimal>())
                .Returns(new List<string> {
                    "Mask1",
                    "Mask2",
                    "Mask3"
                });
            _participantAttributeRepo.GetAllParticipantAttributesAsync(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeResult>
                    {
                        new ParticipantAttributeResult
                        {
                            Name = paData.name,
                            Id = paData.Id,
                            SecurityMatrixEnabled =true
                        }
                    });
            _paToUpdate.Name = $"{paData.name}_Mock";
            _paToUpdate.Id = paData.Id;
            _paToUpdate.SecurityMatrixEnabled = false;
            _participantAttributeRepo.UpdateParticipantAttributeAsync(Arg.Any<int>(), Arg.Any<int>(), _paToUpdate)
                 .Returns(new SaveResult());



            // Act
            var result = await sut.UpdateParticipantAttributeAsync(_paToUpdate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .BeGreaterThan(0);
        }


        [Fact]
        public async Task GetParticipantAttributeByIdAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo);
            _participantAttributeRepo.GetParticipantAttributeByIdAsync(PARTICIPANTATTRIBUTEID)
                 .Returns(new ParticipantAttributeResult());

            //Act
            var result = await sut.GetParticipantAttributeByIdAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task DeleteParticipantAttribute_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            _participantAttributeRepo.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID)
                 .Returns(new SaveResult());
            _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(PARTICIPANTATTRIBUTEID)
                .Returns(new List<ParticipantAttributeMappingResult>());
            //Act
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task DeleteParticipantAttribute_MappingExist_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            _participantAttributeRepo.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID)
                 .Returns(new SaveResult());
            _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(PARTICIPANTATTRIBUTEID)
                .Returns(new List<ParticipantAttributeMappingResult>
                {
                    new ParticipantAttributeMappingResult
                    {
                        AttributeId = PARTICIPANTATTRIBUTEID
                    }

                });
            //Act
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Successful
               .Should()
               .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantExistInMapping);
        }

        [Fact]
        public async Task DeleteParticipantAttribute_MaskingExist_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(Arg.Any<decimal>())
                 .Returns(new List<string> {
                    "Mask1"
                 });
            //Act
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Successful
               .Should()
               .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);
        }

        [Fact]
        public async Task DeleteParticipantAttribute_FilterExist_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(Arg.Any<decimal>())
                 .Returns(new List<string> {
                    "Filter1"
                 });
            //Act
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Successful
               .Should()
               .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);
        }

        [Fact]
        public async Task DeleteParticipantAttribute_MaskingFilteringExist_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeRepo, _participantAttributeMappingRepo, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);

            _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(Arg.Any<decimal>())
                 .Returns(new List<string> {
                    "Mask1"
                 });

            _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(Arg.Any<decimal>())
                 .Returns(new List<string> {
                    "Filter1"
                 });
            //Act
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANTATTRIBUTEID);
            //Assert
            result.Successful
               .Should()
               .BeFalse();

            result.Errors.Count
                .Should()
                .BeGreaterThan(0);
        }



        private static ParticipantAttributeService CreateSubjectUnderTest(IParticipantAttributeRepository participantAttributeRepo = null,
            IParticipantAttributeMappingRepository participantAttributeMappingRepo = null,
            IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository = null,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new ParticipantAttributeService(participantAttributeRepo, participantAttributeMappingRepo, fieldLevelRestrictionMaskingRepository, fieldLevelRestrictionFilterRepository);
        }
    }
}
