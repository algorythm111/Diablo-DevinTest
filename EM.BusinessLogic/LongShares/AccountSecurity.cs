namespace EM.BusinessLogic.LongShares
{
    // TODO Rename as appropriate; TdaSecurity, TdaAccountSecurity; Asset, etc.

    /// <summary>
    /// Represents a security associated with a TDA account.
    /// </summary>
    /// <seealso cref="BalanceAndPositions"/>
    public class AccountSecurity
    {
        public string  AssetType    { get; set; }
        public decimal CurrentValue { get; set; }
        public string  Cusip        { get; set; }
        public string  Description  { get; set; }
        public int     Quantity     { get; set; }
        public string  Symbol       { get; set; }
        public decimal UnitPrice    { get; set; }
    }
}