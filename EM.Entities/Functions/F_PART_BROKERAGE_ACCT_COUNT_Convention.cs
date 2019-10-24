using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_PART_BROKERAGE_ACCT_COUNT_Convention : IStoreModelConvention<EdmModel>
    {
        public static string CompanyIdParameterName { get => "inCompanyId"; }
        public static string EquityHolderIdParameterName { get => "inEquityHolderId"; }
        public static string FunctionName { get => "F_PART_BROKERAGE_ACCT_COUNT"; }

        public void Apply(EdmModel item, DbModel model)
        {
            var companyIdParameter = FunctionParameter.Create(
                CompanyIdParameterName,
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var equityHolderIdParameter = FunctionParameter.Create(
                EquityHolderIdParameterName,
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                FunctionName,
                new [] { companyIdParameter, equityHolderIdParameter },
                new [] { returnValue });
        }
    }
}