using System.ComponentModel;

namespace EM.BusinessLogic.LongShares.Enums
{
    public enum ConfirmationError
    {
        // TDA Confirmation Error
        [Description("Account number must be between 9 and 20 characters")]
        ACCOUNT_NUMBER_LIMITATION_ERROR_MSG = 201,
        [Description("Account number must be alphanumeric")]
        ACCOUNT_NUMBER_FORMAT_ERROR_MSG = 202,
        [Description("Share source valid values: OptionExercise/RSRelease/ESPP/Other")]
        SHARE_SOURCE_ERROR_MSG = 203,
        [Description("Tax funding amount cannot be less than zero")]
        TAX_FUNDING_AMOUNT_ERROR_MSG = 204,
        [Description("Exercise funding amount cannot be less than zero")]
        EXERCISE_FUNDING_AMOUNT_ERROR_MSG = 205,
        [Description("Lot id cannot be less than zero")]
        LOT_ID_ERROR_MSG = 301,
        [Description("Cost basis cannot be null")]
        COST_BASIS_NULL_ERROR_MSG = 302,
        [Description("Cost basis cannot be less than zero")]
        COST_BASIS_VALUE_ERROR_MSG = 303,
        [Description("Number of shares cannot be less than zero")]
        NUMBER_OF_SHARES_ERROR_MSG = 304,
        [Description("Ticker symbol must be between 1 and 20 characters")]
        TICKER_SYMBOL_LIMITATION_ERROR_MSG = 305,
        [Description("Ticker symbol should contain only alphanumeric and '.' special character only")]
        TICKER_SYMBOL_FORMAT_ERROR_MSG = 306,
        [Description("Lot Id duplicated in request")]
        LOT_ID_DUPLICATED_ERROR_MSG = 409,
        [Description("Unexpected error encountered to process")]
        UNKNOWN = 501,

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

      // New Errors 
       [Description("Not enough shares in participant account")]
        INSUFFICIENT_OUTSTANDING_SHARES = 707

    }
}
