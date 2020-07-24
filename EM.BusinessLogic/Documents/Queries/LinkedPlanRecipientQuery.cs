using EM.BusinessLogic.Plans.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedPlanRecipientQuery : LinkedAwardRecipientQuery
    {
        public PlanQuery PlanQuery { get; set; }
    }
}
