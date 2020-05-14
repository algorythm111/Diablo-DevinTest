using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using System;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class PackageTypeConverter : TypeConverter<PackageDTO, IPackage>
    {
        protected override IPackage ConvertCore(PackageDTO source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            if (string.IsNullOrWhiteSpace(source.Type))
            {
                throw new InvalidOperationException($"Property \"{nameof(source.Type)}\" must not be null or whitespace.");
            }
            var packageType = source.Type.GetValueFromDescription<PackageType>();
            switch(packageType)
            {
                case PackageType.Distribution:
                    return Mapper.Map<Distribution>(source);
                case PackageType.ExerciseAcceptance:
                    return Mapper.Map<ExerciseAcceptance>(source);
                case PackageType.GrantAcceptance:
                    return Mapper.Map<GrantAcceptance>(source);
                case PackageType.SeedCapitalAcceptance:
                    return Mapper.Map<SeedCapitalAcceptance>(source);
                case PackageType.Signature:
                    return Mapper.Map<Signature>(source);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
