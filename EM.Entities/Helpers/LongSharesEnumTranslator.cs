using System;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Orders;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class LongSharesEnumTranslator
    {
        [Transaction]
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

        [Transaction]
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

        [Transaction]
        public string TranslateLotEventType(LotEventType code)
        {
            switch (code)
            {
                case LotEventType.CoverSent: return "CoverSent";
                case LotEventType.Deposit: return "Deposit";
                case LotEventType.RSSale: return "RSSale";
                case LotEventType.UpdateLot: return "UpdateLot";
                case LotEventType.AddLot: return "AddLot";
                case LotEventType.BeginProcessing: return "BeginProcessing";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Transaction]
        public string TranslateLSTransactionType(LSTransactionType code)
        {
            switch (code)
            {
                case LSTransactionType.Sale: return "Sale";
                case LSTransactionType.TransferIntoPartnerAccount: return "TransferIntoPartnerAccount";
                case LSTransactionType.TransferOutOfPartnerAccount: return "TransferOutOfPartnerAccount";
                case LSTransactionType.TransferIntoNewLot: return "TransferIntoNewLot";
                default:
                    throw new ArgumentException($"Unsupported value for {code}");
            }
        }

        [Transaction]
        public LSTransactionType TranslateLSTransactionType(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "SALE": return LSTransactionType.Sale;
                case "TRANSFERINTOPARTNERACCOUNT": return LSTransactionType.TransferIntoPartnerAccount;
                case "TRANSFEROUTOFPARTNERACCOUNT": return LSTransactionType.TransferOutOfPartnerAccount;
                case "TRANSFERINTONEWLOT": return LSTransactionType.TransferIntoNewLot;
                default:
                    throw new ArgumentException($"Cannot translate {code} to LSTransactionType");
            }
        }

        [Transaction]
        public LotEventType TranslateLotEventType(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "COVERSENT": return LotEventType.CoverSent;
                case "DEPOSIT": return LotEventType.Deposit;
                case "RSSALE": return LotEventType.RSSale;
                case "UPDATELOT": return LotEventType.UpdateLot;
                case "ADDLOT": return LotEventType.AddLot;
                case "BEGINPROCESSING": return LotEventType.BeginProcessing;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotEventType enum");
            }
        }

        [Transaction]
        public string TranslateLotSource(LotSource code)
        {
            switch (code)
            {
                case LotSource.ESPP: return "ESPP";
                case LotSource.Dividend: return "Dividend";
                case LotSource.OptionExercise: return "OptionExercise";
                case LotSource.RSRelease: return "RSRelease";
                case LotSource.TransferIntoPartnerAccount: return "TransferIntoPartnerAccount";
                case LotSource.Other: return "Other";
                default:
                     throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Transaction]
        public LotSource TranslateLotSource(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "ESPP": return LotSource.ESPP;
                case "DIVIDEND": return LotSource.Dividend;
                case "OPTIONEXERCISE": return LotSource.OptionExercise;
                case "RSRELEASE": return LotSource.RSRelease;
                case "TRANSFERINTOPARTNERACCOUNT": return LotSource.TransferIntoPartnerAccount;
                case "OTHER": return LotSource.Other;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotSource enum");
            }
        }

        [Transaction]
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
                case LotStatus.Imported: return "Imported";
                case LotStatus.AddLotFailed: return "AddLotFailed";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        [Transaction]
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
                case "IMPORTED": return LotStatus.Imported;
                case "ADDLOTFAILED": return LotStatus.AddLotFailed;
                default:
                     throw new ArgumentException("Cannot translate " + code + " to a LotStatus enum");
            }
        }

        [Transaction]
        public string TranslateLSTransactionStatus(LSTransactionStatus code)
        {
            var type = typeof(LSTransactionStatus);
            if (Enum.IsDefined(type, code))
            {
                return Enum.GetName(type, code);
            }
            throw new ArgumentException($"Enumeration not defined (Integer Value: {(int)code}, Type: {type.FullName}");
        }

        [Transaction]
        public LSTransactionStatus TranslateLSTransactionStatus(string code)
        {
            var type = typeof(LSTransactionStatus);
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim();
                foreach (LSTransactionStatus defined in Enum.GetValues(type))
                {
                    if (Enum.GetName(type, defined).Equals(code, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return defined;
                    }
                }
            }
            throw new ArgumentException($"Unable to translate \"{code ?? "null"}\" to a {type.FullName} enumeration");
        }

        [Transaction]
        public string TranslateTaxSource(string code)
        {
            if (string.IsNullOrEmpty(code)) return "None";

            switch (code.Trim().ToUpper())
            {
                case "CASH":
                case "LOAN":
                case "PAYROLL":
                case "STOCKSWAP":
                     return "IssuerCash";
                case "ACCOUNT":
                     return "TDACash";
                case "PROCEEDS":
                case "STC":
                     return "Sell";
                case "WHTC":
                     return "Withhold";
                default:
                     return "None";
            }
        }

        [Transaction]
        public OrderActionType TranslateSaleOrderTypeToOrderAction(SaleOrderType orderType)
        {
            switch (orderType)
            {
                case SaleOrderType.DAY:
                    return OrderActionType.DayLimit;
                case SaleOrderType.GTC:
                    return OrderActionType.GoodTillCancelled;
                case SaleOrderType.MKT:
                    return OrderActionType.Market;
                default:
                    return OrderActionType.None;
            }
        }

        [Transaction]
        public string TranslateSaleAmountUnits(SaleAmountUnits code)
        {
            switch (code)
            {
                case SaleAmountUnits.Dollars: return "DOLLARS";
                case SaleAmountUnits.Shares: return "SHARES";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }
    }
}
