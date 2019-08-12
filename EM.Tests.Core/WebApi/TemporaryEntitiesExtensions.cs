using System.Linq;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Users;
using EM.Tests.Core.Factory;

namespace EM.Tests.Core.WebApi
{
    public static class TemporaryEntitiesExtensions
    {
        /// <summary>
        /// Create Equity Holder and change user password to be able to log into Participant Portal
        /// </summary>
        /// <param name="temporaryEntities"></param>
        /// <param name="equityHolder"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public static UserAccount CreatePortalUser(this TemporaryEntities temporaryEntities, EquityHolder equityHolder, string newPassword = "Password!23")
        {
            equityHolder.Id = temporaryEntities.CreateEquityHolder(equityHolder);
            var account = temporaryEntities.ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            temporaryEntities.ApiClient.ChangeUserPassword(account.LoginId, account.Password, newPassword);
            account.Password = newPassword;
            return account;
        }

        public static int CreateTaxItemAndSaveTransactions(this TemporaryEntities temporaryEntities, TaxItem taxItem)
        {
            taxItem.Id = temporaryEntities.CreateTaxItem(taxItem);

            //add tax item to transactions
            var transactions = temporaryEntities.ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            temporaryEntities.ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            return taxItem.Id;
        }

        public static int CreateTaxItemForTransactionType(this TemporaryEntities temporaryEntities, TaxItem taxItem, string transactionTypeCode)
        {
            taxItem.Id = temporaryEntities.CreateTaxItem(taxItem);

            var transactions = temporaryEntities.ApiClient.GetTaxItemTransactions();
            transactions.Single(x => x.TransactionTypeCode == transactionTypeCode).TaxItems.Add(taxItem);
            temporaryEntities.ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            return taxItem.Id;
        }

        public static ESPPEnrollmentPeriod CreateUpcomingOfferingPeriodWithEnrollmentPeriod(this TemporaryEntities temporaryEntities, ESPPPlan plan, ESPPOfferingPeriod offeringPeriod)
        {
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod2.BeginDate = offeringPeriod.EndDate.Value.AddMonths(1);
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = temporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2);
            enrollmentPeriod2.Id = temporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            return enrollmentPeriod2;
        }
    }
}
