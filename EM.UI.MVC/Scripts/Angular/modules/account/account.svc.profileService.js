(function() {
    angular.module('account').service('acctProfileSvc',serviceFn);

    serviceFn.$inject = ["acctProfileGatewaySvc", "gatewaySvc", "accountSvc", "$q", "$window", "profileState"];
    function serviceFn(acctProfileGatewaySvc, gatewaySvc, accountSvc, $q, $window, profileState) {
        var me = this;
        me.gateway = acctProfileGatewaySvc;
        me.state = profileState;
        me.state.clear(); // nuke the stored state of the profile when we get here, as we're changing stuff

        me.uiPrefs = {};

        me.roleList = [];
        me.companyList = [];
        me.proxyCompanyList = [];
        me.proxyEquityholderList = [];
        me.isValid = false;

        me.selectedRole = {};
        me.selectedCompany = {};
        me.selectedProxyCompany = {};
        me.selectedProxyEquityholder = {};

        me.roleSpinner = { active: false };
        me.companySpinner = { active: false };
        me.proxyCompanySpinner = { active: false };
        me.proxyEquityholderSpinner = { active: false };
        me.continueButtonSpinner = { active: false };

        me.profileChanged = false;

        me.errMessage = '';

        me.selectRole = function () {
            var defer = $q.defer();
            me.isValid = false;
            me.companySpinner.active = true;
            var roleId = me.selectedRole.id;
            me.state.roleId = roleId;
            me.errMessage = '';
            me.selectedCompany = {};
            me.selectedProxyCompany = {};
            var promise = me.gateway.setRole(roleId);
            promise.then(function () {
                if (me.selectedRole.companyRequired) {
                    me.initializeCompanies();
                } else {
                    me.companySpinner.active = false;
                    me.profileChanged = false;
                    me.state.reload(true);
                    me.isValid = true;
                }
                defer.resolve();
            });
            promise.catch(function (err) {
                me.state.roleId = 0;
                // fatal error, redirecet to login
                console.log(err);
                me.redirectToLogin();
            });
            return defer.promise;
        }

        me.selectCompany = function () {
            var defer = $q.defer();
            if (!me.selectedCompany) {
                defer.resolve();
                return defer.promise;
            }
            me.errMessage = '';
            me.selectedProxyCompany = {};
            me.isValid = false;
            me.proxyCompanySpinner.active = true;
            var companyId = me.selectedCompany.id;
            me.state.companyId = companyId;
            var promise = me.gateway.setCompany(companyId);
            me.continueButtonSpinner.active = true;
            promise.then(function() {
                if (me.selectedRole.proxyCompanyRequired) {
                    me.initializeProxyCompanies();
                } else {

                    if (me.companyList.length === 1 && !me.profileChanged) {
                        var stateReloadpromise = me.state.reload(true);
                        stateReloadpromise.finally(function() {
                            me.proxyCompanySpinner.active = false;
                            me.continueButtonSpinner.active = false;
                            if (!me.selectedRole) {
                                me.errMessage = "Invalid role";
                                return;
                            }
                            me.redirect();
                        });
                    } else {
                        me.profileChanged = false;
                        me.state.reload(true);
                        me.proxyCompanySpinner.active = false;
                        me.continueButtonSpinner.active = false;
                        me.isValid = true;
                    }
                }
                defer.resolve();
            });
            promise.catch(function (err) {
                me.state.companyId = 0;
                if (err.status === 400) {
                    var errText = err.data.message;
                    if (errText === 'CompanySuspended') {
                        me.errMessage = 'Your company is currently suspended. Please contact Certent Customer Support.';
                        me.proxyCompanySpinner.active = false;
                        me.selectedCompany = null;
                    }
                } else {
                    me.redirectToLogin();
                }
                
            });
            return defer.promise;
        }

        me.selectProxyCompany = function () {
            var defer = $q.defer();
            if (!me.selectedProxyCompany) {
                defer.resolve();
                return defer.promise;
            }
            me.isValid = false;
            me.proxyEquityholderSpinner.active = true;
            me.errMessage = '';
            var proxyCompanyId = me.selectedProxyCompany.id;
            me.state.proxyCompanyId = proxyCompanyId;
            var promise = me.gateway.setProxyCompany(proxyCompanyId);
            me.continueButtonSpinner.active = true;
            promise.then(function() {
                if (!me.selectedRole.proxyEquityHolderRequired) {
                    me.continueButtonSpinner.active = false;
                    me.isValid = true;
                }
                me.proxyEquityholderSpinner.active = false;
                defer.resolve();
            });
            promise.catch(function (err) {
                me.state.proxyCompanyId = 0;
                if (err.status === 400) {
                    var errText = err.data.message;
                    if (errText === 'CompanySuspended') {
                        me.errMessage = 'Your company is currently suspended. Please contact Certent Customer Support.';
                        me.proxyEquityholderSpinner.active = false;
                        me.selectedProxyCompany = null;
                    }
                } else {
                    me.redirectToLogin();
                }
            });
            return defer.promise;
        }

        me.selectProxyEquityholder = function () {
            var defer = $q.defer();
            if (!me.selectedProxyEquityholder) {
                defer.resolve();
                return defer.promise;
            }
            me.isValid = false;
            me.proxyEquityholderSpinner.active = true;
            me.errMessage = '';
            var proxyEquityholderId = me.selectedProxyEquityholder.id;
            me.state.proxyEquityholderId = proxyEquityholderId;
            var promise = me.gateway.setProxyEquityholder(proxyEquityholderId);
            me.continueButtonSpinner.active = true;
            promise.then(function () {
                me.state.reload(true);
                me.continueButtonSpinner.active = false;
                me.isValid = true;
                me.proxyEquityholderSpinner.active = false;
                defer.resolve();
            });
            promise.catch(function (err) {
                me.state.proxyEquityholderId = 0;
                console.log(err);
                me.proxyEquityholderSpinner.active = false;
                me.errMessage = me.selectedProxyEquityholder.firstName + ' ' + me.selectedProxyEquityholder.lastName + ' cannot be selected';
                me.selectedProxyEquityholder = null;
            });
            return defer.promise;
        }


        me.initialize = function () {
            me.initializeUIPrefs();
            me.state.clear();
            var rolePromise = me.initializeRoles();
            var acctPromise = accountSvc.getAccountPromise();
            // wait to see if we already have a role/company/prox
            var acct;
            $q.all([rolePromise, acctPromise]).then(function (values) {
                acct = values[1];
                if (acct.role.id > 0 && acct.company.id > 0) me.profileChanged = true;
                // haz role?
                var setRolePromise;
                if (acct.role.id > 0 && acct.role.name !== "Report Builder") {
                    // set the role in the session
                    me.selectedRole = acct.role;
                    setRolePromise = me.selectRole(acct.role.id);
                    // when that's done, haz company?
                    if (me.selectedRole.companyRequired) {
                        $q.all([setRolePromise]).then(function () {
                            if (acct.company.id > 0) {
                                // set the company in the session
                                me.selectedCompany = { id: acct.company.id, value: acct.company.companyName };
                                var setCompanyPromise = me.selectCompany(acct.company.id);
                                // when that's done, haz proxy company? only do this if the role requires a proxy company
                                if (me.selectedRole.proxyCompanyRequired) {
                                    $q.all([setCompanyPromise]).then(function () {
                                        if (acct.proxyCompany.id > 0) {
                                            // set the proxy company in session
                                            me.selectedProxyCompany = { id: acct.proxyCompany.id, value: acct.proxyCompany.companyName };
                                            me.selectProxyCompany(acct.proxyCompany.id);
                                        }

                                    });
                                }
                            }
                        });
                    }
                } else if (values[0].data.length === 1 && values[0].data[0].name !== "Report Builder") {
                    acct = values[0].data[0];
                    me.selectedRole = acct;
                    me.selectRole(acct.id);
                } else if (values[0].data.length === 2) {
                    var indexOfReportBuilder = values[0].data.map(function (item) { return item.name; }).indexOf('Report Builder');
                    if (indexOfReportBuilder >= 0) {
                        acct = indexOfReportBuilder > 0 ? values[0].data[0] : values[0].data[1];
                        me.selectedRole = acct;
                        me.selectRole(acct.id);
                    }
                }
            });

        }

        me.initializeRoles = function () {
            me.roleSpinner.active = true;
            var promise = me.getRoleList();
            promise.then(function (result) {
                result.data.forEach(function(role) {
                    if (role.name !== "Report Builder") {
                        me.roleList.push(role);
                    }
                });
                me.roleSpinner.active = false;
            });
            promise.catch(function(err) {
                console.log(err);
                me.redirectToLogin();
            });
            return promise;
        }

        me.initializeCompanies = function () {
            me.companySpinner.active = true;
            me.state.companyId = 0;
            var promise = me.getCompanyList();
            promise.then(function (result) {
                me.companyList = gatewaySvc.propToArray(result.data);
                me.companySpinner.active = false;
                // Removing this because selecting a default company causes a duplicate request 
                // In the case we come from legacy from the report builder role one of those requests were failing.
                if (me.companyList.length === 1 && !me.profileChanged) {
                    me.selectedCompany = me.companyList[0];
                    me.selectCompany();
                }
                
            });
            promise.catch(function (err) {
                console.log(err);
                me.redirectToLogin();
            });
            return promise;
        }

        me.initializeProxyCompanies = function () {
            me.proxyCompanySpinner.active = true;
            me.state.proxyCompanyId = 0;
            var promise = me.getProxyCompanyList();
            promise.then(function (result) {
                me.proxyCompanyList = gatewaySvc.propToArray(result.data);
                me.proxyCompanySpinner.active = false;
                if (me.proxyCompanyList.length === 1) {
                    me.selectedProxyCompany = me.proxyCompanyList[0];
                    me.selectProxyCompany();
                }
            });
            promise.catch(function (err) {
                console.log(err);
                me.redirectToLogin();
            });
            return promise;
        }

        me.initializeUIPrefs = function() {
            var promise = me.getUIPrefs();
            promise.then(function(result) {
                me.uiPrefs = result;
            });
            promise.catch(function (err) {
                console.log(err);
                me.redirectToLogin();
            });
        }

        // API calls
        me.getRoleList = function () {
            var roleListPromise = me.gateway.getRolesPromise();
            return roleListPromise;
        }

        me.getCompanyList = function () {
            var companyListPromise = me.gateway.getCompaniesPromise();
            return companyListPromise;
        }

        me.getProxyCompanyList = function () {
            var proxyCompanyListPromise = me.gateway.getProxyCompaniesPromise();
            return proxyCompanyListPromise;
        }

        me.getProxyEquityholderList = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            me.isValid = false;
            var proxyEquityholderListPromise = me.gateway.getProxyEquityholdersPromise(searchTerm);
            proxyEquityholderListPromise.then(function(data) {
                me.proxyEquityholder = data;
                return data;
            });
            return proxyEquityholderListPromise;
        }

        me.getUIPrefs = function() {
            var prefsPromise = me.gateway.getAccountUiPromise();
            return prefsPromise;
        }

        me.equityholderTypeAheadFormat = function (model) {
            if (me.proxyEquityholder && me.proxyEquityholder.constructor === Array) {
                for (var i = 0; i < me.proxyEquityholder.length; i++) {
                    var cur = me.proxyEquityholder[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        // redirects
        me.redirect = function () {
            me.state.initialized = true;
            if (me.selectedRole.id === 1) {
                me.redirectToSA();
            }
            else if (me.selectedRole.id === 2) {
                me.redirectToPortal();
            }
            else if (me.selectedProxyEquityholder.id > 0) {
                me.redirectToPortal();
            } else {
                me.redirectToHome();
            }
            
        }

        me.redirectToLogin = function () {
            $window.location.href = '/EM/Account/Login';
        }

        me.redirectToHome = function () {
            $window.location.href = '/EM/home/index';
        };

        me.redirectToSA = function () {
            accountSvc.getAccountPromise().then(function (acct) {
                var url = '/sys/system_admin/companylist.aspx?SUID=' + acct.suid;
                $window.location.href = url;
            });
        };

        me.redirectToPortal = function () {
            var promise = me.getUIPrefs();
            promise.then(function (acctUi) {
                var url;
                if (!acctUi.useLegacyParticipantPortal) {
                    url = '/sys/ParticipantPortal/Default.html?suid=' + acctUi.suid;
                    $window.location.href = url;
                } else {
                    url = '/sys/participant/default.aspx?suid=' + acctUi.suid;
                    $window.location.href = url;
                }
            });
        };

    }


})();