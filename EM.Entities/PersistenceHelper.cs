using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Functions;
using System;
using System.Linq.Expressions;

namespace EM.Entities
{
    public class PersistenceHelper : IPersistenceHelper
    {
        public Expression<Func<string, bool>> CreateRegexSelector(string pattern)
        {
            return s => OracleFunctions.F_REGEXP_INSTR(s, pattern) > 0;
        }
    }
}
