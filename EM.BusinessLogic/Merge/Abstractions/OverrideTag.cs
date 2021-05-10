using System;

namespace EM.BusinessLogic.Merge.Abstractions
{
    internal class OverrideTag<T> : StringTag where T : StringTag
    {
        private readonly string value;

        public OverrideTag(string value) : base(null)
        {
            var stringTag = (StringTag)Activator.CreateInstance(typeof(T), new object[] { null });
            Keys.AddRange(stringTag.Keys);

            this.value = value;
        }

        protected override string GetValue(params string[] parameters)
        {
            return value;
        }
    }
}
