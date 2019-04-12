using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Components
{
    [AttributeUsage(AttributeTargets.Property)]
    public class GridFieldAttribute : Attribute
    {
        public string DisplayName { get; private set; }

        public GridFieldAttribute()
        {

        }

        public GridFieldAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
