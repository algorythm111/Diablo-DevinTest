using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.Entities.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IFIXService fixService;

        public OrderRepository(IFIXService fixSvc)
        {
            fixService = fixSvc;
        }

        #region Business Service layer
        #endregion

        #region Repo + infrastructure layer
        #endregion
    }
}
