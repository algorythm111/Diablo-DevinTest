using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_EMS_DIVIDEND_PER_SHARE_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InSecurityId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InAsofDate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_DIVIDEND_PER_SHARE",
                new[] { parameter1, parameter2 },
                new[] { returnValue });
        }
    }
}
