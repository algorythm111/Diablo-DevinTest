using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Functions
    {
        public class F_EMS_GET_LAST_REFRESH_TIMESTAMP_Convention : IStoreModelConvention<EdmModel>
        {
            public void Apply(EdmModel item, DbModel model)
            {
                item.CreateAndAddFunction(nameof(OracleFunctions.F_EMS_GET_LAST_REFRESH_TIMESTAMP),
                    new[] { 
                        FunctionParameter.Create("first", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.In),
                     },
                    new[] { 
                        FunctionParameter.Create("result", model.GetStorePrimitiveType(PrimitiveTypeKind.String), ParameterMode.ReturnValue)
                        });
            }
        }
    }