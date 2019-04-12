using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity.Infrastructure;


namespace EM.Entities.Functions
{
    class F_EMS_GET_CERT_PREFIX_AND_NUM_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InCompanyId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InSecurityIssueId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_GET_CERT_PREFIX_AND_NUM",
                new[] { parameter1, parameter2},
                new[] { returnValue });
        }
    }
}
