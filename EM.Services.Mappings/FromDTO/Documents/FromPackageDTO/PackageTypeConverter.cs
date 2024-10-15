using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System;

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
            switch (source.PackageType)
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
