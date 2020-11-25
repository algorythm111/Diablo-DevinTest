using System;
using System.Web;
using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users.Validation;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class CommunitySession : BaseEntity
    {
        public new int Id
        {
            get { return Session.Id; }
        }

        private readonly IUserRepository _userRepository;
        private readonly ILegacyRepository _legacyRepository;
        
        public string SUID { get; private set; }
        public UserSession Session { get; private set; }
        public decimal FederatedCompanyId { get; private set; }

        public string FederatedUserId
        {
            get { return Session.UserId + "_" + FederatedCompanyId; }
        }

        public string Payload
        {
            get
            {
                string payload = "user=" + FederatedUserId + "&timestamp=" + DateTime.Now.ToUnixEpochTimeSeconds();
                return AES.Encrypt(payload, EncryptionKey, "1234567890123456");
            }
        }

        private string _encryptionkey;
        public string EncryptionKey
        {
            get
            {
                if (_encryptionkey != null) return _encryptionkey;
                _encryptionkey = _userRepository.GetCommunityEncryptionKey();
                return _encryptionkey;
            }
        }

        public CommunitySession(IUserRepository userRepository, ILegacyRepository legacyRepository, UserSession session)
        {
            _userRepository = userRepository;
            Session = session;
            SUID = session.SUID;
            _legacyRepository = legacyRepository;
        }

        [Transaction]
        public string InputReturnURL(string encryptedPayload)
        {
            string payload = AES.Decrypt(encryptedPayload, EncryptionKey, "1234567890123456");
            string returnUrl = payload.Replace("returnpath=", "").Replace("\0", "");

            if (Session.UserId == 0 || Session.Role.Id == 0 || Session.Company.Id == 0) return "";
            return returnUrl;
        }

        [Transaction]
        public string ModifiedReturnURL(string inputUrl)
        {
            string returnUrl = inputUrl;
            if (inputUrl.Contains("?"))
            {
                returnUrl += "&v=";
            }
            else
            {
                returnUrl += "?v=";
            }

            string encodedPayload = HttpUtility.UrlEncode(Payload);
            returnUrl = returnUrl + encodedPayload;
            _legacyRepository.RegisterSessionVar(SUID, "RETURNURL", returnUrl);
            return returnUrl;
        }

        [Transaction]
        public string ReadSavedReturnURL()
        {
            string returnUrl = _legacyRepository.ReadSessionVar(SUID, "RETURNURL");
            return returnUrl;
        }

        [Transaction]
        public void Register()
        {
            FederatedCompanyId = _userRepository.RegisterCommunityUser(Session.UserId, Session.Company.Id);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new CommunitySessionValidator();
            return validator.Validate(this);
        }
    }
}
