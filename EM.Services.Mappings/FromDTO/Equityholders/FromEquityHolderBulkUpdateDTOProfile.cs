using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// EquityHolderBulkUpdateDTO to EquityHolderBulkUpdate
    /// </summary>
    public class FromEquityHolderBulkUpdateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBulkUpdateDTO, EquityHolderBulkUpdate>()
                .ForMember(dest => dest.Map, src => src.ResolveUsing(x => Resolve(x.Map)))
                .IgnoreAllNonExisting();
        }

        [Trace]
        private Dictionary<BulkUpdateField,string> Resolve(Dictionary<string,string> source)
        {
            var result = new Dictionary<BulkUpdateField,string>();
            foreach (var kvp in source)
            {
                string key = kvp.Key;
                key = key.Substring(0, 1).ToUpper() + key.Substring(1);
                result.Add(key.GetValueFromDescription<BulkUpdateField>(),kvp.Value);
            }
            return result;
        }
    }
}