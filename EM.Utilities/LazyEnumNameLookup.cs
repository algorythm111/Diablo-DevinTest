using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Utilities
{
    /// <summary>
    /// This class maps an Enum to the name of the enum value (same casing)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class LazyEnumNameLookup<T> : Lazy<Dictionary<T, string>>
        where T : Enum
    {
        public LazyEnumNameLookup() : base(() => Enum.GetValues(typeof(T)).OfType<T>().ToDictionary(e => e, e => Enum.GetName(typeof(T), e)))
        { }
    }
}
