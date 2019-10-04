using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Workflow;
using EM.DTO.Awards;
using EM.DTO.Communications;
using EM.DTO.Dividend;
using EM.DTO.Lookup;
using EM.DTO.Reports;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.DTO.Users;
using EM.DTO.Workflow;
using EM.Entities.Results;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Dividend;
using EM.Services.Mappings.FromDTO.Users;
using EM.Services.Mappings.ToDTO.Users;
using EM.Utilities.Extensions;

namespace EM.Tests.Core.WebApi
{
    internal static class AutoMapperConfigurationFixture
    {
        private static bool IsConfigured;
        private static object Locker = new object();

        public static void Configure()
        {
            // AutoMapper needs to be configured once per AppDomain.
            // IsConfigured flag tracks whether it has already been configured.
            // Locking on a static object prevents a race condition when two threads call Configure() simultaneously.
            lock (Locker)
            {
                if (!IsConfigured)
                {
                    Services.Mappings.AutoMapperConfiguration.Configure();
                    Mapper.AddProfile(new FromUserAccountDTOToUserAccountProfile());
                    Mapper.AddProfile(new FromSimpleUserAccountToUserAccountDTOProfile());
                    Mapper.AddProfile(new FromLookupCategoryDTOProfile());
                    Mapper.AddProfile(new FromLookupOptionsDTOProfile());
                    Mapper.AddProfile(new LookupStateDTOProfile());
                    Mapper.AddProfile(new FromLookupValueDTOProfile());
                    Mapper.AddProfile(new FromExerciseAndEventDTOProfile());
                    Mapper.AddProfile(new ToTransactionTypeProfile());
                    Mapper.AddProfile(new FromBaseAwardDTOProfile());
                    Mapper.AddProfile(new ToProcessInterimSelectedAwardProfile());
                    Mapper.AddProfile(new ToProcessSelectedRsAwardProfile());
                    Mapper.AddProfile(new FromRoleDTOProfile());
                    Mapper.AddProfile(new FromGrantPackageCodeOptionDTOProfile());
                    Mapper.AddProfile(new FromGrantPackageDTOProfile());
                    Mapper.AddProfile(new FromGrantPackageAwardCountDTO());
                    Mapper.AddProfile(new FromReportResultDTO());
                    Mapper.AddProfile(new FromReportColumnInformationDTO());
                    Mapper.AddProfile(new FromReportParameterDTO());
                    Mapper.AddProfile(new FromFormReportDTO());
                    Mapper.AddProfile(new FromFormReportGraphDTO());
                    Mapper.AddProfile(new FromFormReportDataDTO());
                    Mapper.AddProfile(new FromImportRunLogDTOProfile());
                    Mapper.AddProfile(new ToRepurchaseProfile());
                    Mapper.AddProfile(new FromPendingExerciseApprovalDTOProfile());
                    Mapper.AddProfile(new FromSeedCapitalPaymentDto());
                    Mapper.AddProfile(new ToNewSeedCapitalPaymentsDtoProfile());
                    Mapper.AddProfile(new FromDividendAndDeuDTOProfile());
                    IsConfigured = true;
                }
            }
        }

        public class FromUserAccountDTOToUserAccountProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<UserAccountDTO, UserAccount>()
                    .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                    .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                    .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                    .IgnoreAllNonExisting();
            }
        }

        public class FromSimpleUserAccountToUserAccountDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<SimpleUserAccount, UserAccountDTO>()
                    .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                    .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                    .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupValueDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupValueDTO, LookupValueDomain>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupCategoryDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupCategoryDTO, LookupCategoryDomain>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromLookupOptionsDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupOptionsDTO, LookupOptions>()
                    .IgnoreAllNonExisting();
            }
        }

        public class LookupStateDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<LookupStateDTO, LookupState>()
                    .IgnoreAllNonExisting();
            }
        }

        public class FromExerciseAndEventDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ExerciseAndEventDTO, ExerciseAndEvent>()
                    .IgnoreAllNonExisting();
            }
        }

        public class ToTransactionTypeProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<string, TransactionType>()
                    .ConvertUsing(src => src.GetValueFromDescription<TransactionType>());
            }
        }

        public class FromBaseAwardDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<BaseAwardDTO, WebApiClient.BaseAwardSlice>()
                    .IncludeBase<BaseAwardDTO, BaseAward>()
                    .IgnoreAllNonExisting();
            }
        }

        public class ToProcessInterimSelectedAwardProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ProcessInterimSelectedAward, ProcessInterimSelectedAwardDTO>();
            }
        }

        public class ToProcessSelectedRsAwardProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ProcessSelectedRsAward, ProcessSelectedRsAwardDTO>();
            }
        }

        public class FromGrantPackageCodeOptionDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageCodeOptionDTO, GrantPackageCodeOption>();
            }
        }

        public class FromGrantPackageDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageDTO, GrantPackage>();
            }
        }

        public class FromGrantPackageAwardCountDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<GrantPackageAwardCountDTO, GrantPackageAwardCount>();
            }
        }

        public class FromReportResultDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportResultDTO, ReportResult>();
            }
        }

        public class FromReportColumnInformationDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportColumnInformationDTO, ReportColumnInformation>();
            }
        }

        public class FromReportParameterDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ReportParameterDTO, ReportParameter>();
            }
        }

        public class FromFormReportDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportDTO, FormReport>();
            }
        }

        public class FromFormReportGraphDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportGraphDTO, FormReportGraph>();
            }
        }

        public class FromFormReportDataDTO : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<FormReportDataDTO, FormReportData>();
            }
        }

        public class FromImportRunLogDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<ImportRunLogDTO, ImportRunLog>();
            }
        }

        public class ToRepurchaseProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<Repurchase, RepurchaseDTO>();
            }
        }

        public class FromPendingExerciseApprovalDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<PendingExerciseApprovalDTO, PendingExerciseApproval>();
            }
        }

        public class FromSeedCapitalPaymentDto : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<SeedCapitalPaymentDto, SeedCapitalPayment>();
            }
        }

        public class ToNewSeedCapitalPaymentsDtoProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<NewSeedCapitalPayments, NewSeedCapitalPaymentsDto>();
            }
        }

        public class FromDividendAndDeuDTOProfile : Profile
        {
            protected override void Configure()
            {
                Mapper.CreateMap<DividendAndDeuDTO, DividendAndDeu>()
                    .ForMember(dest => dest.RestrictedStockTypeCode, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.RestrictedStockTypeCode)))
                    .ForMember(dest => dest.PaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapDividendEquivalentType(x.PaymentMethod)))
                    .ForMember(dest => dest.DividendOrDividendEquivalent, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapDividendOrDividendEquivalent(x.DividendOrDividendEquivalent)))
                    .ForMember(dest => dest.AppliesTo, src => src.ResolveUsing(x => ReverseDividendEnumMapping.MapDividendAppliesTo(x.AppliesTo)))
                    .IgnoreAllNonExisting();
            }
        }
    }
}
