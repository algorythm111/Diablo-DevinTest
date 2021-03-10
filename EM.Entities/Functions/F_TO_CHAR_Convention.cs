using Syncfusion;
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
    public class F_TO_CHAR_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            item.CreateAndAddFunction(nameof(OracleFunctions.F_TO_CHAR), new[]
            {
                FunctionParameter.Create("value", model.GetStorePrimitiveType(PrimitiveTypeKind.Int32), ParameterMode.In),
                FunctionParameter.Create("format", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In),
            },
            new[]{
                FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.ReturnValue)
            });


            item.CreateAndAddFunction(nameof(OracleFunctions.F_DATE_TO_CHAR), new[]
            {
                FunctionParameter.Create("value", model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime), ParameterMode.In),
                FunctionParameter.Create("format", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In),
            },
            new[]{
                FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.ReturnValue)
            });
        }
    }
}
