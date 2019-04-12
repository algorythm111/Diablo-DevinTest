using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_WRAP_PKG_EMS_SERV_U_Convention: IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            //GetAccountExpirationDate
            var parameter1 = FunctionParameter.Create(
                "InLoginID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_PKG_EMS_SERV_U",
                new[] {parameter1},
                new[] {returnValue});
        }
    }
}
