using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.NetSuite;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Users.Validation;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Users
{
    public class UserSession : BaseEntity
    {
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILegacyRepository _legacyRepository;
        private const string BEARER_TOKEN = "BEARER_TOKEN";

        public string LoginId { get; set; }
        public string SUID { get; private set; }
        public int UserId { get; set; }

        private Role _role;
        public Role Role
        {
            get
            {
                if (_role != null) return _role;
                _role = _userRepository.GetRoleBySUID(SUID);
                return _role;
            }
            set { _role = value; }
        }

        private Role _parentRole;
        public Role ParentRole
        {
            get
            {
                if (_parentRole != null) return _parentRole;
                _parentRole = _userRepository.GetParentRoleBySUID(SUID);
                return _parentRole;
            }
            set { _parentRole = value; }
        }

        private Company _company;
        public Company Company
        {
            get
            {
                if (_company != null) return _company;
                _company = _userRepository.GetCompanyBySUID(SUID);
                return _company;
            }
            set { _company = value; }
        }

        private Company _proxyCompany;
        public Company ProxyCompany
        {
            get
            {
                if (_proxyCompany != null) return _proxyCompany;
                _proxyCompany = _userRepository.GetProxyCompanyBySUID(SUID);
                return _proxyCompany;
            }
            set { _proxyCompany = value; }
        }

        private BrokerPartner _brokerPartner;
        public BrokerPartner BrokerPartner
        {
            get
            {
                if (_brokerPartner != null) return _brokerPartner;
                _brokerPartner = _companyRepository.GetBrokerPartnerByCompanyId(Company.Id);
                return _brokerPartner;
            }
            set { _brokerPartner = value; }
        }


        private EquityHolder _proxyEquityHolder;
        public EquityHolder ProxyEquityHolder
        {
            get
            {
                if (_proxyEquityHolder != null) return _proxyEquityHolder;
                _proxyEquityHolder = _userRepository.GetProxyEquityHolderBySUID(SUID);
                return _proxyEquityHolder;
            }
            set { _proxyEquityHolder = value; }
        }

        private string _sociousReturnURL;
        public string SociousReturnURL
        {
            get
            {
                if (_sociousReturnURL != null) return _sociousReturnURL;
                var community = new CommunitySession(_userRepository,_legacyRepository,this);
                _sociousReturnURL = community.ReadSavedReturnURL();
                return _sociousReturnURL;
            }
            set { _sociousReturnURL = value; }
        }

        private bool? _passwordMustChange;
        public bool PasswordMustChange
        {
            get
            {
                if (_passwordMustChange == null) _passwordMustChange = _userRepository.PasswordMustChange(LoginId);
                return _passwordMustChange.Value;
            }
            set { _passwordMustChange = value; }
        }

        private bool? _isEmployeeOnly;
        /// <summary>
        /// Is this user an employee and only an employee?
        /// For use with participant portal redirects.
        /// </summary>
        public bool IsEmployeeOnly
        {
            get
            {
                if (_isEmployeeOnly == null)
                {
                    _isEmployeeOnly = _userRepository.CheckEmployeeOnlyRole(UserId);
                }
                return _isEmployeeOnly.Value;
            }
            set { _isEmployeeOnly = value; }
        }

        private bool? _shouldUseLegacyPortal;
        /// <summary>
        /// Should this user use the old participant portal?
        /// </summary>
        public bool UseLegacyParticipantPortal
        {
            get
            {
                if (_shouldUseLegacyPortal.HasValue) return _shouldUseLegacyPortal.Value;
                var company = Company;
                if (company.Id == 0)
                {
                    return _userRepository.ShouldUseLegacyPortal(UserId, 0);    
                }
                var proxyCompany = ProxyCompany;
                if (proxyCompany.Id == 0)
                {
                    return _userRepository.ShouldUseLegacyPortal(UserId, company.Id);    
                }
                return _userRepository.ShouldUseLegacyPortal(UserId, proxyCompany.Id);    
            }
            set { _shouldUseLegacyPortal = value; }
        }

        public bool HasSeenCompanyConfigErrors
        {
            get { return _legacyRepository.ReadSessionVar(SUID, "SEEN_MKTPRICE_NOTIFY") == "Y"; }
        }

        public bool HasSeenESPPConfigErrors
        {
            get { return _legacyRepository.ReadSessionVar(SUID, "SEEN_OP_NOTIFY") == "Y"; }
        }

        private bool? _isSso;
        /// <summary>
        /// Is this user configured for SSO?
        /// </summary>
        public bool IsSSOEnabled
        {
            get
            {
                if (_isSso == null)
                {
                    _isSso = _userRepository.CheckSSO(LoginId);
                }
                return _isSso.Value;
            }
            set { _isSso = value; }
        }

        public string SSOUnauthorizedRedirectURL
        {
            get
            {
                if (!IsSSOEnabled) return "";
                var provider = _userRepository.GetSSOProvider(SUID);
                return provider.AuthFailURL;
            }
        }

        public UserSession(IUserRepository userRepository, ICompanyRepository companyRepository, ILegacyRepository legacyRepository, string suid)
        {
            _userRepository = userRepository;
            _legacyRepository = legacyRepository;
            _companyRepository = companyRepository;
            SUID = suid;
        }

        [Trace]
        public void MapNetSuiteSSO()
        {
            if (Role.Id != (int)RoleEnum.Stock_Option_Admin) return;

            // make sure we only have 1 available company and 1 available role, otherwise bail
            var availableRoleCount = _userRepository.GetAvailableRoles(UserId).Count;
            if (availableRoleCount != 1) return;
            var availableCompanyCount = _userRepository.GetAvailableProxyCompaniesBySUID(SUID, Role.Id).Count;
            if (availableCompanyCount != 1) return;
            
            var mapping = _userRepository.GetNetSuiteMapping(UserId, Role.Id, Company.Id);

            var nsSsoCreds = new SsoCredentials();
            nsSsoCreds.email = mapping.EmailAddress;
            nsSsoCreds.password = "easi2suite";
            nsSsoCreds.account = "3434883";
            nsSsoCreds.partnerId = "3434883";

            var recordRef = new RecordRef();
            recordRef.internalId = "14";
            nsSsoCreds.role = recordRef;

            var nsCrypto = new NetSuiteCrypto();
            var authToken = nsCrypto.CreateAuthToken(Company.Id.ToString(CultureInfo.InvariantCulture), LoginId);
            nsSsoCreds.authenticationToken = authToken;

            var port = new NetSuiteService();
            var response = port.mapSso(nsSsoCreds);

            if (response.status.isSuccess)
            {
                _userRepository.SetNetSuiteMapping(UserId,Role.Id,Company.Id,mapping.EmailAddress,"14");
            }
        }

        [Trace]
        public void AcknowledgeCompanyConfigErrors()
        {
            _legacyRepository.RegisterSessionVar(SUID, "SEEN_MKTPRICE_NOTIFY","Y");                
        }

        [Trace]
        public void AcknowledgeESPPConfigErrors()
        {
            _legacyRepository.RegisterSessionVar(SUID, "SEEN_OP_NOTIFY", "Y");                       
        }

        [Trace]
        public bool AssignRole(int roleId)
        {
            _legacyRepository.ClearRoleSessionVars(Id);
            //_userRepository.LogoutOtherSessions(SUID,LoginId);
            _userRepository.ResetUserRole(SUID);
            if (_userRepository.IsRoleAvailable(UserId,roleId))
            {
                var registrationVars = new Dictionary<string, string>();
                registrationVars.Add("COMPANYCOUNTRY", "USA");
                registrationVars.Add("PROXY_EQUITYHOLDER_USERID", UserId.ToString(CultureInfo.InvariantCulture));
                registrationVars.Add("ROLECOUNT", _userRepository.GetRoleCount(UserId).ToString());
                registrationVars.Add("VALIDIPADDRESS", "Y");
                _legacyRepository.RegisterMultipleSessionVars(SUID, registrationVars);
 
                _userRepository.AssignRoleToUser(SUID, roleId);

                // legacy SA support
                if (Role.Id == 1)
                {
                    _legacyRepository.RegisterSessionVar(SUID, "RECENTLYVIEWEDPAGES", "<?xml version=\"1.0\" encoding=\"utf - 16\"?><ArrayOfListItem xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"></ArrayOfListItem>");
                }

                return true;
            }

            return false;
        }

        [Trace]
        public AssignCompanyResult AssignCompany(int companyId)
        {
            _legacyRepository.ClearCompanySessionVars(Id);
            // clear out the logi session and data discovery session
            _userRepository.ClearLogiSessionIdAndDataDiscoverySessionId(SUID);
            // IMPLEMENT LOCK MECHANISM
            //_userRepository.LogoutOtherSessions(SUID, LoginId);
            if (Role.Id == 0) return AssignCompanyResult.MissingRole; 
            if (Role.CompanyRequired)
            {
                if (_userRepository.IsCompanyAvailable(UserId,Role.Id,companyId))
                {
                    var success = _userRepository.AssignCompanyToUser(SUID, companyId);
                    if (success)
                    {
                        // check to see if they're suspended
                        if (!Company.IsActive) return AssignCompanyResult.CompanySuspended;

                        string country = string.IsNullOrEmpty(Company.CompanyAddress.Country) ? "USA" : Company.CompanyAddress.Country;
                        _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDERID");
                        _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID");
                        _legacyRepository.RemoveSessionVar(SUID, "PROXY_COMPANYID");
                        _legacyRepository.RemoveSessionVar(SUID, "COMPANYCOUNT");
                        _legacyRepository.RemoveSessionVar(SUID, "COMPANYCOUNTRY");

                        var registrationVars = new Dictionary<string, string>();
                        registrationVars.Add("PROXY_EQUITYHOLDER_USERID", UserId.ToString(CultureInfo.InvariantCulture));
                        registrationVars.Add("PROXY_COMPANYID", Company.Id.ToString(CultureInfo.InvariantCulture));
                        registrationVars.Add("COMPANYCOUNT", _userRepository.GetCompanyCount(UserId, Role.Id).ToString());
                        registrationVars.Add("COMPANYCOUNTRY", country);
                        _legacyRepository.RegisterMultipleSessionVars(Id, UserId, registrationVars);

                        var securityLevel = (int) _userRepository.GetSecurityLevel(UserId, Role.Id, Company.Id);

                        // if company is in setup still. controls two delete buttons. (red flare factory)
                        if ((!Company.SetupPeriodEndDate.HasValue ||
                             Company.SetupPeriodEndDate.Value == new DateTime(0) ||
                             Company.SetupPeriodEndDate.Value > DateTime.Now) &&
                            Role.Id == (int) RoleEnum.Stock_Option_Admin && securityLevel > 1)
                        {
                            securityLevel = 10;
                        }
                        
                        _userRepository.SetSecurityLevel(SUID, securityLevel);
                        
                        return AssignCompanyResult.Success;
                    }
                }
                return AssignCompanyResult.NoAccess;
            }

            // alternate path for non-company required
            var isAssigned = _userRepository.AssignCompanyToUser(SUID, Company.Id);
            if (isAssigned) return AssignCompanyResult.Success;
            return AssignCompanyResult.NoAccess;
        }

        [Trace]
        public AssignCompanyResult AssignProxyCompany(int proxyCompanyId)
        {
            //_userRepository.LogoutOtherSessions(SUID, LoginId);
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_COMPANYID");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDERID");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_FIRSTNAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_MIDDLENAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_LASTNAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID");
            if (!AllowedToProxyCompany(Role.Id)) return AssignCompanyResult.NoAccess;
            var availableProxyCompanies = _userRepository.GetAvailableProxyCompaniesBySUID(SUID, Role.Id);
            var availableIds = availableProxyCompanies.Select(x => x.Id).ToList();
            if (availableIds.Contains(proxyCompanyId))
            {
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_COMPANYID", proxyCompanyId.ToString(CultureInfo.InvariantCulture));
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDERID", "0");
                if (!Role.ProxyEquityHolderRequired)
                {
                    var proxyEquityholder = _userRepository.GetProxyEquityHolderBySUID(SUID);
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDERID", proxyEquityholder.Id.ToString(CultureInfo.InvariantCulture));
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_FIRSTNAME", proxyEquityholder.FirstName);
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_MIDDLENAME", proxyEquityholder.MiddleName);
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_LASTNAME", proxyEquityholder.LastName);
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID", proxyEquityholder.UserId.ToString(CultureInfo.InvariantCulture));
                }

                // check for suspended proxy company
                if (!ProxyCompany.IsActive) return AssignCompanyResult.CompanySuspended;

                return AssignCompanyResult.Success;
            }
            return AssignCompanyResult.NoAccess;
        }

        [Trace]
        public bool AssignProxyEquityHolder(int proxyEquityHolderId, string bearerToken)
        {
            //_userRepository.LogoutOtherSessions(SUID, LoginId);
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDERID");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_FIRSTNAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_MIDDLENAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_LASTNAME");
            _legacyRepository.RemoveSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID");
            _legacyRepository.RemoveSessionVar(SUID, BEARER_TOKEN);
            if (!AllowedToProxyEquityHolder(Role.Id)) return false;
            var availableProxies = _userRepository.GetAvailableProxyEquityHolderIds(ProxyCompany.Id);
            if (availableProxies.Contains(proxyEquityHolderId))
            {
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDERID", proxyEquityHolderId.ToString(CultureInfo.InvariantCulture));
                var proxyEquityholder = _userRepository.GetProxyEquityHolderBySUID(SUID);
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_FIRSTNAME", proxyEquityholder.FirstName);
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_MIDDLENAME", proxyEquityholder.MiddleName);
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_LASTNAME", proxyEquityholder.LastName);
                _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID", proxyEquityholder.UserId.ToString(CultureInfo.InvariantCulture));
                _legacyRepository.RegisterSessionVar(SUID, BEARER_TOKEN, bearerToken);

                return true;
            }
            return false;
        }

        [Trace]
        public List<EquityHolder> GetAvailableProxyEquityHolders(string searchTerm, int limit = 100)
        {
            RoleEnum myRole = (RoleEnum) Role.Id;
            RoleEnum parentRole = (RoleEnum) ParentRole.Id;

            bool useBrokerStyleLookup = false;
            bool useParticipantStyleLookup = false;

            if (myRole == RoleEnum.Advisor || myRole == RoleEnum.Brokerage_Operations ||
                parentRole == RoleEnum.Brokerage_Operations || myRole == RoleEnum.Broker_CSR ||
                parentRole == RoleEnum.Broker_CSR) useBrokerStyleLookup = true;

            if (myRole == RoleEnum.CSR_Read_Only || parentRole == RoleEnum.CSR_Read_Only ||
                myRole == RoleEnum.Stock_Option_Admin || parentRole == RoleEnum.Stock_Option_Admin)
                useParticipantStyleLookup = true;

            if (!useBrokerStyleLookup && !useParticipantStyleLookup) return new List<EquityHolder>();

            var equityholders = new List<EquityHolder>();

            if (useBrokerStyleLookup)
            {
                // setting user ID to zero as per WI 7795. See Jody about the permanent fix he comes up with.
                equityholders = _userRepository.GetAvailableProxyEquityHoldersByBroker(Company.Id, ProxyCompany.Id, 0, searchTerm, limit);
            }
            if (useParticipantStyleLookup)
            {
                equityholders = _userRepository.GetAvailableProxyEquityHoldersByCompany(ProxyCompany.Id, searchTerm, limit);
            }

            return equityholders;
        }

        /// <summary>
        /// Intended for use ONLY by SSO logins. Otherwise, use the standard OAuth2 login process
        /// </summary>
        /// <param name="loginId">Passed in via SSO</param>
        /// <param name="password">Password for SSO LoginID</param>
        /// <param name="roleId"></param>
        /// <param name="companyId"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        [Trace]
        public bool ManualLogin(string loginId, string password, int roleId, int companyId, string ipAddress)
        {
            int maxLogins = ConfigurationManager.AppSettings["LOGIN_MAX_ATTEMPTS"].ToInt();
            int passwordExpireDays = ConfigurationManager.AppSettings["PASSWORD_EXPIRE_DAYS"].ToInt();
            string correctPassword = _userRepository.GetPassword(loginId);

            if (correctPassword == password)
            {
                SUID = _userRepository.RegisterManualSession(loginId, maxLogins, passwordExpireDays, ipAddress);
                _userRepository.LogoutStaleSSOSessions(SUID);
                return true;
            }

            _userRepository.UpdateFailedManualSession(loginId, maxLogins);

            return false;
        }

        /// <summary>
        /// Helper method to register a user for the participant portal. Only works if they have ONLY the employee role and ONE company.
        /// </summary>
        /// <returns></returns>
        [Trace]
        public string AssignParticipantCompanyRole(string bearerToken)
        {
            //_userRepository.LogoutOtherSessions(SUID, LoginId);
            var success = AssignRole((int)RoleEnum.Employee);
            if (success)
            {
                int companyId = _userRepository.GetParticipantCompanyId(LoginId);
                var companyAssignmentResult = AssignCompany(companyId);
                if (companyAssignmentResult == AssignCompanyResult.Success)
                {
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_COMPANYID", companyId.ToString(CultureInfo.InvariantCulture));
                    _legacyRepository.RegisterSessionVar(SUID, "PROXY_EQUITYHOLDER_USERID", UserId.ToString(CultureInfo.InvariantCulture));
                    _legacyRepository.RegisterSessionVar(SUID, BEARER_TOKEN, bearerToken);
                }
                return companyAssignmentResult.GetDescription();
            }
            return AssignCompanyResult.MissingRole.GetDescription();
        }

        [Trace]
        private bool AllowedToProxyCompany(int roleId)
        {
            // validate we are allowed to choose proxy companies
            int r1 = (int)RoleEnum.CSR_Read_Only;
            int r2 = (int)RoleEnum.Broker_CSR;
            int r3 = (int)RoleEnum.Employee;
            List<int> acceptableRoles = new List<int> { r1, r2, r3, (int)RoleEnum.NewAdvisor };
            return acceptableRoles.Contains(roleId);
        }

        [Trace]
        private bool AllowedToProxyEquityHolder(decimal roleId)
        {
            // validate we are allowed to choose proxy equityhodlers
            int r1 = (int)RoleEnum.CSR_Read_Only;
            int r2 = (int)RoleEnum.Broker_CSR;
            int r3 = (int)RoleEnum.Employee;
            int r4 = (int)RoleEnum.Brokerage_Operations;
            List<decimal> acceptableRoles = new List<decimal> { r1, r2, r3, r4 };
            if (!acceptableRoles.Contains(roleId)) return false;
            return true;
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new UserSessionValidator();
            return validator.Validate(this);
        }
    }
}
