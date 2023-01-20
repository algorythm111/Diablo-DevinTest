using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Imports.PPTContacts.DataAccess.Models
{
    public class PPTContactsRecord
    {
        public decimal RunLogid { get; set; }
        public decimal FileRecNum { get; set; }
        public string EquityholderCode { get; set; }
        public string ContactType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public RecipientAuth AuthType { get; set; }

    }
}
