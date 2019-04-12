using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    class F_BS__EMS_FMT_GRANT_SUFFIX_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InGrantId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_BS__EMS_FMT_GRANT_SUFFIX",
                new[] { parameter1 },
                new[] { returnValue });
        }
    }
}
