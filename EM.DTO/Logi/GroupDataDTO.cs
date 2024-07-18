
using EM.DTO.LOGI;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class GroupDataDTO
    {
        public string Name { get; set; }

        public string Id { get; }

        public string DisplayName { get; set; }


        public string AllowedIPAddresses { get; set; }

        public DateTime? CreatedTime { get; set; }

        public string CultureName { get; set; }

        public IList<CustomAttributeDTO> CustomAttributes { get; }

        public string Description { get; set; }

        public string ProjectId { get; set; }

        public IList<Guid> GrantedApplicationPrivilegeIds { get; }

        public GroupKindDTO GroupKind { get; set; }

        public SeatKindDTO SeatKind { get; set; }
            
        public string TeanantId { get; set; }

        public string TeanantName { get; set; }

        public string TimeZone { get; set; }


    }
}
