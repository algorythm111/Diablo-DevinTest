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
    public class F_GET_CONNECTOR_COMPANY_PROP_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create(
                "in_connectorId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter2 = FunctionParameter.Create(
                "in_companyId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var parameter3 = FunctionParameter.Create(
                "in_keyName",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_GET_CONNECTOR_COMPANY_PROP",
                new[] { parameter1, parameter2, parameter3 },
                new[] { returnValue });
        }
    }
}
