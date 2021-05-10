using EM.BusinessLogic.Merge.Exceptions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DigitTokenTag : CachedTag
    {
        private const int tokenMaxAttempts = 3;
        private static readonly TimeSpan TimeToLive = TimeSpan.FromMinutes(10);

        public DigitTokenTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetCacheValue(params string[] parameters)
        {
            if (parameters?.Length > 0 && int.TryParse(parameters[0], out int len))
            {
                var queueId = Context.NotificationQueueId;
                var expiration = DateTime.Now + TimeToLive;
                var token = Context.TokenStoreRepository.CreateDigitToken(len, expiration, tokenMaxAttempts);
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
