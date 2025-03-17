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
    /// <summary>
    /// Convention to configure the F_WRAP_GET_FORFEITUREMETHOD function in the Entity Framework model.
    /// </summary>
    public class F_WRAP_GET_FORFEITUREMETHOD_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            var companyIdParameter = FunctionParameter.Create(
                "P_COMPANYID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Int64),
                ParameterMode.In);

            var expGroupIdParameter = FunctionParameter.Create(
                "INEXPGROUPID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var vestingYearsParameter = FunctionParameter.Create(
                "INVESTINGYEARS",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var awardTypeParameter = FunctionParameter.Create(
                "INAWARDTYPE",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var asOfDateParameter = FunctionParameter.Create(
                "INASOFDATE",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var grantIdParameter = FunctionParameter.Create(
                "P_GRANTID",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Int64),
                ParameterMode.In);

            var grantTableParameter = FunctionParameter.Create(
                "P_GRANTTABLE",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValueParameter = FunctionParameter.Create(
                "forfeituremethod",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_WRAP_GET_FORFEITUREMETHOD",
                new[] {
                    companyIdParameter, expGroupIdParameter, vestingYearsParameter, awardTypeParameter, asOfDateParameter, grantIdParameter, grantTableParameter
                },
                new[] { returnValueParameter });
        }
    }
}
