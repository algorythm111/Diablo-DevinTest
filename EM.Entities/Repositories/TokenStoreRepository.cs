using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.TokenStore;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.TokenStore;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace EM.Entities.Repositories
{
    public class TokenStoreRepository : SessionInfoRepository, ITokenStoreRepository
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<TokenStoreRepository>();

        private const int MaxLength = 64;

        private Lazy<Dictionary<TokenValidity, decimal>> TokenValidityIds;

        public TokenStoreRepository(IOracleContext databaseContext) 
            : base(databaseContext)
        {
            TokenValidityIds = new Lazy<Dictionary<TokenValidity, decimal>>(() =>
            {
                var ids = new Dictionary<TokenValidity, decimal>();
                var translator = new TokenEnumTranslator();
                TokenValidity validity;
                foreach (var entity in context.TOKEN_VALIDITY.AsEnumerable())
                {
                    validity = translator.TranslateTokenValidity(entity.TOKENVALIDITYCODE);
                    if (!ids.ContainsKey(validity))
                    {
                        ids.Add(validity, entity.TOKENVALIDITYID);
                    }
                }
                return ids;
            });
        }

        [Transaction]
        public Token CreateDigitToken(int length, DateTime expiration, int maxAttempts, DateTime? notValidBefore = null)
        {
            return CreateToken(GetDigitValue, length, expiration, maxAttempts, notValidBefore);
        }

        [Transaction]
        public Token CreateHexToken(int length, DateTime expiration, int maxAttempts, DateTime? notValidBefore = null)
        {
            return CreateToken(GetHexValue, length, expiration, maxAttempts, notValidBefore);
        }

        //public IEnumerable<decimal> GetActiveTokenIds()
        //{
        //    return ResolveActiveTokens().Select(x => x.TOKENSTOREID);
        //}

        //public IEnumerable<decimal> GetActiveTokenIds(string tokenValue)
        //{
        //    if (string.IsNullOrWhiteSpace(tokenValue))
        //    {
        //        throw new ArgumentException("Argument is null or whitespace", nameof(tokenValue));
        //    }
        //    var trimmed = tokenValue.Trim();
        //    return ResolveActiveTokens().Where(x => (x.TOKENVALUE != null)
        //        && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.TOKENSTOREID);
        //}

        [Transaction]
        public TokensSnapshot GetTokensSnapshot(string tokenValue)
        {
            var activeTokenIds = new List<decimal>();
            var matchedActiveTokens = new List<decimal>();
            var matchedInactiveTokens = new List<decimal>();
            var matchedValidTokens = new List<decimal>();
            var tokenValidity = TokenValidity.Undefined;
            var tokenValidityIds = new List<decimal>();
            var tokenValueIsNullOrWhiteSpace = string.IsNullOrWhiteSpace(tokenValue);
            var trimmed = tokenValue?.Trim();
            bool valid;
            var validTokenIds = new List<decimal>();
            foreach (var entity in ResolveActiveTokens())
            {
                valid = false;
                activeTokenIds.Add(entity.TOKENSTOREID);
                if (entity.NOTVALIDBEFORE.CompareTo(DateTime.Now) <= 0)
                {
                    valid = true;
                    validTokenIds.Add(entity.TOKENSTOREID);
                }
                if (!tokenValueIsNullOrWhiteSpace 
                    && !string.IsNullOrWhiteSpace(entity.TOKENVALUE)
                    && entity.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!tokenValidityIds.Contains(entity.TOKENVALIDITYID))
                    {
                        tokenValidityIds.Add(entity.TOKENVALIDITYID);
                    }                    
                    matchedActiveTokens.Add(entity.TOKENSTOREID);
                    if (valid)
                    {
                        matchedValidTokens.Add(entity.TOKENSTOREID);
                    }
                }
            }
            if (!tokenValueIsNullOrWhiteSpace)
            {
                foreach (var entity in context.TOKEN_STORE.Where(x => (x.TOKENVALUE != null)
                     && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase)))
                {
                    if (!matchedActiveTokens.Contains(entity.TOKENSTOREID))
                    {
                        if (!tokenValidityIds.Contains(entity.TOKENVALIDITYID))
                        {
                            tokenValidityIds.Add(entity.TOKENVALIDITYID);
                        }
                        matchedInactiveTokens.Add(entity.TOKENSTOREID);
                    }
                }
            }
            if (tokenValidityIds.Count == 1)
            {
                tokenValidity = GetTokenValidityById(tokenValidityIds[0]);
            }
            return new TokensSnapshot(activeTokenIds, validTokenIds, matchedActiveTokens, matchedInactiveTokens, matchedValidTokens, tokenValidity);
        }

        //public IEnumerable<decimal> GetValidTokenIds()
        //{
        //    return ResolveActiveTokens().Where(x => x.NOTVALIDBEFORE.CompareTo(DateTime.Now) <= 0).Select(x => x.TOKENSTOREID);
        //}

        //public IEnumerable<decimal> GetValidTokenIds(string tokenValue)
        //{
        //    if (string.IsNullOrWhiteSpace(tokenValue))
        //    {
        //        throw new ArgumentException("Argument is null or whitespace", nameof(tokenValue));
        //    }
        //    var trimmed = tokenValue.Trim();
        //    return ResolveActiveTokens().Where(x => (x.TOKENVALUE != null)
        //        && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase)
        //        && x.NOTVALIDBEFORE.CompareTo(DateTime.Now) <= 0).Select(x => x.TOKENSTOREID);
        //}

        [Transaction]
        public void IncrementTokenAttempts(IEnumerable<decimal> tokenIds)
        {
            var ids = new HashSet<decimal>(tokenIds.Distinct());
            bool needsSaving = false;
            if (ids.Count >= 0)
            {
                foreach (var token in ResolveActiveTokens().Where(x => ids.Contains(x.TOKENSTOREID)))
                {
                    if (!needsSaving) needsSaving = true;
                    token.ATTEMPTS++;
                }
                if (needsSaving)
                {
                    context.SaveChanges();
                }
            }
        }

        [Transaction]
        public void RevokeTokens(IEnumerable<decimal> tokenIds)
        {
            var ids = new HashSet<decimal>(tokenIds.Distinct());
            if (ids.Count >= 0)
            {
                bool needsSaving = false;
                var revokedId = GetTokenValidityId(TokenValidity.SystemRevoked);
                foreach (var token in ResolveActiveTokens().Where(x => ids.Contains(x.TOKENSTOREID)))
                {
                    if (!needsSaving) needsSaving = true;
                    token.TOKENVALIDITYID = revokedId;
                }
                if (needsSaving)
                {
                    context.SaveChanges();
                }
            }
        }

        //public bool TokenExists(string tokenValue)
        //{
        //    if (!string.IsNullOrWhiteSpace(tokenValue))
        //    {
        //        var trimmed = tokenValue.Trim();
        //        return context.TOKEN_STORE.Any(x => (x.TOKENVALUE != null)
        //            && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase));
        //    }
        //    return false;
        //}

        //public bool TryGetTokenValidity(string tokenValue, out TokenValidity tokenValidity)
        //{
        //    tokenValidity = TokenValidity.Undefined;
        //    if (!string.IsNullOrWhiteSpace(tokenValue))
        //    {
        //        var trimmed = tokenValue.Trim();
        //        var validityIds = ResolveActiveTokens().Where(x => (x.TOKENVALUE != null)
        //            && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.TOKENVALIDITYID).Distinct().ToList();
        //        if (validityIds.Count <= 0)
        //        {
        //            validityIds = context.TOKEN_STORE.Where(x => (x.TOKENVALUE != null)
        //            && x.TOKENVALUE.Trim().Equals(trimmed, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.TOKENVALIDITYID).Distinct().ToList();
        //        }
        //        if (validityIds.Count == 1)
        //        {
        //            tokenValidity = GetTokenValidityById(validityIds[0]);
        //        }
        //    }
        //    return tokenValidity != TokenValidity.Undefined;
        //}

        [Transaction]
        public void UseToken(decimal tokenId)
        {
            var token = ResolveActiveTokens().FirstOrDefault(x => x.TOKENSTOREID == tokenId);
            if (token != null)
            {
                token.TOKENVALIDITYID = GetTokenValidityId(TokenValidity.Used);
                context.SaveChanges();
            }
        }

        [Transaction]
        public void RelateToken(decimal queueId, int tokenId)
        {
            var queueData = context.NOTIFICATION_QUEUE
                .Where(x => x.QUEUEID == queueId)
                .Select(x => new
                {
                    x.NotificationQueueType,
                    x.ENTITYID,
                    x.NOTIFICATION_TYPE_TEMPLATE.TYPEID,
                    TokenGroupTypeIds = x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                        .Where(y => y.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Token)
                        .SelectMany(y => y.NOTIFICATION_GROUP.NOTIFICATION_TYPE_GROUPS)
                        .Select(y => y.TYPEID)
                })
                .FirstOrDefault();
            if (queueData == null)
            {
                throw new InvalidOperationException($"Notification queue record not found by ID (Queue ID: {queueId}).");
            }

            var revokeTokenIds = context.NOTIFICATION_TOKENS
                .Where(x => x.NOTIFICATION_QUEUE.NotificationQueueType == queueData.NotificationQueueType
                    && x.NOTIFICATION_QUEUE.ENTITYID == queueData.ENTITYID
                    && (x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID == queueData.TYPEID
                        || queueData.TokenGroupTypeIds.Contains(x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID)))
                .Select(x => x.TOKENSTOREID).AsEnumerable();

            RevokeTokens(revokeTokenIds);

            var entity = new NOTIFICATION_TOKEN
            {
                NOTIFICATIONTOKENID = context.GetSequence("seq_notification_token").GetNextVal(),
                QUEUEID = queueId,
                TOKENSTOREID = tokenId
            };

            context.NOTIFICATION_TOKENS.Add(entity);
            context.SaveChanges();
        }

        [Trace]
        private Token CreateToken(Func<byte[], int, string> creator, int length, DateTime expiration, int maxAttempts, DateTime? notValidBefore = null)
        {
            var created = DateTime.Now;
            if (expiration <= created)
            {
                throw new ArgumentOutOfRangeException(nameof(expiration), "Argument must be a date and/or time in the future.");
            }
            if (maxAttempts <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxAttempts), "Argument must greater than zero.");
            }
            var indeterminateId = GetTokenValidityId(TokenValidity.Indeterminate);
            ResolveActiveTokens(); //TODO: Remove this once a background process is in place to do the same activity
            var collision = true;
            int count = 0;
            string tokenValue;
            do
            {
                tokenValue = creator(GenerateHmac(GenerateRandomHex(), Guid.NewGuid().ToString("N")), length);
                count++;
                var existing = context.TOKEN_STORE.FirstOrDefault(x => (x.TOKENVALIDITYID == indeterminateId)
                    && (x.TOKENVALUE != null)
                    && (x.TOKENVALUE == tokenValue));
                if (existing == null)
                {
                    collision = false;
                }
            } while (collision);

            var entity = new TOKEN_STORE();
            entity.ATTEMPTS = 0;
            entity.CREATED = created;
            entity.EXPIRATION = expiration;
            entity.MAXATTEMPTS = maxAttempts;
            entity.NOTVALIDBEFORE = notValidBefore.HasValue ? notValidBefore.Value : created;
            entity.TOKENSTOREID = context.Database.SqlQuery<decimal>("select seq_token_store.nextval from dual").FirstOrDefault();
            entity.TOKENVALIDITYID = indeterminateId;
            entity.TOKENVALUE = tokenValue;

            context.TOKEN_STORE.Add(entity);
            context.SaveChanges();

            if (count > 1)
            {
                log.Warning("Token Store Collision: Successfully created tokenStoreId {TokenStoreId} after {CollisionCount} collisions", entity.TOKENSTOREID, count - 1);
            }
            return MapToken(entity);
        }

        [Trace]
        private byte[] GenerateHmac(string key, string data)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(key));
            }
            if (string.IsNullOrEmpty(data))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(data));
            }
            using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            }
        }

        [Trace]
        private string GenerateRandomHex(int bytes = MaxLength)
        {
            if (bytes <= 0 || bytes > MaxLength)
            {
                throw new ArgumentOutOfRangeException(nameof(bytes), "Argument must be greater than zero and less than sixty five.");
            }
            var randomBytes = new byte[bytes];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
            }
            return GetHexValue(randomBytes, bytes);
        }

        [Trace]
        private string GetDigitValue(byte[] bytes, int length)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            if (bytes.Length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bytes), "Argument must not be empty.");
            }
            if (length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Argument must be greater than zero.");
            }
            int offset = bytes[bytes.Length - 1] & 0xf;
            int binary = ((bytes[offset + 0] & 0x7F) << 24) |
                        ((bytes[offset + 1] & 0xFF) << 16) |
                        ((bytes[offset + 2] & 0xFF) << 8) |
                        ((bytes[offset + 3] & 0xFF));
            return (binary % (int)Math.Pow(10, length)).ToString(new string('0', length));
        }

        [Trace]
        private string GetHexValue(byte[] bytes, int length = MaxLength)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            if (bytes.Length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bytes), "Argument must not be empty.");
            }
            if (length <= 0 || length > MaxLength)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Argument must be greater than zero and less than sixty five.");
            }
            return bytes.Aggregate("", (s, e) => s + string.Format("{0:x2}", e), s => s).Substring(0, length);
        }

        [Trace]
        private TokenValidity GetTokenValidityById(decimal id)
        {
            if (TokenValidityIds == null || TokenValidityIds.Value == null)
            {
                throw new NullReferenceException($"Lazy object {nameof(TokenValidityIds)} is null or has a null value.");
            }
            return TokenValidityIds.Value.Where(x => x.Value == id).Select(x => x.Key).FirstOrDefault();
        }

        [Trace]
        private decimal GetTokenValidityId(TokenValidity tokenValidity)
        {
            Type type = typeof(TokenValidity);
            if (!Enum.IsDefined(type, tokenValidity))
            {
                throw new ArgumentOutOfRangeException($"Enumeration value not defined (Enumeration Type: {type.Name}, Integer Value: {(int)tokenValidity}).");
            }
            if (tokenValidity == TokenValidity.Undefined)
            {
                throw new InvalidOperationException($"No corresponding ID exists for enumeration value (Enumeration Type: {type.Name}, Value: {Enum.GetName(type, tokenValidity)}({(int)tokenValidity})).");
            }
            if (TokenValidityIds == null || TokenValidityIds.Value == null)
            {
                throw new NullReferenceException($"Lazy object {nameof(TokenValidityIds)} is null or has a null value.");
            }
            if (!TokenValidityIds.Value.ContainsKey(tokenValidity))
            {
                throw new InvalidOperationException($"ID not found for enumeration value (Enumeration Type: {type.Name}, Value: {Enum.GetName(type, tokenValidity)}({(int)tokenValidity})).");
            }
            return TokenValidityIds.Value[tokenValidity];
        }

        [Trace]
        private Token MapToken(TOKEN_STORE entity)
        {
            if (entity == null)
            {
                return null;
            }
            var translator = new TokenEnumTranslator();
            var token = new Token()
            {
                Attempts = entity.ATTEMPTS.ToInt(),
                Created = entity.CREATED,
                Expiration = entity.EXPIRATION,
                Id = entity.TOKENSTOREID.ToInt(),
                MaxAttempts = entity.MAXATTEMPTS.ToInt(),
                NotValidBefore = entity.NOTVALIDBEFORE,
                TokenValidity = translator.TranslateTokenValidity(entity.TOKEN_VALIDITY.TOKENVALIDITYCODE),
                TokenValue = entity.TOKENVALUE?.Trim()
            };
            return token;
        }

        [Trace]
        private IEnumerable<TOKEN_STORE> ResolveActiveTokens()
        {
            var indeterminateId = GetTokenValidityId(TokenValidity.Indeterminate);
            bool needsSaving = false;
            bool include;
            foreach (var token in context.TOKEN_STORE.Where(x => (x.TOKENVALIDITYID <= 0) || (x.TOKENVALIDITYID == indeterminateId)))
            {
                include = true;
                if(token.EXPIRATION.CompareTo(DateTime.Now) <= 0)
                {
                    if (include) include = false;
                    if (!needsSaving) needsSaving = true;
                    token.TOKENVALIDITYID = GetTokenValidityId(TokenValidity.Expired);
                }
                else if (token.ATTEMPTS >= token.MAXATTEMPTS)
                {
                    if (include) include = false;
                    if (!needsSaving) needsSaving = true;
                    token.TOKENVALIDITYID = GetTokenValidityId(TokenValidity.MaxAttemptsReached);
                }
                if (include)
                {
                    yield return token;
                }
            }
            if (needsSaving)
            {
                context.SaveChanges();
            }
        }
    }
}
