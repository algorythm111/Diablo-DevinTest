using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Users;

namespace EM.Tests.UI.TestBase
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
    }
}
