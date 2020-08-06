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
    public class F_REGEXP_INSTR_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var p1 = FunctionParameter.Create("inSource", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In);
            var p2 = FunctionParameter.Create("inPattern", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In);

            var returnValue = FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal), ParameterMode.ReturnValue);

            item.CreateAndAddFunction(nameof(OracleFunctions.F_REGEXP_INSTR), new[] { p1, p2 }, new[] { returnValue });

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
