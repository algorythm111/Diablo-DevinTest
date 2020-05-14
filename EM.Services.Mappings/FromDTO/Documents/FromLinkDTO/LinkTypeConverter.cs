using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using System;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    public class LinkTypeConverter : TypeConverter<LinkDTO, ILink>
    {
        protected override ILink ConvertCore(LinkDTO source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            if (string.IsNullOrWhiteSpace(source.Type))
            {
                throw new InvalidOperationException($"Property \"{nameof(source.Type)}\" must not be null or whitespace.");
            }
            var linkType = source.Type.GetValueFromDescription<RecipientLinkType>();
            switch (linkType)
            {
                case RecipientLinkType.EquityHolder:
                    return Mapper.Map<EquityHolder>(source);
                case RecipientLinkType.Exercise:
                    return Mapper.Map<Exercise>(source);
                case RecipientLinkType.StockOption:
                    return Mapper.Map<StockOption>(source);
                case RecipientLinkType.Plan:
                    return Mapper.Map<Plan>(source);
                case RecipientLinkType.RsAward:
                    return Mapper.Map<RsAward>(source);
                case RecipientLinkType.Security:
                    return Mapper.Map<Security>(source);
                case RecipientLinkType.SecurityIssue:
                    return Mapper.Map<SecurityIssue>(source);
                case RecipientLinkType.SeedCapitalIssue:
                    return Mapper.Map<SeedCapitalIssue>(source);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
