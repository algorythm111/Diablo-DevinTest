using System;
using System.Reflection;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class ReflectionHelper
    {

        /// <summary>
        /// Returns a property value.  Handles flat properties as well as nested properties since reflection does not do this by default.
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"><paramref name="property"/> is <c>null</c> or an empty <see cref="string"/>.</exception>
        [Trace]
        public static Object GetPropertyValue(Object obj, String property)
        {
            if (string.IsNullOrWhiteSpace(property))
            {
                throw new ArgumentException("Unable to parse null or blank property ", property);
            }

            foreach (String part in property.Split('.'))
            {
                if (obj == null) { throw new ArgumentException("Property does not exist ", property); }

                Type type = obj.GetType();
                PropertyInfo info = type.GetProperty(part);
                if (info == null) { throw new ArgumentException("Property does not exist ", property); }

                obj = info.GetValue(obj, null);
            }

            return obj;
        }
    }
}
