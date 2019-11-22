using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface ILongSharesLotUpdateManager
    {
        void Add(decimal companyId, decimal lotId);
        void EnqueueUpdates();
    }
}
