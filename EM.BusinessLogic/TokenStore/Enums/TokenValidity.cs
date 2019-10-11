namespace EM.BusinessLogic.TokenStore.Enums
{
    public enum TokenValidity
    {
        Undefined,
        Indeterminate,
        Used,
        Expired,
        MaxAttemptsReached,
        SystemRevoked,
        ManuallyRevoked
    }
}
