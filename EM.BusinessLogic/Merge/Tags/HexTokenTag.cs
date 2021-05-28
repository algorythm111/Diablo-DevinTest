using EM.BusinessLogic.Merge.Exceptions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class HexTokenTag : CachedTag
    {
        private const int tokenMaxAttempts = 3;
        private static readonly TimeSpan TimeToLive = TimeSpan.FromDays(43200);

        public HexTokenTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetCacheValue(params string[] parameters)
        {
            if (parameters?.Length > 0 && int.TryParse(parameters[0], out int len))
            {
                var queueId = Context.NotificationQueueId;
                var expiration = DateTime.Today + TimeToLive;
                var token = Context.TokenStoreRepository.CreateHexToken(len, expiration, tokenMaxAttempts);
                Context.TokenStoreRepository.RelateToken(queueId, token.Id);
                return token.TokenValue;
            }
            else
            {
                throw new TagArgumentException("Invalid parameters", parameters);
            }
        }
    }
}
