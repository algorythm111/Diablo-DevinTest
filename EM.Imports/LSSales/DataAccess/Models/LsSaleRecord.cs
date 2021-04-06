using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Imports.LSSales.DataAccess.Models
{
    public class LsSaleRecord
    {
        public string LotId { get; set; }
        public string NumberOfShares { get; set; }
        public string SalePrice { get; set; }
        public string SaleDate { get; set; }
        public decimal RunLogid { get; set; }
        public decimal FileRecNum { get; set; }
        public string ClientCompanyId { get; set; }
        public string ParticipantId { get; set; }            
    }
}
