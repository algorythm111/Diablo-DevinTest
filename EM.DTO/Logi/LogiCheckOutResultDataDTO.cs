using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiCheckOutResultDataDTO
    {
        public IList<CheckOutFailureDetailData> Details { get; set; }
        public bool Success { get; set; }
    }
    public class CheckOutFailureDetailData {
        public Guid Key { get; set; }
        public CheckOutFailureReason Value { get; set; }
    }
    public enum CheckOutFailureReason {
        None,
        UnknownFailure,
        Aborted,
        NotFound,
        AccessDenied,
        MissingParent,
        CheckedOutToAnotherUser,
        NotSupported,
        Recycled
    }
}
