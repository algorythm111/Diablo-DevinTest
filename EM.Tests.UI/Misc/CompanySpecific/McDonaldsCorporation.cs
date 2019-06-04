using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class McDonaldsCorporation : BaseDiabloTest
    {
        public McDonaldsCorporation() : base(LoginRole.StockOptionAdmin, true, "McDonald's Corporation", 154202)
        {
        }

        [Test]
        [Priority(2)]
        public void ScrollGrantList_TC22933()
        {
            GrantsList.Load();
            GrantsList.FilterByGrantType(AwardType.PSUM);
            GrantsList.Grid.SortBy(GrantsList.Column.GrantNumber, SortMode.Ascending);

            var filters = new Dictionary<string, List<string>> { { "awardType", new List<string> { "PSUM" } } };
            var awardNumbers = ApiClient.GetAllAwards(filters).Select(a => a.AwardNumber).OrderBy(x => x);

            var awardNumbersInGrid = new HashSet<string>();
            do
            {
                awardNumbersInGrid.UnionWith(GrantsList.Grid.GetColumn(GrantsList.Column.GrantNumber));
            }
            while (GrantsList.Grid.ScrollToBottom());

            Assert.That(awardNumbersInGrid, Does.Contain(awardNumbers.First()));
            Assert.That(awardNumbersInGrid, Does.Contain(awardNumbers.Last()));
            Assert.That(awardNumbersInGrid, Is.SubsetOf(awardNumbers));
            Assert.That(awardNumbersInGrid.Count(), Is.GreaterThan(200));
        }

        [Test]
        [Priority(2)]
        public void ScrollPerformanceAwardsFilteredByVestingDate_TC22933()
        {
            var vestingDateFrom = new DateTime(2021, 1, 1);
            var vestingDateTo = new DateTime(2022, 1, 1);
            var vestingDateFilter = new DateTime(2021, 2, 19);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.EnterFromVestBeginDate(vestingDateFrom);
            ProcessPerformanceEvents.EnterToVestBeginDate(vestingDateTo);
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.Grid.ScrollToCenter();
            ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.VestingDate, DiabloHelper.Date(vestingDateFilter), DiabloHelper.Date(vestingDateFilter));

            var awardNumbersInGrid = new HashSet<string>();
            do
            {
                awardNumbersInGrid.UnionWith(ProcessPerformanceEvents.Grid.GetColumn(ProcessPerformanceEvents.Column.GrantNumber));
            }
            while (GrantsList.Grid.ScrollDown());

            Assert.That(awardNumbersInGrid.Count(), Is.GreaterThan(100));
        }

        [Test]
        [Priority(1)]
        public void SortGrantListByType_TC30256()
        {
            GrantsList.Load();
            GrantsList.FilterReset();

            GrantsList.Grid.SortBy(GrantsList.Column.GrantType, SortMode.Ascending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType), Is.Ordered.Ascending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType).First(), Is.EqualTo("NQSO"));

            GrantsList.Grid.SortBy(GrantsList.Column.GrantType, SortMode.Descending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType), Is.Ordered.Descending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType).First(), Is.EqualTo("RSU"));

            GrantsList.Grid.SortBy(GrantsList.Column.GrantType, SortMode.Ascending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType), Is.Ordered.Ascending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType).First(), Is.EqualTo("NQSO"));

            GrantsList.Grid.SortBy(GrantsList.Column.GrantType, SortMode.Descending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType), Is.Ordered.Descending);
            Assert.That(GrantsList.Grid.GetColumn(GrantsList.Column.GrantType).First(), Is.EqualTo("RSU"));
        }

        [Test]
        [Priority(2)]
        public void GrantListHeadersShouldRemainVisibleWhenScrollingDown_TC42661()
        {
            GrantsList.Load();
            GrantsList.FilterReset();
            //Assert.That(GrantsList.Grid.TotalCount, Is.GreaterThanOrEqualTo(200));

            GrantsList.Grid.ScrollToBottom();
            Assert.That(GrantsList.Grid.HeaderVisibleInViewport, Does.Contain(GrantsList.Column.ParticipantId));
        }

        [Test]
        [Priority(2)]
        public void FilteringParticipantsWhenCreatingWarrant_TC42662()
        {
            NewWarrant.Load();
            NewWarrant.Grid.FilterReset();
            NewWarrant.Grid.SortBy(NewWarrantSelectSecurityOwner.Column.ParticipantsId, SortMode.Descending);
            var equityHolderCode1 = NewWarrant.Grid.GetColumn(NewWarrantSelectSecurityOwner.Column.ParticipantsId).First();
            NewWarrant.Grid.SortBy(NewWarrantSelectSecurityOwner.Column.ParticipantsId, SortMode.Ascending);
            var equityHolderCode2 = NewWarrant.Grid.GetColumn(NewWarrantSelectSecurityOwner.Column.ParticipantsId).First();

            NewWarrant.Reload();
            NewWarrant.Grid.FilterReset(NewWarrantSelectSecurityOwner.Column.ParticipantsId, equityHolderCode1);
            Assert.That(NewWarrant.Grid.GetColumn(NewWarrantSelectSecurityOwner.Column.ParticipantsId),
                Does.Contain(equityHolderCode1));

            NewWarrant.Grid.FilterReset(NewWarrantSelectSecurityOwner.Column.ParticipantsId, equityHolderCode2);
            Assert.That(NewWarrant.Grid.GetColumn(NewWarrantSelectSecurityOwner.Column.ParticipantsId),
                Does.Contain(equityHolderCode2));
        }

        [Test]
        [Priority(2)]
        public void FilteringParticipantsWhenCreatingIssuance_TC42662()
        {
            NewSecurityTransactionOwner.Load();
            NewWarrant.Grid.FilterReset();
            NewWarrant.Grid.SortBy(NewSecurityTransactionOwner.Column.ParticipantId, SortMode.Descending);
            var equityHolderCode1 = NewWarrant.Grid.GetColumn(NewSecurityTransactionOwner.Column.ParticipantId).First();
            NewWarrant.Grid.SortBy(NewSecurityTransactionOwner.Column.ParticipantId, SortMode.Ascending);
            var equityHolderCode2 = NewWarrant.Grid.GetColumn(NewSecurityTransactionOwner.Column.ParticipantId).First();

            NewWarrant.Reload();
            NewWarrant.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, equityHolderCode1);
            Assert.That(NewWarrant.Grid.GetColumn(NewSecurityTransactionOwner.Column.ParticipantId),
                Does.Contain(equityHolderCode1));

            NewWarrant.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, equityHolderCode2);
            Assert.That(NewWarrant.Grid.GetColumn(NewSecurityTransactionOwner.Column.ParticipantId),
                Does.Contain(equityHolderCode2));
        }
    }
}
