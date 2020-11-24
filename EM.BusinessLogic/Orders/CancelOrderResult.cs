using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Orders
{
    public class CancelOrderResult
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; }
        public decimal? FixOrderId { get; set; }
        public int ActingUserId { get; set; }
        public CancelOrderResult()
        {
            Errors = new List<string>();
        }

        [Transaction]
        public static CancelOrderResult CreateErrorResult(int userId, params string[] errors)
        {
            var result = new CancelOrderResult()
            {
                Success = false,
                ActingUserId = userId
            };
            result.Errors.AddRange(errors);
            return result;
        }

        [Transaction]
        public static CancelOrderResult CreateSuccessResult(int userId, decimal? fixOrderId = null)
        {
            return new CancelOrderResult()
            {
                Success = true,
                ActingUserId = userId,
                FixOrderId = fixOrderId
            };
        }
    }
}
