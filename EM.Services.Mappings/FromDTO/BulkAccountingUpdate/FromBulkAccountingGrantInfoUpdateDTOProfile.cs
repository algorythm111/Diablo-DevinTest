using AutoMapper;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;
using EM.DTO.GrantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.Entities.Helpers;
using EM.DTO.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    /// <summary>
    /// BulkGrantInfoUpdateDTO to BulkGrantInfoToUpdate
    /// </summary>
    public class FromBulkGrantInfoUpdateTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkGrantInfoUpdateDTO, BulkGrantInfoToUpdate>()
            .ForMember(dest => dest.ExpenseStartType, src => src.ResolveUsing(x => BulkAccountingEnumTranslator.MapExpenseStartType(x.ExpenseStartType)))
            .ForMember(dest => dest.AmortizationMethod, src => src.ResolveUsing(x => BulkAccountingEnumTranslator.MapAmortizationMethod(x.AmortizationMethod)))
            .ForMember(dest => dest.AccountingMethod, src => src.ResolveUsing(x => BulkAccountingEnumTranslator.MapAccountingMethod(x.AccountingMethod)));
        }
    }
}
