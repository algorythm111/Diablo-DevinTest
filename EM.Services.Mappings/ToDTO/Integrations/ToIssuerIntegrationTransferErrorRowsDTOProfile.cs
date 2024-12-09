using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Integrations
{
    public class ToIssuerIntegrationTransferErrorRowsDTOProfile:Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ColumnMeta, ColumnMetaDTO>();
            Mapper.CreateMap<TransferErrorRows, TransferErrorRowsDTO>().ForMember(td=>td.Columns,opt=>opt.MapFrom(ps=>ps.Columns)).IgnoreAllNonExisting();
        }
    }
}
