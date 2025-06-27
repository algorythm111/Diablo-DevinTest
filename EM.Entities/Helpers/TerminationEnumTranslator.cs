using System;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;

namespace EM.Entities.Helpers
{
    public class TerminationEnumTranslator
    {
        public static readonly Expression<Func<string, ComplexTerminationAction?>> TerminationActionSelector =
            x =>
                x.Trim().ToUpper() == "A" ? ComplexTerminationAction.Accelerate :
                x.Trim().ToUpper() == "C" ? ComplexTerminationAction.Cancel :
                x.Trim().ToUpper() == "F" ? ComplexTerminationAction.Forfeit :
                x.Trim().ToUpper() == "7" ? ComplexTerminationAction.Prorate :
                x.Trim().ToUpper() == "V" ? ComplexTerminationAction.ContinueVest :
                default;

        [Trace]
        public static string TranslateComplexTerminationAction(ComplexTerminationAction action)
        {
            switch (action)
            {
                case ComplexTerminationAction.Accelerate: return "A";
                case ComplexTerminationAction.Cancel: return "C";
                case ComplexTerminationAction.Forfeit: return "F";
                case ComplexTerminationAction.Prorate: return "7";
                case ComplexTerminationAction.ContinueVest: return "V";
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), "Invalid complex termination action.");
            }
        }
    }
}
