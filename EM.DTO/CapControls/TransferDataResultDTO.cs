using System;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    public class TransferDataResultDTO
    {
        public bool HasErrors => Errors.Count > 0;
        public bool HasSharesNotSent => SharesNotSent.Count > 0;
        public bool IsUserSA { get; set; }
        public List<string> Errors { get; set; }
        public List<SharesNotSentDTO> SharesNotSent { get; set; }
    }
}
