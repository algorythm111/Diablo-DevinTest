using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;
using EM.Entities.Lookups;

namespace EM.Entities.Taxes
{
    [Table("EMS_TAX_ITEM")]
    public partial class EMS_TAX_ITEM
    {
        public EMS_TAX_ITEM()
        {
            EMS_TAX_ITEM_DETAIL = new HashSet<EMS_TAX_ITEM_DETAIL>();
            EMS_TAX_ITEM_TRANSACTIONS = new HashSet<EMS_TAX_ITEM_TRANSACTIONS>();
            EMS_TAX_ITEM_WITHHOLDING = new HashSet<EMS_TAX_ITEM_WITHHOLDING>();
            EMS_TRANSACTION_TAX_LIST = new HashSet<EMS_TRANSACTION_TAX_LIST>();
        }

        [Key]
        public decimal TAXITEMID { get; set; }

        [Required]
        [StringLength(200)]
        public string ITEMNAME { get; set; }

        [StringLength(25)]
        public string ITEMCODE { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? COUNTRYLOOKUPID { get; set; }

        public decimal? STATEORPROVINCELOOKUPID { get; set; }

        public decimal? DISTRICTORREGIONLOOKUPID { get; set; }

        [StringLength(100)]
        public string CITY { get; set; }

        public decimal? MINYTDCOMP { get; set; }

        public decimal? MAXYTDCOMP { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(4)]
        public string APPLYTO { get; set; }

        [Required]
        [StringLength(5)]
        public string ROUNDING { get; set; }

        public decimal PRECISION { get; set; }

        [Required]
        [StringLength(1)]
        public string FICAMEDICAREFLAG { get; set; }

        [StringLength(1)]
        public string DEFAULTTAXITEMFLAG { get; set; }

        [StringLength(1)]
        public string DEFAULTTAXITEMRESIDUALFLAG { get; set; }
        

        public decimal? BROKERJURISDICTIONID { get; set; }

        [ForeignKey(nameof(TaxType))]
        public decimal? TAXTYPELOOKUPID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        /// <summary>
        /// Country
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        /// <summary>
        /// DISTRICT OR REGION 
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE1 { get; set; }

        /// <summary>
        /// STATE OR PROVINCE
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE2 { get; set; }

        public virtual BS__LOOKUP_VALUE TaxType { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_DETAIL> EMS_TAX_ITEM_DETAIL { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_TRANSACTIONS> EMS_TAX_ITEM_TRANSACTIONS { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_WITHHOLDING> EMS_TAX_ITEM_WITHHOLDING { get; set; }

        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST { get; set; }

        [InverseProperty(nameof(EMS_TAX_ITEM_GROUP.EMS_TAX_ITEM))]
        public virtual ICollection<EMS_TAX_ITEM_GROUP> TaxGroups { get; set; } = new HashSet<EMS_TAX_ITEM_GROUP>();
    }
}
