using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Functions;
using System;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Entities
{
    public class PersistenceHelper : IPersistenceHelper
    {
        [Transaction]
        public Expression<Func<int, string, string>> CreateNumberFormatter()
        {
            return (v, f) => OracleFunctions.F_TO_CHAR(v, f);
        }

        [Transaction]
        public Expression<Func<string, bool>> CreateRegexSelector(string pattern)
        {
            return s => OracleFunctions.F_REGEXP_INSTR(s, pattern) > 0;
        }

        [Transaction]
        public Expression<Func<string, string, string>> CreateStringConcatenator()
        {
            return (s1, s2) => OracleFunctions.F_CONCAT(s1, s2);
        }
    }
}
