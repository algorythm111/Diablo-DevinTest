using System.Collections.Generic;
using Datadog.Trace.Annotations;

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

        [Trace]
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

        [Trace]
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
