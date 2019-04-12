using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Users
{
    public class SiteSessionConfig
    {
        private readonly ISiteRepository _siteRepository;
        private readonly IUserRepository _userRepository;

        public string SUID { get; private set; }

        private UserSession _userSession;
        public UserSession UserSession
        {
            get
            {
                if (_userSession == null)
                {
                    _userSession = _userRepository.FindUserSessionDetailBySUID(SUID);
                }
                return _userSession;
            }
        }

        public int CompanyId
        {
            get
            {
                var proxy = UserSession.ProxyCompany;
                var company = UserSession.Company;
                var channelId = ChannelPartnerId;
                int companyId = proxy.Id;
                if (companyId == 0) companyId = company.Id;
                if (companyId == 0) companyId = channelId;
                return companyId;
            }
        }

        private readonly string _basePath;
        private string _webFilePath;
        public string WebFilePath
        {
            get
            {
                if (string.IsNullOrEmpty(_webFilePath))
                {
                    _webFilePath = _basePath + "/images/";
                }
                return _webFilePath;
            }
        }

        private ICollection<string> _css;

        /// <summary>
        /// Custom CSS files that should be loaded for the active session
        /// </summary>
        public ICollection<string> CSS
        {
            get
            {
                if (_css == null)
                {
                    _css = new List<string>();
                    var ids = _siteRepository.GetCustomCSSIds(SUID, CompanyId).Distinct();
                    foreach (var item in ids)
                    {
                        var sb = new StringBuilder();
                        sb.Append(WebFilePath);
                        sb.Append(item);
                        sb.Append(".css");
                        _css.Add(sb.ToString());
                    }
                }
                return _css;
            }
            set { _css = value; }
        }

      
        public string UrlDomainPrefix { get; private set; }

        public SiteSessionConfig(ISiteRepository siteRepository, IUserRepository userRepository, Uri request, string suid = "")
        {
            SUID = suid;
            UrlDomainPrefix = request.GetSubdomain();
            _basePath = request.GetLeftPart(UriPartial.Authority);
            _siteRepository = siteRepository;
            _userRepository = userRepository;
        }

        private int _channelPartnerId;
        public int ChannelPartnerId
        {
            get
            {
                if (_channelPartnerId == 0)
                {
                    _channelPartnerId = _siteRepository.GetChannelPartnerId(UrlDomainPrefix);
                }
                return _channelPartnerId;
            }
        }

    }
}
