using System;
using EM.BusinessLogic.InvestorView;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class LinkStatusTypeTranslator
    {
        [Transaction]
        public string TranslateLinkStatus(LinkStatusType status)
        {
            switch (status) {
                case LinkStatusType.Active: {
                    return "Active";
                }
                case LinkStatusType.Denied: {
                    return "Denied";
                }
                case LinkStatusType.Pending: {
                    return "Pending";
                }
                case LinkStatusType.Terminated: {
                    return "Terminated";
                }
                default: {
                    throw new ArgumentException($"Unable to translate link status type '{status}' to a string",
                        nameof(status));
                }
            }
        }

        [Transaction]
        public LinkStatusType TranslateLinkStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) {
                throw new ArgumentException("Unable to translate link status from a null or empty string",
                    nameof(status));
            }

            switch (status.ToLower().Trim()) {
                case "active": {
                    return LinkStatusType.Active;
                }
                case "denied": {
                    return LinkStatusType.Denied;
                }
                case "pending": {
                    return LinkStatusType.Pending;
                }
                case "terminated": {
                    return LinkStatusType.Terminated;
                }
                default: {
                    throw new ArgumentException($"Unable to translate string '{status}' to an" +
                                                "equivalent link status type", nameof(status));
                }
            }
        }
    }
}