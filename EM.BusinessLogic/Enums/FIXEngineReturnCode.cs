using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Enums
{
    public enum FIXEngineReturnCode
    {
        None = 0,
        Success = 1,
        InvalidLoginCredentials = 2,
        MaximumLoginsExceeded = 3,
        AccountDisabled = 4,
        PasswordMustChange = 5,
        PasswordInvalid = 6,
        CurrentPasswordInvalid = 7,
        NewPasswordNotComplex = 8,
        InvalidSUID = 9,
        CompanyHasNoBroker = 10,
        InvalidClientCompanyID = 11,
        DownloadsNotYetApproved = 12,
        DatabaseConnectError = 13,
        DatabaseError = 14,
        BrokerSessionError = 15,
        BrokerSessionDown = 16,
        FixOrderNotFound = 17,
        FixOrderError = 18,
        ExchangeClosedOrderQueued = 19,
        UnknownFailure = 20
    }
}
