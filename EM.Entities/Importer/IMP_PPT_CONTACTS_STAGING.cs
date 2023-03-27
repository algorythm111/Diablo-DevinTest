using EM.Entities.Importer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Importer
{
    public class IMP_PPT_CONTACTS_STAGING
    {
        public decimal RUNLOGID { get; set; }
        public decimal FILERECNUM { get; set; }
        public string EQUITYHOLDERCODE { get; set; }
        public string CONTACTTYPE { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string PHONE { get; set; }
        public string EMAIL { get; set; }
        public string AUTHTYPE { get; set; }
        public RecordStatus? Status { get; set; }
        public DateTimeOffset? STATUSTIME { get; set; }
        public virtual IMP_RUNLOG IMP_RUNLOG { get; set; }

    }
}
