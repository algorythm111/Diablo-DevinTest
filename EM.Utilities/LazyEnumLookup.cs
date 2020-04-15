using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Utilities
{
    public class LazyEnumLookup<T> : Lazy<Dictionary<string, T>>
        where T : Enum
    {
        public LazyEnumLookup() : base(() => Enum.GetValues(typeof(T)).OfType<T>().ToDictionary(e => Enum.GetName(typeof(T), e).ToUpper()))
        { }
    }
}
