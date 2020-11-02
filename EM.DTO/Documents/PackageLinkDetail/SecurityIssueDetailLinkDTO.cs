using EM.DTO.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.PackageLinkDetail
{
    public class SecurityIssueDetailLinkDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public SecurityTransactionDTO SecurityIssue { get; set; }
    }
}
