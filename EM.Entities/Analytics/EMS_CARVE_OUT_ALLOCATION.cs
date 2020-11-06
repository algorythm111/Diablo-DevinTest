using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics
{
    [Table("EMS_CARVE_OUT_ALLOCATION")]
    public class EMS_CARVE_OUT_ALLOCATION
    {
        [Key]
        public decimal ALLOCATIONID { get; set; }
        public decimal COMPANYID { get; set; }
        public BS__EMS_COMPANY COMPANY { get; set; }
        public decimal CARVEOUTID { get; set; }
        public EMS_CARVE_OUT CARVEOUT { get; set; }
        public decimal ALLOCATION { get; set; }
        public string ALLOCATIONNAME { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public EMS_EQUITYHOLDER EQUITYHOLDER { get; set; }
        public decimal PERCENTALLOCATED { get; set; }
        public DateTime ALLOCATIONDATE { get; set; }
        public string COMMENTDESCR { get; set; }
        public decimal CREATEDBYUSERID { get; set; }
        public BS__EMS_USER CREATEDBYUSER { get; set; }
        public DateTime CREATEDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public BS__EMS_USER LASTMODUSER { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
    }
}
