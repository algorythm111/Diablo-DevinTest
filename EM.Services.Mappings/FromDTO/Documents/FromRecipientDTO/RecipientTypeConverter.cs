using AutoMapper;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class RecipientTypeConverter : TypeConverter<RecipientDTO, IRecipient>
    {
        [Trace]
        protected override IRecipient ConvertCore(RecipientDTO source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            if (string.IsNullOrWhiteSpace(source.Type))
            {
                throw new InvalidOperationException($"Property \"{nameof(source.Type)}\" must not be null or whitespace.");
            }
            var recipientType = source.Type.EnumParse<RecipientType>();
            switch (recipientType)
            {
                case RecipientType.CompanyContact:
                    return Mapper.Map<CompanyContactRecipient>(source);
                case RecipientType.Dynamic:
                    return Mapper.Map<DynamicRecipient>(source);
                case RecipientType.EquityHolder:
                    return Mapper.Map<EquityHolderRecipient>(source);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
