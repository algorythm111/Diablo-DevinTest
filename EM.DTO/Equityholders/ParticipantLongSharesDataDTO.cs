namespace EM.DTO.Equityholders
{
    public class ParticipantLongSharesDataDTO
    {
        #region Participant-level Long Shares restrictions

        public bool ProhibitEsppLongShares   { get; set; }
        public bool ProhibitOptionLongShares { get; set; }
        public bool ProhibitRsLongShares     { get; set; }

        #endregion

    }
}
