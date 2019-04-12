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
    public class F_EMS_EQH_MOST_RECENT_STAT_CHG_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "in_equityholderid",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);
            var parameter2 = FunctionParameter.Create("in_statuscode",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);
            var parameter3 = FunctionParameter.Create("in_asofdate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_EQH_MOST_RECENT_STAT_CHG",
                new[] { parameter1, parameter2, parameter3 },
                new[] { returnValue });
        }
    }
}
