using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;
using EM.Entities.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    public class FromBulkCancellationExpenseTreatmentUpdateDTOProfile: Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkCancellationExpenseTreatmentUpdateDTO, BulkCancellationExpenseTreatmentToUpdate>()
            .ForMember(dest => dest.ExpenseTreatment, src => src.ResolveUsing(x => BulkAccountingEnumTranslator.MapExpenseStartType(x.ExpenseTreatment)));
        }
    }
}
