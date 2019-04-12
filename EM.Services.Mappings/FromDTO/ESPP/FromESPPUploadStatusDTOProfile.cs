using System;
using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    public class FromESPPUploadStatusDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPUploadStatusDTO, ESPPUploadStatus>();
        }
    }
}