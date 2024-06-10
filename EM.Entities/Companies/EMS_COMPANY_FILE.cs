using EM.Entities.Brokers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_FILE")]
    public partial class EMS_COMPANY_FILE
    {
        [Key]
        public decimal FILEID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal TYPEID { get; set; }

        [StringLength(4000)]
        public string DESCR { get; set; }

        [StringLength(300)]
        public string FILENAME { get; set; }

        [StringLength(100)]
        public string CONTENTTYPE { get; set; }

        public decimal? FILESIZE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_COMPANY_FILE_DATA EMS_COMPANY_FILE_DATA { get; set; }

        public virtual EMS_COMPANY_FILE_TYPE EMS_COMPANY_FILE_TYPE { get; set; }
    }
}
