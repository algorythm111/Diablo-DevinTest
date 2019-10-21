using System;
using EM.BusinessLogic.LongShares.Enums;

namespace EM.Entities.Helpers
{
    public class LongSharesEnumTranslator
    {
        public string TranslateLotEventStatus(LotEventStatus code)
        {
            switch (code)
            {
                case LotEventStatus.Queued: return "Queued";
                case LotEventStatus.Requested: return "Requested";
                case LotEventStatus.Confirmed: return "Confirmed";
                case LotEventStatus.Error: return "Error";
                case LotEventStatus.Completed: return "Completed";
                case LotEventStatus.Invalid: return "Invalid";
                default:
                     throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public LotEventStatus TranslateLotEventStatus(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "QUEUED": return LotEventStatus.Queued;
                case "REQUESTED": return LotEventStatus.Requested;
                case "CONFIRMED": return LotEventStatus.Confirmed;
                case "ERROR": return LotEventStatus.Error;
                case "COMPLETED": return LotEventStatus.Completed;
                case "INVALID": return LotEventStatus.Invalid;
                default:
                    throw new ArgumentException("Cannot translate " + code + " to a LotEventStatus enum");
            }
        }

        public string TranslateLotEventType(LotEventType code)
        {
            switch (code)
            {
                case LotEventType.CoverSent: return "CoverSent";
                case LotEventType.Deposit: return "Deposit";
                case LotEventType.RSSale: return "RSSale";
                case LotEventType.UpdateLot: return "UpdateLot";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public string TranslateLSTransactionType(LSTransactionType code)
        {
            switch (code)
            {
                case LSTransactionType.Sale: return "Sale";
                case LSTransactionType.TransferIntoPartnerAccount: return "TransferIntoPartnerAccount";
                case LSTransactionType.TransferOutOfPartnerAccount: return "TransferOutOfPartnerAccount";
                default:
                    throw new ArgumentException($"Unsupported value for {code}");
            }
        }

        public LSTransactionType TranslateLSTransactionType(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "SALE": return LSTransactionType.Sale;
                case "TRANSFERINTOPARTNERACCOUNT": return LSTransactionType.TransferIntoPartnerAccount;
                case "TRANSFEROUTOFPARTNERACCOUNT": return LSTransactionType.TransferOutOfPartnerAccount;
                default:
                    throw new ArgumentException($"Cannot translate {code} to LSTransactionType");
            }
        }

        public LotEventType TranslateLotEventType(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "COVERSENT": return LotEventType.CoverSent;
                case "DEPOSIT": return LotEventType.Deposit;
                case "RSSALE": return LotEventType.RSSale;
                case "UPDATELOT": return LotEventType.UpdateLot;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotEventType enum");
            }
        }

        public string TranslateLotSource(LotSource code)
        {
            switch (code)
            {
                case LotSource.ESPP: return "ESPP";
                case LotSource.OptionExercise: return "OptionExercise";
                case LotSource.RSRelease: return "RSRelease";
                case LotSource.TransferIntoPartnerAccount: return "TransferIntoPartnerAccount";
                default:
                     throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public LotSource TranslateLotSource(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "ESPP": return LotSource.ESPP;
                case "OPTIONEXERCISE": return LotSource.OptionExercise;
                case "RSRELEASE": return LotSource.RSRelease;
                case "TRANSFERINTOPARTNERACCOUNT": return LotSource.TransferIntoPartnerAccount;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotSource enum");
            }
        }

        public string TranslateLotStatus(LotStatus code)
        {
            switch (code)
            {
                case LotStatus.NewSale: return "NewSale";
                case LotStatus.Cancelled: return "Cancelled";
                case LotStatus.Created: return "Created";
                case LotStatus.Queued: return "Queued";
                case LotStatus.Pending: return "Pending";
                case LotStatus.Active: return "Active";
                case LotStatus.InActive: return "InActive";
                case LotStatus.Error: return "Error";
                case LotStatus.RequestFailed: return "RequestFailed";
                case LotStatus.DepositFailed: return "DepositFailed";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public LotStatus TranslateLotStatus(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "NEWSALE": return LotStatus.NewSale;
                case "CANCELLED": return LotStatus.Cancelled;
                case "CREATED": return LotStatus.Created;
                case "QUEUED": return LotStatus.Queued;
                case "PENDING": return LotStatus.Pending;
                case "ACTIVE": return LotStatus.Active;
                case "INACTIVE": return LotStatus.InActive;
                case "ERROR": return LotStatus.Error;
                case "REQUESTFAILED": return LotStatus.RequestFailed;
                case "DEPOSITFAILED": return LotStatus.DepositFailed;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotStatus enum");
            }
        }

        public string TranslateSaleStatus(SaleStatus code)
        {
            switch (code)
            {
                case SaleStatus.Cancelled: return "Cancelled";
                case SaleStatus.Complete: return "Complete";
                case SaleStatus.Created: return "Created";
                case SaleStatus.Filled: return "Filled";
                case SaleStatus.Pending: return "Pending";
                case SaleStatus.PartialFilled: return "PartialFilled";
                case SaleStatus.Sold: return "Sold";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public SaleStatus TranslateSaleStatus(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "CANCELLED": return SaleStatus.Cancelled;
                case "COMPLETE": return SaleStatus.Complete;
                case "CREATED": return SaleStatus.Created;
                case "FILLED": return SaleStatus.Filled;
                case "PENDING": return SaleStatus.Pending;
                case "PARTIALFILLED": return SaleStatus.PartialFilled;
                case "SOLD": return SaleStatus.Sold;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a SaleStatus enum");
            }
        }

        public string TranslateTaxSource(string code)
        {
            if (string.IsNullOrEmpty(code)) return "None";

            switch (code.Trim().ToUpper())
            {
                case "CASH":
                case "LOAN":
                case "PAYROLL":
                case "PROCEEDS":
                case "STOCKSWAP":
                     return "IssuerCash";
                case "ACCOUNT":
                     return "TDACash";
                case "STC":
                     return "Sell";
                case "WHTC":
                     return "Withhold";
                default:
                     return "None";
            }
        }
    }
}
