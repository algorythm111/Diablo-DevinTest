using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using System;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class PackageTypeConverter : TypeConverter<PackageDetailDTO, IPackage>
    {
        [Trace]
        protected override IPackage ConvertCore(PackageDetailDTO source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            if (string.IsNullOrWhiteSpace(source.PackageType))
            {
                throw new InvalidOperationException($"Property \"{nameof(source.PackageType)}\" must not be null or whitespace.");
            }
            var packageType = source.PackageType.EnumParse<PackageType>();
            switch (packageType)
            {
                case PackageType.Distribution:
                    return Mapper.Map<DistributionPackage>(source);
                case PackageType.ExerciseAgreement:
                    return Mapper.Map<ExerciseAgreementPackage>(source);
                case PackageType.GrantAcceptance:
                    return Mapper.Map<GrantAcceptancePackage>(source);
                case PackageType.CertificateRepresentation:
                    return Mapper.Map<CertificateRepresentationPackage>(source);
                case PackageType.SeedCapitalAcceptance:
                    return Mapper.Map<SeedCapitalAcceptancePackage>(source);
                case PackageType.Signature:
                    return Mapper.Map<SignaturePackage>(source);
                case PackageType.StandAlone:
                    return Mapper.Map<StandAlonePackage>(source);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
