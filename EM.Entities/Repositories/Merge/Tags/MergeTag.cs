using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public abstract class MergeTag
    {
        // [[FirstNAME]], [[FULLNAME]]
        // [[Partner:PhoneNumberStockPlanServicesTeam|800-598-2635]]
        // [[HexToken:64:2:444|#]], [[DigitToken:6|#]]

        public List<string> Keys { get; } = new List<string>();

        protected MergeContext Context;

        public MergeTag(MergeContext mergeContext, params string[] keys)
        {
            this.Context = mergeContext;

            Keys.AddRange(keys);

            if (!Keys.Any())
            {
                var key = this.GetType().Name;

                if (key.EndsWith("Tag"))
                {
                    key = key.Substring(0, key.Length - 3);
                }

                Keys.Add(key);
            }
        }

        public abstract string GetValue(params string[] parameters);

        public virtual bool Indexed { get; } = false;


    }
}
