using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Communications
{
    public class ActivationNoticeOptions
    {
        public ActivationNoticeOptions()
        {
            ActivationNoticeTypes = new List<ActivationNoticeType>();
            ActivationNoticeTypeTemplates = new List<ActivationNoticeTypeTemplate>();
        }
        public List<ActivationNoticeType> ActivationNoticeTypes { get; set; }
        public List<ActivationNoticeTypeTemplate> ActivationNoticeTypeTemplates { get; set; }

    }
}
