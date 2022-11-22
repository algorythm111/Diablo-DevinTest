namespace EM.DTO.Documents.Enums
{
    public enum EnvelopeStatus
    {
        Queued = -4,
        Releasing = -3,
        Uploaded = -2,
        Invalid = -1,
        Pending = 0,
        Created = 1,
        Released,
        WaitingForOthers,
        Completed,
        Declined,
        Error,
        Voided,
        Processing
    }
}
