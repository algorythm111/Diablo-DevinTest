using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Baml.WcfTests
{
    public static class BamlWcfHelper
    {
        const string Channel = "Web";

        public static AwardConfirmationResponse AwardConfirmation(
                this RetrieveMerrillInfoClient client,
                int AwardId,
                string CompanyCode,
                string ElectionOption,
                decimal ElectionValue,
                bool LumpSumPayment,
                string ParticipantId)
        {
            AwardConfirmationRequest inValue = new AwardConfirmationRequest();
            inValue.AwardId = AwardId;
            inValue.Channel = "Web";
            inValue.CompanyCode = CompanyCode;
            inValue.ElectionOption = ElectionOption;
            inValue.ElectionValue = ElectionValue;
            inValue.LumpSumPayment = LumpSumPayment;
            inValue.ParticipantId = ParticipantId;
            inValue.RequestId = StaticRandom.GetString();
            return ((IRetrieveMerrillInfo)client).AwardConfirmation(inValue);
        }
    }
}
