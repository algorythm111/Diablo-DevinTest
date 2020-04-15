using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Utilities
{
    public class LazyEnumNameLookup<T> : Lazy<Dictionary<T, string>>
        where T : Enum
    {
        public LazyEnumNameLookup() : base(() => Enum.GetValues(typeof(T)).OfType<T>().ToDictionary(e => e, e => Enum.GetName(typeof(T), e)))
        { }
    }
}
