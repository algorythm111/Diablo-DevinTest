using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Factories.Models;
using EM.BusinessLogic.Documents.Queries;
using EM.DTO.Documents;
using EM.Utilities;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Factories.Interfaces
{
    public class DocumentManagementQueryFactory : IDocumentManagementQueryFactory
    {
        private readonly PackageQueryContainer _getPackageQueryContainer;

        public DocumentManagementQueryFactory()
        {
            _getPackageQueryContainer = new PackageQueryContainer()
            {
                DistSelector = this.GetDistributionQuery(),
                ExerciseSelector = this.GetDocumentPackagesQuery(PackageType.ExerciseAgreement),
                GrantSelector = this.GetDocumentPackagesQuery(PackageType.GrantAcceptance),
                SecurityCertificateSelector = this.GetDocumentPackagesQuery(PackageType.SecurityCertificate),
                SeedCapitalSelector = this.GetDocumentPackagesQuery(PackageType.SeedCapitalAcceptance),
                SignatureSelector = this.GetDocumentPackagesQuery(PackageType.Signature),
            };
        }

        public IDocumentPackageQueryContainer<PackageDtoQuery> GetPackageSummaryQueries() => _getPackageQueryContainer;

        private Expression<Func<DistributionPackageQuery, PackageDtoQuery>> GetDistributionQuery()
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = d.EffectiveDate,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = PackageType.Distribution,
                Status = d.EffectiveDate != null ? (d.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = d.PublicToParticipantPortal
            };
        }

        private Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GetDocumentPackagesQuery(PackageType packageType)
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = null,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = packageType,
                Status = d.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        private class PackageQueryContainer : IDocumentPackageQueryContainer<PackageDtoQuery>
        {
            public Expression<Func<DistributionPackageQuery, PackageDtoQuery>> DistSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> ExerciseSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GrantSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SecurityCertificateSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SeedCapitalSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SignatureSelector { get; set; }
        }

    }
}
