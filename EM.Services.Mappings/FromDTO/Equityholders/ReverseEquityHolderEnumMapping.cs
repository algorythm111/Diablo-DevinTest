using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Utilities.Extensions;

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
        public static EquityHolderStatus MapEquityHolderStatus(string status)
        {
            return status.GetValueFromDescription<EquityHolderStatus>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static EquityHolderRelationship MapEquityHolderRelationship(string status)
        {
            return status.GetValueFromDescription<EquityHolderRelationship>();
        }
    }
}