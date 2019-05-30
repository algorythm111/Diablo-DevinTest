using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class EquityTransactionsDelete : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void EquityTransactionsMultipleDeleteFromListPage_TC24328()
        {
            int numberOfExercises = 3;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            for (int i = 0; i < numberOfExercises; i++)
            {
                var award = AwardFactory.CreateNQSO(equityHolder.Id);
                award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
                var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
                ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess();
            }

            var grid = EquityTransactionsList.Load().Grid;
            grid.FilterReset(EquityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            var selected = grid.SelectAllWhereEquals(EquityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(selected, Is.EqualTo(numberOfExercises));
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            grid = EquityTransactionsList.Load().Grid;
            grid.FilterReset(EquityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(grid.Count, Is.EqualTo(0));
        }
    }
}
