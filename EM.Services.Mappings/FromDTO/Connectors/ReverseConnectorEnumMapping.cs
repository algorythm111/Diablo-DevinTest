using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// For use with automapper 
    /// </summary>
    public static class ReverseConnectorEnumMapping
    {
        /// <summary>
        /// Maps from ConnectorType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static ConnectorType MapConnectorType(string code)
        {
            return code.GetValueFromDescription<ConnectorType>();
        }
        /// <summary>
        /// Maps from ConnectorInterfaceType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static ConnectorInterfaceType MapConnectorInterfaceType(string code)
        {
            return code.GetValueFromDescription<ConnectorInterfaceType>();
        }

        /// <summary>
        /// Maps from TransferType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static TransferType MapTransferType(string code)
        {
            return code.GetValueFromDescription<TransferType>();
        }

        /// <summary>
        /// Maps from TransferStatus
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static TransferStatus MapTransferStatus(string code)
        {
            return code.GetValueFromDescription<TransferStatus>();
        }

        /// <summary>
        /// Maps from ConnectorFilterType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static ConnectorFilterType MapFilterType(string code)
        {
            return code.GetValueFromDescription<ConnectorFilterType>();
        }

        /// <summary>
        /// Maps from ConnectorFilterCategory
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static ConnectorFilterCategory MapFilterCategory(string code)
        {
            return code.GetValueFromDescription<ConnectorFilterCategory>();
        }

        /// <summary>
        /// Maps from TransferRequestType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static TransferEditRequestType MapTransferRequestType(string code)
        {
            return code.GetValueFromDescription<TransferEditRequestType>();
        }
    }
}