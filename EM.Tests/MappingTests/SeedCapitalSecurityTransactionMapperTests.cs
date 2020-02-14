using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using EM.Tests.Fixtures;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class SeedCapitalSecurityTransactionMapperTests
    {
        public SeedCapitalSecurityTransactionMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void SeedCapitalSecurityTransactionToDTOMappingTest()
        {
            var debt = CreateValidSeedCapitalTransaction();

            var dto = Mapper.Map<SeedCapitalSecurityTransactionDTO>(debt);
            Assert.NotNull(debt);
            Assert.Equal(debt.Id, dto.Id);
            Assert.Equal(debt.CompanyId, dto.CompanyId);
            Assert.Equal(debt.CertificateNumber, dto.CertificateNumber);
            Assert.Equal(debt.IssueDate, dto.IssueDate);
            Assert.Equal(debt.ActivatedDate, dto.ActivatedDate);
            Assert.Equal(debt.DebtIssued, dto.DebtIssued);
            Assert.Equal(debt.Status.GetDescription(), dto.Status);
            Assert.Equal(debt.IssueTypeCode.GetDescription(), dto.IssueTypeCode);
            Assert.Equal(debt.EquityHolder.Id, dto.EquityHolder.Id);
            Assert.Equal(debt.EquityHolder.DisplayName, dto.EquityHolder.DisplayName);
            Assert.Equal(debt.EquityHolder.EquityHolderInfo.SecurityHolderCategory, dto.EquityHolder.EquityHolderInfo.SecurityHolderCategory);
            Assert.Equal(debt.SeedCapitalId, dto.SeedCapitalId);
            Assert.Equal(debt.ConversionDate, dto.ConversionDate);
            Assert.Equal(debt.ConversionReferenceId, dto.ConversionReferenceId);
            Assert.Equal(debt.SecurityTransaction.Id, dto.SecurityTransaction.Id);
            Assert.Equal(debt.DeletedDate, dto.DeletedDate);
            Assert.Equal(debt.RepaymentDate, dto.RepaymentDate);
            Assert.Equal(debt.ErrorInfo, dto.ErrorInfo);
        }

        private static SeedCapitalSecurityTransaction CreateValidSeedCapitalTransaction()
        {
            var debt = new SeedCapitalSecurityTransaction
            {
                Id = 12345,
                CompanyId = 55555,
                Company = new Company
                {
                    Id = 12345
                },
                CertificateNumber = 333,
                IssueDate = new DateTime(2015, 11, 15),
                DebtIssued = 123000.00M,
                Status = SeedCapitalSecurityIssueStatus.Active,
                IssueTypeCode = IssueType.ConvertibleDebtIssuance,
                EquityHolderId = 44,
                EquityHolder = new EquityHolder
                {
                    Id = 44,
                    CompanyId = 55555,
                    FirstName = "Evelyn",
                    LastName = "Ditto"
                },
                SeedCapitalId = 7777777,
                ConversionDate = new DateTime(2016, 11, 15),
                ConversionReferenceId = 88888888,
                SecurityTransaction = new SecurityTransaction
                {
                    Id = 88888888
                },
                ErrorInfo = ""
            };
            return debt;
        }
    }
}