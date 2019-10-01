
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_EMS_ROUND_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InNumber",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InRoundingType",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "InPrecision",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Int32),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_ROUND",
                new[] { parameter1, parameter2, parameter3},
                new[] { returnValue});
        }
    }
}
