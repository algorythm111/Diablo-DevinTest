using Datadog.Trace.Annotations;
using EM.BusinessLogic.CustomImport.Enums;
using System;

namespace EM.Entities.Helpers
{
    public static class CustomImportEnumTranslator
    {
        [Trace]
        public static ActionType TranslateActionType(string code)
        {
            switch (code)
            {
                case "A":
                    return ActionType.ImportIfNoErrors;
                case "S":
                    return ActionType.ImportSkipErrors;
                case "V":
                    return ActionType.Validate;
                default:
                    throw new ArgumentException("Could not translate {code} to ActionType", code);
            }
        }

        [Trace]
        public static string TranslateActionType(ActionType code)
        {
            switch (code)
            {
                case ActionType.ImportIfNoErrors:
                    return "A";
                case ActionType.ImportSkipErrors:
                    return "S";
                case ActionType.Validate:
                    return "V";
                default:
                    throw new ArgumentException("Could not translate ActionType enum to code");
            }
        }
    }
}
