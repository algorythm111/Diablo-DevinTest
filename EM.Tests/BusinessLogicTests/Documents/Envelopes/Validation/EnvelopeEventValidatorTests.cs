using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Documents.Enums;
using FluentAssertions;
using FluentValidation.Results;
using NSubstitute;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Documents.Envelopes.Validation
{
    [Trait("TestCategory", "UnitTest")]
    public class EnvelopeEventValidatorTests
    {
        [Fact]
        public void Should_Validate_EnvelopeExists_If_EnvelopeId_IsPopulated1()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, EventType = EnvelopeEventType.Completed };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();

        }

        [Fact]
        public void Should_Validate_EnvelopeExists_If_EnvelopeId_IsPopulated2()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, EventType = EnvelopeEventType.Completed };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(false);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be("The specified condition was not met for 'Envelope Id'.");

        }

        [Fact]
        public void Should_Validate_NotificationQueueId_If_NotificationQueueEventType1()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, NotificationQueueId = null, EventType = EnvelopeEventType.NotificationQueueIdCreated };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors[0].ErrorMessage.Should().Be("'Notification Queue Id' must not be empty.");
            result.Errors[1].ErrorMessage.Should().Be("The specified condition was not met for 'Notification Queue Id'.");
            result.Errors.Should().HaveCount(2);
        }

        [Fact]
        public void Should_Validate_NotificationQueueId_If_NotificationQueueEventType2()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, NotificationQueueId = 11, EventType = EnvelopeEventType.NotificationQueueIdCreated };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
            notificationRepository.QueueIdExists(envelopeEvent.NotificationQueueId.Value, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository, notificationRepository: notificationRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact]
        public void Should_Validate_NotificationQueueId_If_NotificationQueueEventType3()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, NotificationQueueId = 11, EventType = EnvelopeEventType.NotificationQueueIdCreated };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
            notificationRepository.QueueIdExists(envelopeEvent.NotificationQueueId.Value, Arg.Any<decimal>()).Returns(false);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository, notificationRepository: notificationRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be("The specified condition was not met for 'Notification Queue Id'.");
        }

        [Theory]
        [InlineData(EnvelopeEventType.RecipientApproved)]
        [InlineData(EnvelopeEventType.RecipientDeclined)]
        [InlineData(EnvelopeEventType.RecipientError)]
        [InlineData(EnvelopeEventType.RecipientSigned)]
        [InlineData(EnvelopeEventType.RecipientValidationError)]
        [InlineData(EnvelopeEventType.RecipientViewed)]
        public void Should_Validate_EnvelopeRecipientExists_If_EnvelopeRecipientEvent1(EnvelopeEventType envelopeEventType)
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, EventType = envelopeEventType, EnvelopeRecipientId = null };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors[0].ErrorMessage.Should().Be("'Envelope Recipient Id' must not be empty.");
            result.Errors[1].ErrorMessage.Should().Be("The specified condition was not met for 'Envelope Recipient Id'.");
            result.Errors.Should().HaveCount(2);
        }

        [Theory]
        [InlineData(EnvelopeEventType.RecipientApproved)]
        [InlineData(EnvelopeEventType.RecipientDeclined)]
        [InlineData(EnvelopeEventType.RecipientError)]
        [InlineData(EnvelopeEventType.RecipientSigned)]
        [InlineData(EnvelopeEventType.RecipientValidationError)]
        [InlineData(EnvelopeEventType.RecipientViewed)]
        public void Should_Validate_EnvelopeRecipientExists_If_EnvelopeRecipientEvent2(EnvelopeEventType envelopeEventType)
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, EventType = envelopeEventType, EnvelopeRecipientId = 11 };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);
            documentManagementRepository.EnvelopeRecipientExists(envelopeEvent.EnvelopeRecipientId.Value, envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Theory]
        [InlineData(EnvelopeEventType.RecipientApproved)]
        [InlineData(EnvelopeEventType.RecipientDeclined)]
        [InlineData(EnvelopeEventType.RecipientError)]
        [InlineData(EnvelopeEventType.RecipientSigned)]
        [InlineData(EnvelopeEventType.RecipientValidationError)]
        [InlineData(EnvelopeEventType.RecipientViewed)]
        public void Should_Validate_EnvelopeRecipientExists_If_EnvelopeRecipientEvent3(EnvelopeEventType envelopeEventType)
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent() { EnvelopeId = 10, EventType = envelopeEventType, EnvelopeRecipientId = 11 };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);
            documentManagementRepository.EnvelopeRecipientExists(envelopeEvent.EnvelopeRecipientId.Value, envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(false);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be("The specified condition was not met for 'Envelope Recipient Id'.");
        }

        [Fact]
        public void Should_Validate_UserMessage_If_UserMessage_IsNotNull1()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent()
            {
                EnvelopeId = 10,
                EventType = EnvelopeEventType.Voided,
                UserMessage = string.Concat(Enumerable.Range(0, 1001).Select(x => 'a'))
            };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle()
                .Which.ErrorMessage.Should().Be("Event message can only have 1000 characters.");
        }

        [Fact]
        public void Should_Validate_UserMessage_If_UserMessage_IsNotNull2()
        {
            // Arrange
            var envelopeEvent = new EnvelopeEvent()
            {
                EnvelopeId = 10,
                EventType = EnvelopeEventType.Voided,
                UserMessage = string.Concat(Enumerable.Range(0, 1000).Select(x => 'a'))
            };
            IDocumentManagementRepository documentManagementRepository = Substitute.For<IDocumentManagementRepository>();
            documentManagementRepository.EnvelopeExists(envelopeEvent.EnvelopeId, Arg.Any<decimal>()).Returns(true);

            // Act
            EnvelopeEventValidator uut = this.CreateUUT(documentManagementRepository: documentManagementRepository);
            ValidationResult result = uut.Validate(envelopeEvent);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        private EnvelopeEventValidator CreateUUT(IDocumentManagementRepository documentManagementRepository = null,
            INotificationRepository notificationRepository = null)
        {
            return new EnvelopeEventValidator(documentManagementRepository, notificationRepository);
        }
    }
}
