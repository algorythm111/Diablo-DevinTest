using EM.Entities.Importer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Importer
{
    public class IMP_LSSALES_STAGING
    {
        public decimal RUNLOGID { get; set; }
        public string CLIENTCOMPANYID { get; set; }
        public string PARTICIPANTID { get; set; }
        public string SALEDATE { get; set; }
        public decimal NUMBEROFSHARES { get; set; }
        public decimal SALEPRICE { get; set; }
        public decimal LOTID { get; set; }
        public string RAWDATA { get; set; }
        public decimal FILERECNUM { get; set; }
        public string ERRORFLAG { get; set; }
        public RecordStatus? Status { get; set; }
        public DateTimeOffset? STATUSTIME { get; set; }
        public virtual IMP_RUNLOG IMP_RUNLOG { get; set; }
    }
}
