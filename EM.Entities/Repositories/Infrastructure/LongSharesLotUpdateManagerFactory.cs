using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Infrastructure
{
    public class LongSharesLotUpdateManagerFactory : ILongSharesLotUpdateManagerFactory
    {
        public ILongSharesLotUpdateManager CreateLotUpdateManager()
        {
            return new LongSharesLotUpdateManager();
        }
    }
}
