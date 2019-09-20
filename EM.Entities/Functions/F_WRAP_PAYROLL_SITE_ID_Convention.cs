using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
{
    public class F_WRAP_PAYROLL_SITE_ID_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var parameter1 = FunctionParameter.Create("InCompanyId", model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal), ParameterMode.In);
            var parameter2 = FunctionParameter.Create("InEquityholderId", model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal), ParameterMode.In);
            var returnValue = FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.ReturnValue);

            item.CreateAndAddFunction("F_WRAP_PAYROLL_SITE_ID", new[] { parameter1, parameter2 }, new[] { returnValue });
        }
    }
}