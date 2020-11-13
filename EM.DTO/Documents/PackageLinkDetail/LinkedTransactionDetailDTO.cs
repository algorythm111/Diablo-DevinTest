using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.PackageLinkDetail
{
    public class LinkedTransactionDetailDTO : EntityDetailLinkDTO
    {
        public TransactionDetailLinkDTO Transaction { get; set; }
    }
}
