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
    public class F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD_Convention : IStoreModelConvention<EdmModel>
    {
        public void Apply(EdmModel item, DbModel model)
        {
            /*
             in_EquityholderId in Integer,
             in_Id in Integer, -- blackout id / security id (all blackouts in the security)
             in_IdType Char,    -- 'B': in_Id is blackoutperiodid    'S': in_Id is securityid
             in_AsOfDate in Date,  -- asofdate
             in_EndDate in Date,   -- if null use asofdate else use date range  asofdate - enddate
             in_GrantPricePaymentMethod in varchar default null,
             in_TaxPaymentMethod in varchar default null,
             in_ShareElection in varchar default null
             */
            var equityHolderId = FunctionParameter.Create(
                "equityHolderId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var securityId = FunctionParameter.Create(
                "securityId",
                model.GetStorePrimitiveType(PrimitiveTypeKind.Decimal),
                ParameterMode.In);

            var idType = FunctionParameter.Create(
                "idType",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var asOfDate = FunctionParameter.Create(
                "asOfDate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var endDate = FunctionParameter.Create(
                "endDate",
                model.GetStorePrimitiveType(PrimitiveTypeKind.DateTime),
                ParameterMode.In);

            var grantPaymentMethod = FunctionParameter.Create(
                "grantPaymentMethod",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var taxPaymentMethod = FunctionParameter.Create(
                "taxPaymentMethod",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var shareElection = FunctionParameter.Create(
                "shareElection",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.In);

            var returnValue = FunctionParameter.Create(
                "result",
                model.GetStorePrimitiveType(PrimitiveTypeKind.String),
                ParameterMode.ReturnValue);

            item.CreateAndAddFunction(
                "F_EMS_IS_EQH_IN_BLACKOUTPERIOD",
                new[] { equityHolderId, securityId, idType, asOfDate, endDate, grantPaymentMethod, taxPaymentMethod, shareElection },
                new[] { returnValue });
        }
    }
}
