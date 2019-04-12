using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupExchangeRateChangesDTO
    {
        public string State { get; set; }
        public List<LookupExchangeRateChangesChangesetDTO> Data { get; set; }
    }
}