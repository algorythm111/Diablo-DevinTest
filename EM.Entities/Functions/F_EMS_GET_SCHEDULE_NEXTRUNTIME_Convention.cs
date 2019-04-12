using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_EMS_GET_SCHEDULE_NEXTRUNTIME_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                 "InReportBatchId",
                 model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                 ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_GET_SCHEDULE_NEXTRUNTIME",
                new[] { parameter1 },
                new[] { returnValue });
        }
    }
}
