using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Functions
{
    public class F_EMS_PERF_INCREMENTAL_SHARES_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InCompanyid",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InAwardID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "in_awardTable",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var parameter4 = FunctionParameter.Create(
                "InAsofDate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_PERF_INCREMENTAL_SHARES",
                new[] { parameter1, parameter2, parameter3, parameter4 },
                new[] { returnValue });
        }
    }
}
