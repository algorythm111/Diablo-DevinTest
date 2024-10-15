using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Orders
{
    public class ChangeLimitOrderResult
    {
        public string ValidationError { get; set; }
        public string FixErrorCode { get; set; }
        public string FixErrorMessage { get; set; }
        public bool Success { get; set; }

        [Trace]
        public static ChangeLimitOrderResult CreateErrorResult(string validationError, string fixErrorCode, string fixErrorMessage)
        {
            return new ChangeLimitOrderResult
            {
                Success = false,
                ValidationError = validationError,
                FixErrorCode = fixErrorCode,
                FixErrorMessage = fixErrorMessage
            };
        }

        [Trace]
        public static ChangeLimitOrderResult CreateSuccessResult()
        {
            return new ChangeLimitOrderResult
            {
                Success = true
            };
        }

        [Trace]
        public static ChangeLimitOrderResult CreateErrorResult(string error)
        {
            return new ChangeLimitOrderResult
            {
                Success = false,
                ValidationError = error
            };
        }
    }
}
