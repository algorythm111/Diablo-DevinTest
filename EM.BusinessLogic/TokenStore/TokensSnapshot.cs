using EM.BusinessLogic.TokenStore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.TokenStore
{
    public class TokensSnapshot
    {
        public List<decimal> ActiveTokenIds { get; private set; }
        public List<decimal> MatchedActiveTokenIds { get; set; }
        public List<decimal> MatchedInactiveTokenIds { get; set; }
        public List<decimal> MatchedValidTokenIds { get; set; }
        public TokenValidity TokenValidity { get; set; }
        public List<decimal> ValidTokenIds { get; private set; }

        public TokensSnapshot(List<decimal> activeTokenIds, List<decimal> validTokenIds, List<decimal> matchedActiveTokenIds, List<decimal> matchedInactiveTokenIds, List<decimal> matchedValidTokenIds, TokenValidity tokenValidity)
        {
            ActiveTokenIds = activeTokenIds ?? throw new ArgumentNullException(nameof(activeTokenIds));
            MatchedActiveTokenIds = matchedActiveTokenIds ?? throw new ArgumentNullException(nameof(matchedActiveTokenIds));
            MatchedInactiveTokenIds = matchedInactiveTokenIds ?? throw new ArgumentNullException(nameof(matchedInactiveTokenIds));
            MatchedValidTokenIds = matchedValidTokenIds ?? throw new ArgumentNullException(nameof(matchedValidTokenIds));
            TokenValidity = tokenValidity;
            ValidTokenIds = validTokenIds ?? throw new ArgumentNullException(nameof(validTokenIds));
        }
    }
}
