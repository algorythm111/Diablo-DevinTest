using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IPersistenceHelper
    {
        Expression<Func<string, bool>> CreateRegexSelector(string pattern);
        Expression<Func<int, string, string>> CreateNumberFormatter();
        Expression<Func<string, string, string>> CreateStringConcatenator();
    }
}
