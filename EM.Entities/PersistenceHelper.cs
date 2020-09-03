using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Functions;
using System;
using System.Linq.Expressions;

namespace EM.Entities
{
    public class PersistenceHelper : IPersistenceHelper
    {
        public Expression<Func<int, string, string>> CreateNumberFormatter()
        {
            return (v, f) => OracleFunctions.F_TO_CHAR(v, f);
        }

        public Expression<Func<string, bool>> CreateRegexSelector(string pattern)
        {
            return s => OracleFunctions.F_REGEXP_INSTR(s, pattern) > 0;
        }

        public Expression<Func<string, string, string>> CreateStringConcatenator()
        {
            return (s1, s2) => OracleFunctions.F_CONCAT(s1, s2);
        }
    }
}
