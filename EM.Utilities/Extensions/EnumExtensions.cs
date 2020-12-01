using System;
using System.ComponentModel;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class EnumExtensions
    {
        [Transaction]
        public static string GetDescription(this Enum element)
        {
            var type = element.GetType();
            var memberInfo = type.GetMember(element.ToString());
            if (memberInfo.Any())
            {
                var attributes = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attributes.Any())
                {
                    return ((DescriptionAttribute)attributes[0]).Description;
                }
            }
            return element.ToString();
        }

        [Transaction]
        public static T GetValueFromDescription<T>(this string description)
        {
            var type = typeof(T);
            if (!type.IsEnum) throw new InvalidOperationException();
            foreach (var field in type.GetFields())
            {
                var attribute = Attribute.GetCustomAttribute(field,
                    typeof(DescriptionAttribute)) as DescriptionAttribute;
                if (attribute != null)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name.Equals(description, StringComparison.CurrentCultureIgnoreCase))
                        return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException(typeof(T).FullName + " not found: ", description == null ? "null" : description);
        }

        [Transaction]
        public static T? GetNullableValueFromDescription<T>(this string description)
            where T : struct
        {
            if (string.IsNullOrEmpty(description))
                return null;
            else
                return description.GetValueFromDescription<T>();
        }

        [Transaction]
        public static T EnumParse<T>(this string value) where T : Enum
        {
            return (T)Enum.Parse(typeof(T), value);
        }
    }
}
