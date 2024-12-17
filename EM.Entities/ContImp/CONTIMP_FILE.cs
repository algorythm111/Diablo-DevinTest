using EM.Entities.Connectors;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ContImp
{
    [Table("CONTIMP_FILE")]
    public class CONTIMP_FILE
    {
        [Key]
        public decimal FILEID { get; set; }

        [StringLength(1024)]
        public string SOURCEFOLDER { get; set; }

        [StringLength(1024)]
        public string GUIDFOLDER { get; set; }

        [StringLength(256)]
        public string SOURCEFILENAME { get; set; }

        [StringLength(256)]
        public string GUIDFILENAME { get; set; }

        public decimal? FILESIZE { get; set; }

        public DateTime? FILERECEIVEDDATE { get; set; }

        public DateTime? FILELASTMODIFIEDDATE { get; set; }

        [StringLength(64)]
        public string FILEHASH { get; set; }

        public decimal? QUEUEID { get; set; }

        public decimal? STATUSID { get; set; }

        [StringLength(1024)]
        public string ERRORDETAIL { get; set; }

        public decimal? CONNECTORCOMPANYFILEID { get; set; }

        public decimal? DUPLICATEMASTERID { get; set; }

        public DateTime? FILECREATEDDATE { get; set; }

        public virtual EMS_CONNECTOR_COMPANY_FILE EMS_CONNECTOR_COMPANY_FILE { get; set; }

        public virtual CONTIMP_FILE DUPLICATE_CONTIMP_FILE { get; set; }

        public virtual CONTIMP_FILE_STATUS CONTIMP_FILE_STATUS { get; set; }

    }
}
