using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.Utilities.Interfaces;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.DomainServiceTests
{
    public class SendGridIntegrationTests : BaseTest
    {
        private const string apiKey = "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";
        private const string subject = "Loren gypsum dolor sit mate";
        private const string content = @"Hi <b>Mr. Smith</b>!</br></br>
            <p>Far-far away, behind the word mountains, far from the countries Vokalia and Consonantia, there live the blind texts.</p>
            <p>Separated they live in Bookmarksgrove right at the coast of the Semantics, a large language ocean.</p></br></br>
            Yours sincerely,</br>
            Chester Benjamin";

        private readonly ILogger<SendGridEmailService> sendGridLoggerMock = Substitute.For<ILogger<SendGridEmailService>>();
        private readonly IEmConfiguration emConfigurationMock = Substitute.For<IEmConfiguration>();
        private readonly ISchemaPropertiesRepository schemaPropertiesRepositoryMock = Substitute.For<ISchemaPropertiesRepository>();
        private readonly ISandboxEmailRepository sandboxEmailRepositoryMock = Substitute.For<ISandboxEmailRepository>();
        private readonly SendGridEmailService sendGrid;

        public SendGridIntegrationTests()
        {
            sendGrid = new SendGridEmailService(sendGridLoggerMock, emConfigurationMock, schemaPropertiesRepositoryMock, sandboxEmailRepositoryMock);

            emConfigurationMock.Environment.Returns("qaintman.certent.com");

            schemaPropertiesRepositoryMock.GetSchemaPropertyValueByName("SENDGRID_SANDBOXMODE", "ON").Returns("ON");
            schemaPropertiesRepositoryMock.GetSchemaPropertyValueByName("SENDGRID_APIKEY").Returns(apiKey);

            sandboxEmailRepositoryMock.LogSandboxEmailAsync(Arg.Any<RenderedEmail>()).ReturnsForAnyArgs(Task.CompletedTask);
        }

        [Fact]
        public async Task SendMailTest()
        {
            var email = new RenderedEmail()
                .WithFromAddress("test@example.com", "Patricia M. Mayes")
                .AddToAddress("mail@example.com", "Daniel M. Woods")
                .AddBccAddress("em.unit.test@insightsoftware.com", "Elliott V. Clifton")
                .WithSubject(subject)
                .WithHtmlContent(content)
                .WithId(Guid.NewGuid().ToString());

            // Act
            var result = await sendGrid.SendEmailAsync(email);

            // Assert
            Assert.True(result);
        }
    }
}
