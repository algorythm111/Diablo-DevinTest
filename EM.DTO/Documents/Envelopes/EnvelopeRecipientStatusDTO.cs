namespace EM.DTO.Documents.Envelopes
{
    public class EnvelopeRecipientStatusDTO
    {
        public int EnvelopeRecipientId { get; set; }
        public int EquityHolderId { get; set; }
        public SigningResult SigningResult { get; set; }
    }

    public enum SigningResult
    {
        success,
        decline,
        error,
        later,
        viewed
    }
}
