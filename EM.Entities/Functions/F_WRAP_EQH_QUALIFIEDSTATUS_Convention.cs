using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    class F_WRAP_EQH_QUALIFIEDSTATUS_Convention : IStoreModelConvention<EdmModel>
    {
        // decimal peqhId, decimal ppId, decimal? opId, decimal? planId
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "peqhId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "ppId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);


            var parameter3 = FunctionParameter.Create(
                "opId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);


            var parameter4 = FunctionParameter.Create(
                "planId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_EQH_QUALIFIEDSTATUS",
                new[] { parameter1, parameter2, parameter3, parameter4 },
                new[] { returnValue });
        }
    }
}
