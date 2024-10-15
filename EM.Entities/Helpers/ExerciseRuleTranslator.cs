using System;
using EM.BusinessLogic.Companies.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class ExerciseRuleTranslator
    {
        [Trace]
        public static ExerciseRule TranslateExerciseRule(string code, bool useOracleCode = true)
        {
            if (useOracleCode)
            { 
                if (code.ToUpper().Trim() == "N") return ExerciseRule.SetExerciseDateNextToExchangeOpenDate;
                if (code.ToUpper().Trim() == "C") return ExerciseRule.AllowExerciseOnCurrentDate;
                throw new ArgumentException("Cannot translate " + code + " to a ExerciseRule enum");
            }
            else
            {
                {
                    if (code.ToLower().Trim() == "allowexerciseoncurrentdate") return ExerciseRule.AllowExerciseOnCurrentDate;
                    if (code.ToLower().Trim() == "setexercisedatenexttoexchangeopendate") return ExerciseRule.SetExerciseDateNextToExchangeOpenDate;
                    throw new ArgumentException("Cannot translate " + code + " to a ExerciseRule enum");
                }
            }
        }

        [Trace]
        public static string TranslateExerciseRule(ExerciseRule code, bool useOracleCode = true)
        {
            if (useOracleCode)
            { 
                if (code == ExerciseRule.SetExerciseDateNextToExchangeOpenDate) return "N";
                if (code == ExerciseRule.AllowExerciseOnCurrentDate) return "C";
                return "Y";
            }
            else
            {
                {
                    if (code == ExerciseRule.SetExerciseDateNextToExchangeOpenDate) return "setexercisedatenexttoexchangeopendate";
                    if (code == ExerciseRule.AllowExerciseOnCurrentDate) return "allowexerciseoncurrentdate";
                    throw new ArgumentException("Cannot translate " + code + " to a ExerciseRule enum");
                }
            }
        }
    }
}
