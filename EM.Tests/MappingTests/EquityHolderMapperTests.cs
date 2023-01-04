using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Companies;
using EM.DTO.Documents.Enums;
using EM.DTO.Equityholders;
using EM.Tests.Fixtures;
using FluentAssertions;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class EquityHolderMapperTests
    {
        public EquityHolderMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ContactInfoCompanyContactMappingTest()
        {
            var dto = CreateCompanyContactDTO();
            var bo = Mapper.Map<ContactInfoCompanyContact>(dto);
            bo.Should().NotBeNull();
            bo.IsActive.Should().Be(dto.Active);
            bo.AuthType.Should().Be(RecipientAuth.EmailTwoFactor);
            bo.CompanyId.Should().Be(dto.CompanyId);
            bo.Email.Should().Be(dto.Email);
            bo.FirstName.Should().Be(dto.FirstName);
            bo.LastName.Should().Be(dto.LastName);
            bo.Phone.Should().Be(dto.Phone);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void EquityHolderBeneficiaryMappingTest()
        {
            var dto = new EquityHolderBeneficiaryDTO();
            dto.Contact = CreateCompanyContactDTO();

            var bo = Mapper.Map<EquityHolderBeneficiary>(dto);
            bo.Should().NotBeNull();
            bo.Contact.Should().NotBeNull();
            bo.Contact.IsActive.Should().Be(dto.Contact.Active);
            bo.Contact.AuthType.Should().Be(RecipientAuth.EmailTwoFactor);
            bo.Contact.CompanyId.Should().Be(dto.Contact.CompanyId);
            bo.Contact.Email.Should().Be(dto.Contact.Email);
            bo.Contact.FirstName.Should().Be(dto.Contact.FirstName);
            bo.Contact.LastName.Should().Be(dto.Contact.LastName);
            bo.Contact.Phone.Should().Be(dto.Contact.Phone);
        }

        private CompanyContactDTO CreateCompanyContactDTO()
        {
            return new CompanyContactDTO
            {
                Active = true,
                AuthType = "EmailTwoFactor",
                CompanyId = 42,
                Email = "j.smith@example.com",
                FirstName = "John",
                LastName = "Smith",
                Phone = "+18888888888",
            };
        }
    }
}
