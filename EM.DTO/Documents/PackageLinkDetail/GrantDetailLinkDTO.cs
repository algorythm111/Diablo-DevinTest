using EM.DTO.Documents.PackageLinkDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class GrantDetailLinkDTO : EntityDetailLinkDTO
    {
        public LinkedGrantDetailDTO Grant { get; set; }
    }
}
