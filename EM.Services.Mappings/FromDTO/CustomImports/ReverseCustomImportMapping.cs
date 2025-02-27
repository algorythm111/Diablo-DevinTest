using Datadog.Trace.Annotations;
using EM.BusinessLogic.CustomImport.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.CustomImports
{
    /// <summary>
    /// For use with automapper
    /// </summary>
    public static class ReverseCustomImportMapping
    {
        /// <summary>
        /// Maps from ActionType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [Trace]
        public static ActionType? MapActionType(string code)
        {
            return code.GetNullableValueFromDescription<ActionType>();
        }

        /// <summary>
        /// Maps from ActionType
        /// </summary>
        /// <param name="actionType"></param>
        /// <returns></returns>
        [Trace]
        public static string MapActionType(ActionType actionType)
        {
            return actionType.GetDescription();
        }
    }
}
