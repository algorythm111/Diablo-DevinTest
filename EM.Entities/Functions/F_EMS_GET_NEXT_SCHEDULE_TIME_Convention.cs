using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_EMS_GET_NEXT_SCHEDULE_TIME_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InScheduleID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InCurrTimestamp",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "InStartEndFlag",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "l_NextDateTime",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_GET_NEXT_SCHEDULE_TIME",
                new[] { parameter1, parameter2, parameter3 },
                new[] { returnValue });
        }
    }
}
