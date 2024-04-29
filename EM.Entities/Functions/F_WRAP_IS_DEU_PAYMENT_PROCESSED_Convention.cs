using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_WRAP_IS_DEU_PAYMENT_PROCESSED_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "p_inDeuPaymentId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Int64),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_IS_DEU_PAYMENT_PROCESSED",
                new[] { parameter1 },
                new[] { returnValue });
        }
    }
}
