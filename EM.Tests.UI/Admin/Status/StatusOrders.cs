using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.Administration.Status.Orders;

namespace EM.Tests.UI.Admin.Status
{
    public class StatusOrders : BaseDiabloTest
    {
        [Test]
        public void StatusOrdersPageLoads_TC16316()
        {
            Orders.Load();
        }

        [Test]
        public void StatusOrdersColumns_TC18952()
        {
            var expectedColumnTitles = new[] {
                Orders.Column.Broker,
                Orders.Column.ClientExerciseId,
                Orders.Column.OrderSeqNum,
                Orders.Column.FixOrderId,
                Orders.Column.ExerciseSeqNum,
                Orders.Column.Name,
                Orders.Column.ParticipantId,
                Orders.Column.ExerciseDate,
                Orders.Column.SharesExercised,
                Orders.Column.SharesRequested,
                Orders.Column.OrderActionType,
                Orders.Column.OrderStatus,
                Orders.Column.ExerciseStatus,
                Orders.Column.LastStatusUpdate,
                Orders.Column.OrderCancellationReason
            };

            var ordersColumnsModal = Orders.Load().Grid.CustomizeColumns();
            var columnTitles = ordersColumnsModal.VisibleAvailableColumns.Concat(ordersColumnsModal.VisibleSelectedColumns);
            Assert.That(columnTitles, Is.SupersetOf(expectedColumnTitles));
        }
    }
}
