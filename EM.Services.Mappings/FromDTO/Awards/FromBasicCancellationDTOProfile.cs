using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// BasicCancellationDTO to BasicCancellation
    /// </summary>
    public class FromBasicCancellationDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<BasicCancellationDTO, BasicCancellation>().IgnoreAllNonExisting();
        }
    }
}