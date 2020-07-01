namespace EM.BusinessLogic.Documents.Enums
{
    public enum EnvelopeStatus
    {
        Invalid = -1,
        Pending = 0,
        Processing = 1,
        Released,
        WaitingForOthers,
        Completed,
        Declined,
        Error,
        Voided
    }
}
