using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace EM.DTO
{
    public class MaskAttribute : Attribute
    {
        public MaskableProperty PropertyName { get; set; }
    }

    public enum MaskableProperty
    {
        FirstName = 0, LastName = 1
    }

    public class MaskingHelper
    {
        public object Mask<T>(T value)
        {
            //if (value is IList)
            //{
            //    MaskList<T>(value);
            //}
            //else
            //{
            //    MaskObject(value);
            //}

            MaskObject(value);
            return value;
        }

        private void MaskObject<T>(T value)
        {
            PropertyInfo[] properties = value.GetType().GetProperties();
            
            foreach (var propertyInfo in properties)
            {
                object[] attribute = propertyInfo.GetCustomAttributes(typeof(MaskAttribute), true);
                if (attribute.Length > 0)
                {
                    MaskAttribute myAttribute = (MaskAttribute)attribute[0];
                    int propertyValue = (int)myAttribute.PropertyName;

                    //checked if masked

                    // mask if masking is set.
                    var target = propertyInfo.GetValue(value).ToString();
                    propertyInfo.SetValue(value, target.Substring(1, 2));
                }
            }
        }
    }
}
