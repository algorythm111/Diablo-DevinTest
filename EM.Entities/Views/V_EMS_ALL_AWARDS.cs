using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Views
{
    public class V_EMS_ALL_AWARDS
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }
        [Key]
        [Column(Order = 1)]
        public decimal GRANTID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }
        [StringLength(1)]
        public string AWARDTYPE { get; set; }
        public string GRANTNUMBER { get; set; }
        public decimal? GRANTACTIONSTATUSCODE { get; set; }
        public string GRANTACTIONSTATUS { get; set; }
        public DateTime? GRANTACTIONCHANGEDATETIME { get; set; }
        public string GRANTTYPE { get; set; }
        public DateTime? GRANTDATE { get; set; }
        public decimal? SHARESGRANTED { get; set; }
        public decimal? EXERCISEPRICE { get; set; }
        public decimal? MARKETPRICEATAWARD { get; set; }
        [StringLength(1)]
        public string STATUS { get; set; }
        public string STATUSDISP { get; set; }
        public DateTime? VESTINGSTARTDATE { get; set; }
        public DateTime? VESTINGSTOPDATE { get; set; }
        [StringLength(1)]
        public string SHOWPENDINGONPARTICIPANTPORTAL { get; set; }
        public decimal? VESTINGSCHEDULEID { get; set; }
        public DateTime? GRANTEXPIRATION { get; set; }
        public string CANEARLYEXERCISE { get; set; }
        public string GRANTACCEPTED { get; set; }
        public string ACCEPTANCEREQUIRED { get; set; }
        public string VESTINGSCHEDULE { get; set; }
        public string STOCKOPTIONPLANNAME { get; set; }
        public decimal? STOCKOPTIONPLANID { get; set; }
        public decimal? GRANTACTIONSETUPCODE { get; set; }
        public decimal? GRANTPACKAGECODEID { get; set; }
        public string GRANTPACKAGE { get; set; }
        public decimal? SECURITYID { get; set; }
        public DateTime? EXPIRATIONDATE { get; set; }
        public DateTime? CANCELLATIONDATE { get; set; }
        public DateTime? SHARESEXPIREDDATE { get; set; }
        public string ISOEXERCISETAXEDASNQSOFLAG { get; set; }

    }
}
