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
    public class F_WRAP_PKG_ESPP_ELECTIONDATE_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "InEnrollmentId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "InType",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);


            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_PKG_ESPP_ELECTIONDATE",
                new[] { parameter1, parameter2 },
                new[] { returnValue });

        }
    }
}
