using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.Tests.DataGeneration
{
    public class WarrantGenerator
    {
        private readonly ITransactionRepository _transRepo;

        public WarrantGenerator(ITransactionRepository transRepo)
        {
            _transRepo = transRepo;
        }

        public void CleanupGeneratedData(Warrant warrant, int companyId)
        {
            _transRepo.DeleteWarrant(companyId, warrant.Id);
        }

        public Warrant GenerateWarrant(EquityHolder equityHolder, Security security, decimal sharePrice = 5, decimal shares = 100)
        {
            var warrant = new Warrant
            {
                WarrantNumber = Randomizer.RandomInt(),
                UnderlyingSecurityId = security.Id,
                SharePrice = sharePrice,
                NumberOfShares = shares,
                WarrantStatus = WarrantStatus.Active,
                EquityHolder = equityHolder
            };
            var result = warrant.Save(_transRepo, equityHolder.CompanyId, 22, 0);
            warrant.Id = result.CreatedIds.First();

            return warrant;
        }

    }
}
