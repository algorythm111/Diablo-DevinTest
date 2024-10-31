using EM.BusinessLogic.Reports.Enums;
using System;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class StateEnumTranslator
    {
        [Trace]
        public static State TranslateState(string inState)
        {
            var state = inState;
            if (state.ToUpper().Trim() == "Active") return State.A;
            if (state.ToUpper().Trim() == "A") return State.A;
            if (state.ToUpper().Trim() == "Suspended") return State.S;
            if (state.ToUpper().Trim() == "S") return State.S;
            throw new ArgumentException("Unsupported value for " + state);
        }

        [Trace]
        public static string TranslateState(State inState)
        {
            var state = inState;
            if (state == State.A) return "A";
            if (state == State.S) return "S";
            throw new ArgumentException("Unsupported value for " + state);
        }

    }
}
