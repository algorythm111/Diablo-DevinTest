using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Functions;
using Oracle.SqlAndPlsqlParser.LocalParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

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
