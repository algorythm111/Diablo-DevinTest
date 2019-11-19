using System.ComponentModel;

namespace EM.BusinessLogic.LongShares.Enums
{
    public enum ConfirmationError
    {
        // TDA Confirmation Error
        [Description("Account number must be between 9 and 20 characters")]
        ACCOUNT_NUMBER_LIMITATION_ERROR_MSG = 200,
        [Description("Account number must be alphanumeric")]
        ACCOUNT_NUMBER_FORMAT_ERROR_MSG = 201,
        [Description("Share source valid values: OptionExercise/RSRelease/ESPP/Other")]
        SHARE_SOURCE_ERROR_MSG = 202,
        [Description("Tax source valid values: Withhold/Sell/TDACash/IssuerCash/None")]
        TAX_SOURCE_ERROR_MSG = 203,
        [Description("Purchase source valid values: Withhold/Sell/TDACash/IssuerCash/None")]
        PURCHASE_SOURCE_ERROR_MSG = 204,
        [Description("Cost basis cannot be null")]
        COST_BASIS_NULL_ERROR_MSG = 205,
        [Description("Cost basis cannot be less than zero")]
        COST_BASIS_VALUE_ERROR_MSG = 206,
        [Description("Number of shares cannot be less than zero")]
        NUMBER_OF_SHARES_ERROR_MSG = 207,
        [Description ("Deposit id must be positive numeric number")]
        DEPOSIT_ID_FORMAT_ERROR_MSG = 208, 
        [Description("Lot id cannot be less than zero")]
        LOT_ID_ERROR_MSG = 300,
        [Description("Lot not found in database")]
        LOT_NOT_FOUND_FROM_DB = 301,
        [Description("Lot Id duplicated in request")]
        LOT_ID_DUPLICATED_ERROR_MSG = 302,
        [Description("Deposit details are mismatching with database")]
        LOT_DETAILS_NOT_IN_SYNC_WITH_DB = 303,
        [Description("Lot tax source type is invalid for RS Sale")]
        LOT_TAX_SOURCE_TYPE_IS_INVALID = 304,
        [Description("Ticker symbol must be between 1 and 20 characters")]
        TICKER_SYMBOL_LIMITATION_ERROR_MSG = 305,
        [Description("Ticker symbol should contain only alphanumeric and '.' special character only")]
        TICKER_SYMBOL_FORMAT_ERROR_MSG = 306,
        [Description("Order Id cannot be less than zero")]
        ORDER_ID_ERROR_MSG = 401,
        [Description("Order not found from TDA system")]
        ORDER_ID_NOT_FOUND_ERROR_MSG = 402,
        [Description("Unexpected error encountered to process")]
        UNABLE_TO_PROCESS = 501,
        [Description("Unknown")]
        UNKNOWN = 0,

        // Certent Confirmation Error
        [Description("Lot ID not found")]
        LOT_ID_NOT_FOUND = 701,
        [Description("Shares Sold cannot be less than or equal to zero")]
        SHARES_SOLD_VALUE_ERR_MSG = 702,
        [Description("Sale Price cannot be less than or equal to zero")]
        SALE_PRICE_VALUE_ERR_MSG = 703,
        [Description("RS Sale request is not found")]
        RSSALE_REQUEST_NOT_FOUND = 704,
        [Description("RS Sale request is already completed.")]
        RSSALE_REQUEST_COMPLETE = 705,
        [Description("Deposit ID not found")]
        DEPOSIT_ID_NOT_FOUND = 706,
        [Description("Deposit is already confirmed.")]
        DEPOSIT_REQUEST_CONFIRMED = 707,
        [Description("Not enough shares in participant account")]
        INSUFFICIENT_OUTSTANDING_SHARES = 708
    }
}
