using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class FileServiceTests
    {
        public class GetOrCompressContent
        {
            [Fact]
            public void Should_NotThrowIfEmpty()
            {
                // Arrange
                int companyId = 34;
                List<(byte[] data, string fileName, string contentType)> files = new List<(byte[] data, string fileName, string contentType)>();

                // Act
                FileService uut = FileServiceTests.CreateUUT();
                Action act = () => uut.GetOrCompressContent(companyId, files);

                // Assert
                act.Should().NotThrow();
            }

            [Fact]
            public void Should_ReturnFirst_IfSingle()
            {
                // Arrange
                int companyId = 34;
                List<(byte[] data, string fileName, string contentType)> files = new List<(byte[] data, string fileName, string contentType)>()
                {
                    (new byte[10], "file name", "some content type")
                };

                // Act
                FileService uut = FileServiceTests.CreateUUT();
                (byte[] content, string fileName, string contentType) result = uut.GetOrCompressContent(companyId, files);

                // Assert
                result.Should().Be(files[0]);
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            public void Should_ReturnFirst_IfSingle_AndSetContentType_IfNull(string contentType)
            {
                // Arrange
                int companyId = 34;
                List<(byte[] data, string fileName, string contentType)> files = new List<(byte[] data, string fileName, string contentType)>()
                {
                    (new byte[10], "file name", contentType)
                };

                // Act
                FileService uut = FileServiceTests.CreateUUT();
                (byte[] content, string fileName, string contentType) result = uut.GetOrCompressContent(companyId, files);

                // Assert
                result.Should().Be((files[0].data, files[0].fileName, "application/octet-stream"));
            }

            [Fact]
            public void Should_ReturnCompress_IfMultiple()
            {
                // Arrange
                int companyId = 34;
                List<(byte[] data, string fileName, string contentType)> files = new List<(byte[] data, string fileName, string contentType)>()
                {
                    (new byte[]{1,2,3,4,5,6,7,8,9,0}, "file name 1", "some content type 1"),
                    (new byte[]{10,9,8,7,6,5,4,3,2,1,0 }, "file name 2", "some content type 2"),
                };
                var company = new BusinessLogic.Companies.Company() { ClientCompanyId = "shazam" };

                ICompanyRepository companyRepository = Substitute.For<ICompanyRepository>();
                companyRepository.GetCompanyById(companyId).Returns(company);

                // Act
                FileService uut = FileServiceTests.CreateUUT();
                (byte[] content, string fileName, string contentType) result = uut.GetOrCompressContent(companyId, files);

                // Assert
                result.fileName.Should().Be($"{company.ClientCompanyId}_Documents_{DateTimeOffset.Now:yyyyMMdd}.zip");
                result.contentType.Should().Be("application/zip");

                using (var ms = new MemoryStream(result.content))
                using (var za = new ZipArchive(ms))
                using (Stream ze1 = za.Entries.Single(e => e.Name == files[0].fileName).Open())
                using (Stream ze2 = za.Entries.Single(e => e.Name == files[1].fileName).Open())
                {
                    var data1 = new byte[0];
                    var data2 = new byte[0];
                    using (var ms1 = new MemoryStream())
                    using (var ms2 = new MemoryStream())
                    {
                        ze1.CopyTo(ms1);
                        ze2.CopyTo(ms2);

                        data1 = ms1.ToArray();
                        data2 = ms2.ToArray();
                    }

                    data1.Should().BeEquivalentTo(files[0].data);
                    data2.Should().BeEquivalentTo(files[1].data);
                }
            }
        }

        private static FileService CreateUUT(ICompanyRepository companyRepository = null)
        {
            return new FileService(companyRepository);
        }
    }
}
