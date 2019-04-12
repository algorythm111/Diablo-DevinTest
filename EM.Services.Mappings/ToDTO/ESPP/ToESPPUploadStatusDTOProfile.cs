using System;
using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    public class ToESPPUploadStatusDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPUploadStatus, ESPPUploadStatusDTO>();
        }
    }
}