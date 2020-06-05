using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.LongShares
{
    public class CancelLsSaleOrderDto
    {
        public decimal OrderId { get; set; }
        public decimal EquityHolderId { get; set; }
        public decimal CompanyId { get; set; }
        public RoleEnum Role { get; set; }
        public ExerciseCancellationReason CancelReason { get; set; }
    }
}
