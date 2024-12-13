using EM.Entities.Functions;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_EMS_CONVERTDECIMALTOINTEGER_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "in_number",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Int32),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_CONVERTDECIMALTOINTEGER",
                new[] { parameter1 },
                new[] { returnValue });
        }
    }
}
