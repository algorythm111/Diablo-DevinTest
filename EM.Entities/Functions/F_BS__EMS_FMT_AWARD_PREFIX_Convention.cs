using EM.Entities.Functions;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
namespace EM.Entities.Functions
{
    internal class F_BS__EMS_FMT_AWARD_PREFIX_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InAwardId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_BS__EMS_FMT_AWARD_PREFIX",
                new[] { parameter1 },
                new[] { returnValue });
        }
    }
}
