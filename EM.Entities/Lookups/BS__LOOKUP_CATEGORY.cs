using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Lookups
{
    [Table("BS__LOOKUP_CATEGORY")]
    public partial class BS__LOOKUP_CATEGORY
    {
        public BS__LOOKUP_CATEGORY()
        {
            BS__COMPANY_LOOKUP_CATEGORY = new HashSet<BS__COMPANY_LOOKUP_CATEGORY>();
            EMS_EQUITYHOLDER_LOOKUP_CATEG = new HashSet<EMS_EQUITYHOLDER_LOOKUP_CATEG>();
            BS__LOOKUP_VALUE_CATALOG = new HashSet<BS__LOOKUP_VALUE_CATALOG>();
            EMS_LOOKUP_CATEGORY_TYPE = new HashSet<EMS_LOOKUP_CATEGORY_TYPE>();
            BS__LOOKUP_VALUE = new HashSet<BS__LOOKUP_VALUE>();
            BS__LOOKUP_CATEGORY1 = new HashSet<BS__LOOKUP_CATEGORY>();
        }

        [Key]
        public decimal LOOKUPCATEGORYID { get; set; }

        [StringLength(100)]
        public string LOOKUPCATEGORY { get; set; }

        [Required]
        [StringLength(1)]
        public string COMPANYSPECIFICFLAG { get; set; }

        public decimal? PARENTCATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<BS__COMPANY_LOOKUP_CATEGORY> BS__COMPANY_LOOKUP_CATEGORY { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_LOOKUP_CATEG> EMS_EQUITYHOLDER_LOOKUP_CATEG { get; set; }

        public virtual ICollection<BS__LOOKUP_VALUE_CATALOG> BS__LOOKUP_VALUE_CATALOG { get; set; }

        public virtual ICollection<EMS_LOOKUP_CATEGORY_TYPE> EMS_LOOKUP_CATEGORY_TYPE { get; set; }

        public virtual ICollection<BS__LOOKUP_VALUE> BS__LOOKUP_VALUE { get; set; }

        public virtual ICollection<BS__LOOKUP_CATEGORY> BS__LOOKUP_CATEGORY1 { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY2 { get; set; }
    }
}
