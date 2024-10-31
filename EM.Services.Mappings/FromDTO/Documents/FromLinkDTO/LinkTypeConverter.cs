using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    public class LinkTypeConverter : TypeConverter<LinkDTO, ILink>
    {
        [Trace]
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
            var linkType = source.Type.EnumParse<RecipientLinkType>();
            switch (linkType)
            {
                case RecipientLinkType.Beneficiary:
                    return Mapper.Map<BeneficiaryLink>(source);
                case RecipientLinkType.CompanyContact:
                    return Mapper.Map<CompanyContactLink>(source);
                case RecipientLinkType.DistributionGroup:
                    return Mapper.Map<DistributionGroupLink>(source);
                case RecipientLinkType.EquityHolder:
                    return Mapper.Map<EquityHolderLink>(source);
                case RecipientLinkType.Exercise:
                    return Mapper.Map<ExerciseLink>(source);
                case RecipientLinkType.GrantPackageCode:
                    return Mapper.Map<GrantPackageCodeLink>(source);
                case RecipientLinkType.StockOption:
                    return Mapper.Map<StockOptionLink>(source);
                case RecipientLinkType.PIURepurchase:
                    return Mapper.Map<PIURepurchaseLink>(source);
                case RecipientLinkType.Plan:
                    return Mapper.Map<PlanLink>(source);
                case RecipientLinkType.RsAward:
                    return Mapper.Map<RsAwardLink>(source);
                case RecipientLinkType.Security:
                    return Mapper.Map<SecurityLink>(source);
                case RecipientLinkType.SecurityIssue:
                    return Mapper.Map<SecurityIssueLink>(source);
                case RecipientLinkType.SeedCapitalIssue:
                    return Mapper.Map<SeedCapitalIssueLink>(source);
                case RecipientLinkType.RsEvent:
                    return Mapper.Map<RsEventLink>(source);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
