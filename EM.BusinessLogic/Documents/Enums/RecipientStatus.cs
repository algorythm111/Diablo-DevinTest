using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Enums
{
    public enum RecipientStatus
    {
        Pending = 1,
        Sent,
        Viewed,
        Completed,
        Declined,
        Error
    }
}
