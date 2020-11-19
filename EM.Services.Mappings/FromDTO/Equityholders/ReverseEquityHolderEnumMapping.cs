using EM.BusinessLogic.Equityholders.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class ReverseEquityHolderEnumMapping
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        [Transaction]
        public static EquityHolderStatus MapEquityHolderStatus(string status)
        {
            return status.GetValueFromDescription<EquityHolderStatus>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        [Transaction]
        public static EquityHolderRelationship MapEquityHolderRelationship(string status)
        {
            return status.GetValueFromDescription<EquityHolderRelationship>();
        }
    }
}