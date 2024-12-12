module account {
    function serviceFn(acctProfileGatewaySvc, gatewaySvc, accountSvc, $q, $window, profileState, roleEnum) {
        this.gateway = acctProfileGatewaySvc;
        this.state = profileState;
        this.roleEnum = roleEnum;
        this.state.clear(); // nuke the stored state of the profile when we get here, as we're changing stuff

        this.uiPrefs = {};

        
        this.roleList = [];
        this.companyList = [];
        this.proxyCompanyList = [];
        this.proxyEquityholderList = [];
        this.isValid = false;

        this.selectedRole = {};
        this.selectedCompany = {};
        this.selectedProxyCompany = {};
        this.selectedProxyEquityholder = {};

        this.roleSpinner = { active: false };
        this.companySpinner = { active: false };
        this.proxyCompanySpinner = { active: false };
        this.proxyEquityholderSpinner = { active: false };
        this.continueButtonSpinner = { active: false };

        this.profileChanged = false;

        this.errMessage = '';

        this.selectRole = () => {
            const defer = $q.defer();
            this.isValid = false;
            this.companySpinner.active = true;
            const roleId = this.selectedRole.id;
            this.state.roleId = roleId;
            this.errMessage = '';
            this.selectedCompany = null;
            this.selectedProxyCompany = null;
            this.selectedProxyEquityholder = null;
            const promise = this.gateway.setRole(roleId);
            promise.then(() => {
                if (this.selectedRole.companyRequired) {
                    this.initializeCompanies();
                } else {
                    this.companySpinner.active = false;
                    this.profileChanged = false;
                    this.state.reload(true);
                    this.isValid = true;
                }
                defer.resolve();
            });
            promise.catch(err => {
                this.state.roleId = 0;
                // fatal error, redirecet to login
                console.log(err);
                this.redirectToLogin();
            });
            return defer.promise;
        };

        this.selectCompany = () => {
            const defer = $q.defer();
            if (!this.selectedCompany) {
                defer.resolve();
                return defer.promise;
            }
            this.errMessage = '';
            this.selectedProxyCompany = null;
            this.isValid = false;
            this.proxyCompanySpinner.active = true;
            const companyId = this.selectedCompany.id;
            this.state.companyId = companyId;
            const promise = this.gateway.setCompany(companyId);
            this.continueButtonSpinner.active = true;
            promise.then(() => {
                if (this.selectedRole.proxyCompanyRequired) {
                    this.initializeProxyCompanies();
                } else {

                    if (this.companyList.length === 1 && !this.profileChanged) {
                        const stateReloadPromise = this.state.reload(true);
                        stateReloadPromise.finally(() => {
                            this.proxyCompanySpinner.active = false;
                            this.continueButtonSpinner.active = false;
                            if (!this.selectedRole) {
                                this.errMessage = "Invalid role";
                                return;
                            }
                            this.redirect();
                        });
                    } else {
                        this.profileChanged = false;
                        this.state.reload(true).finally(() => {
                            this.proxyCompanySpinner.active = false;
                            this.continueButtonSpinner.active = false;
                            this.isValid = true;
                        });
                    }
                }
                defer.resolve();
            });
            promise.catch(err => {
                this.state.companyId = 0;
                if (err.status === 400) {
                    const errText = err.data.message;
                    if (errText === 'CompanySuspended') {
                        this.errMessage = 'Your company is currently suspended. Please contact Certent Customer Support.';
                        this.proxyCompanySpinner.active = false;
                        this.selectedCompany = null;
                    }
                } else {
                    this.redirectToLogin();
                }
                
            });
            return defer.promise;
        };

        this.selectProxyCompany = () => {
            const defer = $q.defer();
            if (!this.selectedProxyCompany) {
                defer.resolve();
                return defer.promise;
            }
            this.isValid = false;
            this.proxyEquityholderSpinner.active = true;
            this.errMessage = '';
            const proxyCompanyId = this.selectedProxyCompany.id;
            this.state.proxyCompanyId = proxyCompanyId;
            const promise = this.gateway.setProxyCompany(proxyCompanyId);
            this.continueButtonSpinner.active = true;
            promise.then(() => {
                const stateReloadPromise = this.state.reload(true);
                stateReloadPromise.finally(() => {
                    if (!this.selectedRole.proxyEquityHolderRequired) {
                        this.continueButtonSpinner.active = false;
                        this.isValid = true;
                    }
                    this.proxyEquityholderSpinner.active = false;
                    defer.resolve();
                });
            });
            promise.catch(err => {
                this.state.proxyCompanyId = 0;
                if (err.status === 400) {
                    const errText = err.data.message;
                    if (errText === 'CompanySuspended') {
                        this.errMessage = 'Your company is currently suspended. Please contact Certent Customer Support.';
                        this.proxyEquityholderSpinner.active = false;
                        this.selectedProxyCompany = null;
                    }
                } else {
                    this.redirectToLogin();
                }
            });
            return defer.promise;
        };

        this.selectProxyEquityholder = () => {
            const defer = $q.defer();
            if (!this.selectedProxyEquityholder) {
                defer.resolve();
                return defer.promise;
            }
            this.isValid = false;
            this.proxyEquityholderSpinner.active = true;
            this.errMessage = '';
            const proxyEquityholderId = this.selectedProxyEquityholder.id;
            this.state.proxyEquityholderId = proxyEquityholderId;
            const promise = this.gateway.setProxyEquityholder(proxyEquityholderId);
            this.continueButtonSpinner.active = true;
            promise.then(() => {
                this.state.reload(true).finally(() => {
                    this.continueButtonSpinner.active = false;
                    this.isValid = true;
                    this.proxyEquityholderSpinner.active = false;
                });
                defer.resolve();
            });
            promise.catch(err => {
                this.state.proxyEquityholderId = 0;
                console.log(err);
                this.proxyEquityholderSpinner.active = false;
                this.errMessage = this.selectedProxyEquityholder.firstName + ' ' + this.selectedProxyEquityholder.lastName + ' cannot be selected';
                this.selectedProxyEquityholder = null;
            });
            return defer.promise;
        };


        this.initialize = () => {
            this.initializeUIPrefs();
            this.state.clear();
            const rolePromise = this.initializeRoles();
            const acctPromise = accountSvc.getAccountPromise();
            // wait to see if we already have a role/company/prox
            let acct;
            $q.all([rolePromise, acctPromise]).then(values => {
                acct = values[1];
                if (acct.role.id > 0 && acct.company.id > 0) this.profileChanged = true;
                // haz role?
                let setRolePromise;
                if (acct.role.id > 0 && acct.role.name !== "Report Builder") {
                    // set the role in the session
                    this.selectedRole = acct.role;
                    setRolePromise = this.selectRole(acct.role.id);
                    // when that's done, haz company?
                    if (this.selectedRole.companyRequired) {
                        $q.all([setRolePromise]).then(() => {
                            if (acct.company.id > 0) {
                                // set the company in the session
                                this.selectedCompany = { id: acct.company.id, value: acct.company.companyName };
                                const setCompanyPromise = this.selectCompany(acct.company.id);
                                // when that's done, haz proxy company? only do this if the role requires a proxy company
                                if (this.selectedRole.proxyCompanyRequired) {
                                    $q.all([setCompanyPromise]).then(() => {
                                        if (acct.proxyCompany.id > 0) {
                                            // set the proxy company in session
                                            this.selectedProxyCompany = { id: acct.proxyCompany.id, value: acct.proxyCompany.companyName };
                                            this.selectProxyCompany(acct.proxyCompany.id);
                                        }

                                    });
                                }
                            }
                        });
                    }
                } else if (values[0].data.length === 1 && values[0].data[0].name !== "Report Builder") {
                    acct = values[0].data[0];
                    this.selectedRole = acct;
                    this.selectRole(acct.id);
                } else if (values[0].data.length === 2) {
                    const indexOfReportBuilder = values[0].data.map(item => { return item.name; }).indexOf('Report Builder');
                    if (indexOfReportBuilder >= 0) {
                        acct = indexOfReportBuilder > 0 ? values[0].data[0] : values[0].data[1];
                        this.selectedRole = acct;
                        this.selectRole(acct.id);
                    }
                }
            });

        };

        this.initializeRoles = () => {
            this.roleSpinner.active = true;
            const promise = this.getRoleList();
            promise.then(result => {
                result.data.forEach(role => {
                    if (role.name !== "Report Builder") {
                        this.roleList.push(role);
                    }
                });
                this.roleSpinner.active = false;
            });
            promise.catch(err => {
                console.log(err);
                this.redirectToLogin();
            });
            return promise;
        };

        this.initializeCompanies = () => {
            this.companySpinner.active = true;
            this.state.companyId = 0;
            const promise = this.getCompanyList();
            promise.then(result => {
                this.companyList = gatewaySvc.propToArray(result.data);              
                this.companySpinner.active = false;
                // Removing this because selecting a default company causes a duplicate request 
                // In the case we come from legacy from the report builder role one of those requests were failing.
                if (this.companyList.length === 1 && !this.profileChanged) {
                    this.selectedCompany = this.companyList[0];
                    this.selectCompany();
                }
                
            });
            promise.catch(err => {
                console.log(err);
                this.redirectToLogin();
            });
            return promise;
        };

        this.initializeProxyCompanies = () => {
            this.proxyCompanySpinner.active = true;
            this.state.proxyCompanyId = 0;
            const promise = this.getProxyCompanyList();
            promise.then(result => {
                this.proxyCompanyList = gatewaySvc.propToArray(result.data);
                this.proxyCompanySpinner.active = false;
                if (this.proxyCompanyList.length === 1) {
                    this.selectedProxyCompany = this.proxyCompanyList[0];
                    this.selectProxyCompany();
                }
            });
            promise.catch(err => {
                console.log(err);
                this.redirectToLogin();
            });
            return promise;
        };

        this.initializeUIPrefs = () => {
            const promise = this.getUIPrefs();
            promise.then(result => {
                this.uiPrefs = result;
            });
            promise.catch(err => {
                console.log(err);
                this.redirectToLogin();
            });
        };

        // API calls
        this.getRoleList = () => {
            const roleListPromise = this.gateway.getRolesPromise();
            return roleListPromise;
        };

        this.getCompanyList = () => {
            const companyListPromise = this.gateway.getCompaniesPromise();
            return companyListPromise;
        };

        this.getProxyCompanyList = () => {
            const proxyCompanyListPromise = this.gateway.getProxyCompaniesPromise();
            return proxyCompanyListPromise;
        };

        this.getProxyEquityholderList = searchTerm => {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            this.isValid = false;
            const proxyEquityHolderListPromise = this.gateway.getProxyEquityholdersPromise(searchTerm);
            proxyEquityHolderListPromise.then(data => {
                this.proxyEquityholder = data;
                return data;
            });
            return proxyEquityHolderListPromise;
        };

        this.getUIPrefs = () => {
            const prefsPromise = this.gateway.getAccountUiPromise();
            return prefsPromise;
        };

        this.equityholderTypeAheadFormat = model => {
            if (this.proxyEquityholder && this.proxyEquityholder.constructor === Array) {
                for (let i = 0; i < this.proxyEquityholder.length; i++) {
                    const cur = this.proxyEquityholder[i] as settings.company.dtos.IEquityHolderDto;
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        // redirects
        this.redirect = () => {
            this.state.initialized = true;
            if (this.selectedRole.id === 1) {
                this.redirectToSA();
            }
            else if (this.selectedRole.id === 2) {
                this.redirectToPortal();
            }
            else if ([this.roleEnum.Section_16_Filer, this.roleEnum.Section_16_Setup].indexOf(this.selectedRole.id) > -1) {
                this.redirectToSection16Portal()
            }
            else if ([this.roleEnum.InvestorSysAdmin, this.roleEnum.InvestorAdmin, this.roleEnum.InvestorPartner, this.roleEnum.InvestorAssociate].indexOf(this.selectedRole.id) > -1) {
                this.redirectToInvestorView();
            }
            else if (this.selectedProxyEquityholder?.id > 0) {
                this.redirectToPortal();
            } else {
                this.redirectToHome();
            }
            
        };

        this.redirectToLogin = () => {
            $window.location.href = '/EM/Account/Login';
        };

        this.redirectToHome = () => {
            $window.location.href = '/EM/home/index';
        };

        this.redirectToSA = () => {
            accountSvc.getAccountPromise().then(acct => {
                const url = '/sys/system_admin/companylist.aspx?SUID=' + acct.suid;
                $window.location.href = url;
            });
        };

        this.redirectToSection16Portal = () => {
            const promise = this.getUIPrefs();
            promise.then(acctUi => {
                //let url = `${acctUi.section16PortalUrl}?token=${document.cookie.split("AccessToken=")[1].split("&")[0]}`;
                $window.location.href = '/EM/Account/SignInSection16Portal';
            });
        };

        this.redirectToInvestorView = () => {
            const promise = this.getUIPrefs();
            promise.then(acctUi => {
               // let url = `${acctUi.investorViewUrl}?token=${document.cookie.split("AccessToken=")[1].split("&")[0]}`;
                $window.location.href = '/EM/Account/SignInInvestorView';
            });
        };

        this.redirectToPortal = () => {
            const promise = this.getUIPrefs();
            promise.then(acctUi => {
                let url;
                if (!acctUi.useLegacyParticipantPortal) {
                    url = `/sys/ParticipantPortal2?sessionid=${acctUi.sessionID}`;
                    $window.location.href = url;
                } else {
                    url = '/sys/participant/default.aspx?suid=' + acctUi.suid;
                    $window.location.href = url;
                }
            });
        };

    }

    serviceFn.$inject = ["acctProfileGatewaySvc", "gatewaySvc", "accountSvc", "$q", "$window", "profileState", "roleEnum"];
    accountModule.service('acctProfileSvc', serviceFn);
    //angular.module('account').service('acctProfileSvc', serviceFn);
}
