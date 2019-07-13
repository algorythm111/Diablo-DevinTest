using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Status
{
    [Category(TestCategory.Unstable)] // [Ignore("Not implemented")]
    public class Orders : BaseDiabloTest
    {
        /// <summary>
        /// Admin | Status | Integrations
        /// 
        /// Admin | Status	
        /// Click Orders Tab
        /// Select Order
        ///  * Modal Pops up with Order Detail
        /// Verify Read Only Fields 
        ///  * Since this data is furnished to a broker it can not be changed, verify all fields are read only.
        /// </summary>
        [Test]
        [Priority(3)]
        public void OrderDetailsFieldsAreAllReadOnlyTest_TC18048()
        {
            Orders.Load();
            // Open first order from the list
            // Assert fields read-only
        }

        /// <summary>
        /// Administration | Order (Fix Orders) Details List Page
        /// 
        /// Admin > Status
        /// Navigate to Orders Page
        /// Check that data matches date when using Legacy Code 
        /// 
        /// Legacy code data = Diablo Code Data
        /// </summary>
        [Test]
        [Priority(3)]
        // Bug:  Pending update on #4 from http://wiki.easiadmin.local/display/EPAT/Functional+Issues+List
        public void OrderDetailsLegacyDataComparisonTest_TC18049()
        {
            Orders.Load();
            /*
            const string strBlank = "";
            _ordersPage.Open();
            var orderDetail = _ordersPage.OpenOrderDetails(1);

            // General Information
            Assert.Equal(strBlank, orderDetail.AccountNumber.Value());    // UX = "*******" Legacy = ""
            Assert.Equal("IBM", orderDetail.Ticker.Value());
            Assert.Equal(strBlank, orderDetail.BrokerageFirm.Value());
            Assert.Equal(strBlank, orderDetail.BranchId.Value());
            Assert.Equal(strBlank, orderDetail.FinancialAdvisor.Value());
            Assert.Equal(strBlank, orderDetail.AdvisorPhoneNumber.Value());

            // Order Information
            Assert.Equal("1", orderDetail.OrderSequenceNumber.Value());
            Assert.Equal(strBlank, orderDetail.BrokersOrderNumber.Value());
            Assert.Equal("N/A", orderDetail.OrderType.Value()); // Non-Market Sale in UX
            Assert.Equal("P  :   FIX Order Pending", orderDetail.OrderStatus.Value()); // Pending in UX
            Assert.Equal("100", orderDetail.SharesInOrder.Value());
            Assert.Equal(strBlank, orderDetail.SalePrice.Value());
            Assert.Equal("No", orderDetail.Form144Filed.Value()); // Correct: Empty checkbox in Legacy
            Assert.Equal("No", orderDetail.Transaction10B51.Value()); //Correct: Empty checkbox in legacy
            Assert.Equal("SELLMARKET", orderDetail.LimitOrderType.Value()); // Non-Market Sale in UX
            Assert.Equal("$0.00", orderDetail.LimitPriceRequested.Value());  // Blank in UX
            Assert.Equal("2/2/2011", orderDetail.LimitOrderExpirationDate.Value()); // Formatted differently in UX

            // Grant Information 
            Assert.Equal(strBlank, orderDetail.GrantNumber.Value());
            Assert.Equal(strBlank, orderDetail.GrantDate.Value());
            Assert.Equal(strBlank, orderDetail.GrantType.Value());
            Assert.Equal(strBlank, orderDetail.GrantPrice.Value());

            // Exercise Information
            Assert.Equal(strBlank, orderDetail.ExercisedShares.Value());
            Assert.Equal(strBlank, orderDetail.ExerciseDate.Value());
            Assert.Equal(strBlank, orderDetail.ExerciseSequenceNumber.Value()); // 0 in UX
            Assert.Equal(strBlank, orderDetail.ClientExerciseId.Value());
            Assert.Equal(strBlank, orderDetail.ExerciseStatus.Value());
            Assert.Equal(StockOptionExercisePaymentMethodsL.FromAccount, orderDetail.ShareProceeds.Value());
            Assert.Equal(StockOptionExercisePaymentMethodsL.FromAccount, orderDetail.CashProceeds.Value());

            // Audit Information
            Assert.Equal("ABCC Sample Company", orderDetail.CompanyName.Value());
            Assert.Equal("Leno, Jay", orderDetail.EquityHolderName.Value());
            Assert.Equal(strBlank, orderDetail.BrokerName.Value());
            Assert.Equal(strBlank, orderDetail.AdvisorName.Value());
            Assert.Equal(strBlank, orderDetail.ProfessionalDesignation.Value());
            Assert.Equal("PROCEEDS", orderDetail.GrantPricePaymentMethod.Value()); // Proceeds in UX
            Assert.Equal("PROCEEDS", orderDetail.TaxPaymentMethod.Value()); // Sell All in UX
            Assert.Equal("SA", orderDetail.ShareElection.Value()); // Allow Tax Payment method of \"From Sale Proceeds\" in UX
            Assert.Equal("666577", orderDetail.FirstElectedUserId.Value());
            Assert.Equal("2", orderDetail.FirstElectedRoleId.Value());
            Assert.Equal("2/2/2011", orderDetail.FirstElectedSaveDate.Value()); // Formatted differently in UX
            Assert.Equal("N/A", orderDetail.Action.Value()); // Non-Market Sale in UX
            Assert.Equal("2/2/2011 3:51:57 PM", orderDetail.LastUpdated.Value()); // Formatted differently in UX
            Assert.Equal(strBlank, orderDetail.BrokerStatus.Value());
            Assert.Equal(strBlank, orderDetail.BrokerMessage.Value());
            Assert.Equal(strBlank, orderDetail.FixOrderNumber.Value()); // 0 in UX
            Assert.Equal("2/2/2011", orderDetail.OrderElectionDate.Value());  // Formatted differently in UX
            Assert.Equal("N/A", orderDetail.CurrentOrderElection.Value()); //Non-Market Sale in UX
            Assert.Equal("2/2/2011", orderDetail.OrderChangeDate.Value()); // Formatted differently in UX
            Assert.Equal("100", orderDetail.RequestedShares.Value());
            Assert.Equal(strBlank, orderDetail.OrderComments.Value());

            orderDetail.CloseOrderDetail();
            _ordersPage.OpenDashboard();
            */
        }

        /// <summary>
        /// Admin | Status - Orders Column Selection
        /// 
        /// Admin | Status	
        /// Navigate to Orders
        /// Open Columns Modal  
        /// * Not MVP
        /// Add Brokers and Advisor Columns click OK
        /// * Brokers and Advisor Columns now show in List
        /// re-open Columns Modal > Click Reset 
        /// * Brokers and Advisor Columns do not show in List.
        /// Sort by Order Seq Number 
        /// * Sort appears by Order SEQ Number
        /// Sort by Exercise Date 
        /// * Order now sorts by Exercise Date.
        /// </summary>
        [Test]
        [Priority(4)]
        public void OrdersListColumnSortTest_TC18050()
        {
            Orders.Load();
            // reset columns
            // Sort by each column
            // Assert sorting

        }

        /// <summary>
        /// Admin | Status | Reverse Order Sorting
        /// 
        /// Administration | Status	
        /// Navigate to Orders
        /// Click Order SEQ Num coluymn 1x then 2x
        /// * Column now sorts in reverse order.
        /// Click on Exercise Date 1x then 2x
        /// * Column now sorts in reverse order.
        /// </summary>
        [Test]
        [Priority(3)]
        public void OrdersListReverseColumnSortTest_TC18051()
        {
            Orders.Load();
            // reset columns
            // Sort by each column
            // Assert sorting
        }

        /// <summary>
        /// Administration | Status - Fields in correct Format
        /// 
        /// Administration | Status	
        /// Navigate to Orders
        /// Exercise Date is in MM/DD/yyyy Format
        /// Shares Requested is all #'s no Alpha Characters	
        /// Last Status update is in mm/dd/yyyy format
        /// </summary>
        [Test]
        [Priority(2)]
        public void VerifyCorrectDateFormatTest_TC18052()
        {
            Orders.Load();
            // Reset columns
            // Add column: "ORDER CREATION DATE"
            // Assert dat eformat from the column
        }
    }
}