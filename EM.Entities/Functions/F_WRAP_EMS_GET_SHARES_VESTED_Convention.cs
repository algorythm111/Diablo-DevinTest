using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    class F_WRAP_EMS_GET_SHARES_VESTED_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "in_awardid",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "in_awardtype",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "in_asofdate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var parameter4 = FunctionParameter.Create(
                "in_deduct_shrscancelled",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In
                );

            var parameter5 = FunctionParameter.Create(
                "in_expense_purpose",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In
                );

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_EMS_GET_SHARES_VESTED",
                new[] { parameter1, parameter2, parameter3, parameter4, parameter5 },
                new[] { returnValue });
        }
    }
}
