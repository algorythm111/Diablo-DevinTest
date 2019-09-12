using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Communications
{
    public class ActivationNoticeOptionsDTO
    {
        public ActivationNoticeOptionsDTO()
        {
            ActivationNoticeTypes = new List<ActivationNoticeTypeDTO>();
            ActivationNoticeTypeTemplates = new List<ActivationNoticeTypeTemplateDTO>();
        }
        public List<ActivationNoticeTypeDTO> ActivationNoticeTypes { get; set; }
        public List<ActivationNoticeTypeTemplateDTO> ActivationNoticeTypeTemplates { get; set; }

    }
}
