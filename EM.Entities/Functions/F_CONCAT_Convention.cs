using EM.NCalc.Domain;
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
    public class F_CONCAT_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            item.CreateAndAddFunction(nameof(OracleFunctions.F_CONCAT), new[]
            {
                FunctionParameter.Create("first", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In),
                FunctionParameter.Create("second", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In),
            },
            new[]{
                FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.ReturnValue)
            });
        }
    }
}
