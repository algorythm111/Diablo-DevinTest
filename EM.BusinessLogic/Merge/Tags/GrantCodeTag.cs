using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantCodeTag : MergeTag
    {
        public GrantCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override bool Indexed => true;

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            if (parameters?.Length > 0)
            {
                var award = Context.Award.Value;
                var grantCode = award.GrantCodes.FirstOrDefault(x => x.ObjectKey == $"GRANTCODE{parameters[0]}");
                if (grantCode != null)
                {
                    switch (grantCode.ControlType)
                    {
                        case "text": return grantCode.ValueFromCode;
                        case "checkbox": return grantCode.CheckboxValueFromCode ? "YES" : "NO";
                    }
                }
            }

            return null;
        }
    }
}
