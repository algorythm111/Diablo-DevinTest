using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Companies
{

    /// <summary>
    /// Company Contact (Dummy dto until implementation to create/get contacts
    /// </summary>
    public class ContactDTO
    {
        public int Id { get;  set; }
        public string Name { get;  set; }
        public string ParticipantId { get;  set; }
        public string Title { get;  set; }
        public string DistributionGroups { get;  set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTimeOffset LastModifiedDate { get; set; }
    }
}
