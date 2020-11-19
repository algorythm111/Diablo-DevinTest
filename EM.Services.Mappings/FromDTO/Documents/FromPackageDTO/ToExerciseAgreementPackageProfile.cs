using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class ToExerciseAgreementPackageProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PackageDetailDTO, ExerciseAgreementPackage>().IgnoreAllNonExisting();
        }
    }
}
