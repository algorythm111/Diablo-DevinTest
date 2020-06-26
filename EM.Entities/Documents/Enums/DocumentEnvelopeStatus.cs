namespace EM.Entities.Documents.Enums
{
    public enum DocumentEnvelopeStatus
    {
        Processing = 1,
        Released,
        WaitingForOthers,
        Completed,
        Declined,
        Error,
        Voided
    }
}
