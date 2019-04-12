using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_WRAP_RS_SHARES_CANCELLED_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "p_rsawardid",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "p_asofdate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "p_cancellationreason",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_RS_SHARES_CANCELLED",
                new[] { parameter1, parameter2, parameter3 },
                new[] { returnValue });
        }
    }
}
