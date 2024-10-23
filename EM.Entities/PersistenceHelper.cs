using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Functions;
using System;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;

namespace EM.Entities
{
    public class PersistenceHelper : IPersistenceHelper
    {
        [Trace]
        public Expression<Func<int, string, string>> CreateNumberFormatter()
        {
            return (v, f) => OracleFunctions.F_TO_CHAR(v, f);
        }

        [Trace]
        public Expression<Func<string, bool>> CreateRegexSelector(string pattern)
        {
            return s => OracleFunctions.F_REGEXP_INSTR(s, pattern) > 0;
        }

        [Trace]
        public Expression<Func<string, string, string>> CreateStringConcatenator()
        {
            return (s1, s2) => OracleFunctions.F_CONCAT(s1, s2);
        }
    }
}
