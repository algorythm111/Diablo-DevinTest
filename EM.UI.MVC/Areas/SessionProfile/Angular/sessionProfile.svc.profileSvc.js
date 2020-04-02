"use strict";
/////<reference path="../../../Scripts/Angular/modules/account/account.module.js"/>
/////<reference path="../../../Scripts/Angular/modules/account/account.svc.accountSvc.js"/>
/////<reference path="../../../Areas/SessionProfile/Angular/sessionProfile.module.js"/>
/////<reference path="../../../Areas/SessionProfile/Angular/sessionProfile.svc.profileGatewaySvc.js"/>
/*
SessionProfile service: used to manage the requirements between the controller and the data gateway layer.
*/
(function () {
    angular.module("sessionProfile")
        .service("profileSvc", svcFn);
    //Injection notation needed for proper minification
    svcFn.$inject = ["profileGatewaySvc", "$state", "$window", "accountSvc", "$sessionStorage", "$log", "$q", "$filter", 'menuDataSvc', 'profileState'];
    function svcFn(profileGatewaySvc, $state, $window, accountSvc, $sessionStorage, $log, $q, $filter, menuDataSvc, profileState) {
        var me = this;
        // Spinner setup
        me.spinner = {};
        me.spinner.role = { active: true };
        me.spinner.company = { active: true };
        me.spinner.proxyCompany = { active: true };
        me.spinner.proxyEquityholder = { active: true };
        me.spinner.startProfileSetup = { active: true };
        me.roleInfo = null;
        me.state = profileState;
        profileGatewaySvc.isRoleListDirty = true;
        profileGatewaySvc.isCompanyListDirty = true;
        profileGatewaySvc.isProxyCompanyListDirty = true;
        /****************************************************************
         * Function Definitions below:
         */
        /**
         * Because all of the selections should in the future be one page, keep all state logic here instead of
         *  individual controllers.  Should only really be called on the initialization of the service.
         *
         * @returns {}
         */
        me.initBasedOnState = function () {
            accountSvc.getAccountPromise().then(function (acct) {
                var stateName = $state.current.name;
                if (stateName === "startProfileSetup") {
                    //Transition to roleSelection if there's more than one role.  Otherwise, trust the service to redirect
                    var rolePrms = me.initRoleLists();
                    rolePrms.roleListPromise.then(function (roles) {
                        if (roles.length > 1) {
                            $state.transitionTo("roleSelection");
                        }
                    });
                }
                else if (stateName === "roleSelection") {
                    me.initRoleLists();
                }
                else if (stateName === "companySelection") {
                    if (acct.role.id === 0) {
                        $log.debug("Preconditions not met, bouncing back to start");
                        $state.transitionTo("startProfileSetup");
                    }
                    else {
                        me.roleChoice = acct.role.id;
                    }
                    me.initCompanyLists();
                }
                else if (stateName === "proxyCompanySelection") {
                    if (acct.role.id === 0 || acct.company.id === 0) {
                        $log.debug("Preconditions not met, bouncing back to start");
                        $state.transitionTo("startProfileSetup");
                    }
                    else {
                        me.roleChoice = acct.role.id;
                        me.companyChoice = acct.company.id;
                    }
                    me.initProxyCompanyList();
                }
                else if (stateName === "proxyEquityholderSelection") {
                    if (acct.role.id === 0 || acct.company.id === 0 || acct.proxyCompany.id === 0) {
                        $log.debug("Preconditions not met, bouncing back to start");
                        $state.transitionTo("startProfileSetup");
                    }
                    else {
                        me.roleChoice = acct.role.id;
                        me.companyChoice = acct.company.id;
                        me.proxyCompanyChoice = acct.proxyCompany.id;
                    }
                    // no init of proxyholders since it requires a type in search
                    $log.debug("Init ProxyholderSelection not needed");
                }
            });
        };
        me.resetUserAcks = function () {
            // nuke acknownledgement of messages when arriving here in case we are changing role/company
            $sessionStorage.homeAlertAckedUserMessage = false;
            $sessionStorage.homeAlertAckedEsppErrors = false;
            $sessionStorage.homeAlertAckedCompanyErrors = false;
        };
        me.initCompanyLists = function () {
            me.spinner.company.active = true;
            var coPrms = profileGatewaySvc.getCompaniesPromise(me.roleChoice);
            coPrms.then(function (coList) {
                coList = $filter('orderBy')(coList, 'value');
                me.companyList = coList;
                if (coList.length === 1) {
                    me.companyChoice = coList[0].id;
                    me.selectCompany();
                }
                me.spinner.company.active = false;
            });
            coPrms.catch(function (errResp) {
                if (errResp.status === 418) {
                    $log.error("No Companies returned.  Redirecting to login to reset session.");
                    me.redirectToLogin();
                }
                else {
                    $log.warn(getErrorString(errResp));
                    $state.transitionTo("roleSelection");
                }
            });
            return coPrms;
        };
        me.initRoleLists = function () {
            me.spinner.role.active = true;
            // Get all the role data from the gateway
            var rolePromises = profileGatewaySvc.getRolesLookupPromises();
            // rolePromise is the list of roles the current user has access to
            var rolePromise = rolePromises.roleListPromise;
            // roleLookup promise is the definition of all those roles.
            var roleLookupPromise = rolePromises.roleLookupPromise;
            $q.all([rolePromise, roleLookupPromise]).then(function (values) {
                me.roleList = values[0];
                me.roleLookup = values[1];
                // if we only have 1 role, automatically select it
                if (me.roleList.length === 1) {
                    me.roleChoice = me.roleList[0].id;
                    me.selectRole();
                }
                else {
                    me.roleLoading = false; // used to show the role page
                }
                ;
                me.spinner.role.active = false;
            });
            rolePromise.catch(function (errResp) {
                me.spinner.role.active = false;
                if (errResp.status === 418) {
                    $log.error("No Roles returned.  Redirecting to login to reset session.");
                }
                else {
                    $log.warn(getErrorString(errResp));
                }
                me.redirectToLogin();
            });
            return rolePromises;
        };
        function getErrorString(errResp) {
            return "Encountered error code:" + errResp.status + ": " + JSON.stringify(errResp.data);
        }
        ;
        me.selectRole = function () {
            me.spinner.role.active = true;
            menuDataSvc.clearMenuData();
            me.resetUserAcks();
            me.roleInfo = me.roleLookup[me.roleChoice];
            var selectRolePrms = profileGatewaySvc.setRole(me.roleChoice);
            selectRolePrms.then(function () {
                if (me.roleInfo.companyRequired === true) {
                    var coPrms = me.initCompanyLists();
                    coPrms.then(function (coList) {
                        me.spinner.role.active = false;
                        if (coList.length > 1) {
                            $state.transitionTo("companySelection");
                        }
                    });
                }
                else {
                    me.spinner.role.active = false;
                    // Special redirect for SA
                    if (me.roleChoice === 1) {
                        me.redirectToSA();
                    }
                    else {
                        me.redirectToHome();
                    }
                }
            });
            selectRolePrms.catch(function (err) {
                $log.error(err);
            });
        };
        me.redirectToHome = function () {
            $window.location.href = '/EM/home/index';
        };
        me.redirectToSA = function () {
            accountSvc.getAccountPromise().then(function (acct) {
                var url = '/sys/system_admin/companylist.aspx?SUID=' + acct.suid;
                $log.debug("Redirect to SA role at " + url);
                $window.location.href = url;
            });
        };
        me.redirectToPortal = function () {
            profileGatewaySvc.getAccountUiPromise().then(function (acctUi) {
                var url = "";
                if (!acctUi.useLegacyParticipantPortal) {
                    url = '/sys/ParticipantPortal2?suid=' + acctUi.suid;
                    $window.location.href = url;
                }
                else {
                    url = '/sys/participant/default.aspx?suid=' + acctUi.suid;
                    $window.location.href = url;
                }
            });
        };
        me.redirectToLogin = function () {
            $window.location.href = '/EM/Account/Login';
        };
        me.selectCompany = function () {
            me.spinner.company.active = true;
            menuDataSvc.clearMenuData();
            me.resetUserAcks();
            me.clearAlerts();
            var coPrms = profileGatewaySvc.setCompany(me.companyChoice);
            coPrms.then(function () {
                accountSvc.getAccountPromise().then(function (acct) {
                    if (acct.role.proxyEquityHolderRequired) {
                        //send to proxyCompanyChoice
                        me.initProxyCompanyList();
                        $state.transitionTo("proxyCompanySelection");
                        me.spinner.company.active = false;
                    }
                    else {
                        //Check if employee role, if so, redirect to portal
                        me.state.reload(true);
                        if (acct.role.id === 2) {
                            me.redirectToPortal();
                        }
                        else {
                            // deactivating spinner doesn't matter since we're doing a full redirect
                            me.redirectToHome();
                        }
                    }
                });
            });
            coPrms.catch(function (errResp) {
                me.spinner.company.active = false;
                var msg = errResp.data.message;
                if (errResp.status === 400) {
                    msg = "The selected company has been suspended.  Please select a different company.";
                }
                me.addAlert(msg);
            });
        };
        me.closeAlert = function (index) {
            me.alerts.splice(index, 1);
        };
        me.clearAlerts = function () {
            me.alerts = [];
        };
        me.addAlert = function (msg) {
            if (!me.alerts) {
                me.alerts = [];
            }
            me.alerts.push({ type: 'danger', msg: msg });
        };
        me.selectProxyCompany = function () {
            me.spinner.proxyCompany.active = true;
            menuDataSvc.clearMenuData();
            me.showProxyCompany = false;
            me.clearAlerts();
            me.showProxyEquityholders = true;
            me.spinner.proxyEquityholder.active = true;
            var coSetPrms = profileGatewaySvc.setProxyCompany(me.proxyCompanyChoice).then(function () {
                $state.transitionTo("proxyEquityholderSelection");
                me.spinner.proxyCompany.active = false;
                me.spinner.proxyEquityholder.active = false;
                var coPrms = profileGatewaySvc.getProxyEquityholders();
            });
            coSetPrms.catch(function (errResp) {
                me.spinner.proxyCompany.active = false;
                var msg = errResp.data.message;
                if (errResp.status === 400) {
                    msg = "The selected company has been suspended. Please select a different company.";
                }
                me.addAlert(msg);
            });
        };
        me.initProxyCompanyList = function () {
            me.spinner.proxyCompany.active = true;
            profileGatewaySvc.getProxyCompanies().then(function (result) {
                me.proxyCompanyList = result;
                me.proxyCompanyList = $filter("orderBy")(me.proxyCompanyList, "value");
                me.spinner.proxyCompany.active = false;
            });
        };
        me.selectProxyEquityholder = function () {
            me.spinner.proxyEquityholder.active = true;
            profileGatewaySvc.setProxyEquityHolder(me.proxyEquityholderChoice).then(function () {
                me.state.reload(true);
                me.redirectToPortal();
            });
        };
        me.initProxyEquityholderList = function () {
            me.spinner.proxyEquityholder.active = true;
            profileGatewaySvc.getProxyEquityholders().then(function (result) {
                me.proxyEquityholders = result;
                me.spinner.proxyEquityholder.active = false;
            });
        };
        me.getProxyEqList = function (searchText) {
            $log.debug("Searching for " + searchText);
            var eqPrms = profileGatewaySvc.getProxyEquityholders(searchText);
            me.clearAlerts();
            eqPrms.then(function (data) {
                me.proxyEquityholder = data;
                return data;
            });
            eqPrms.catch(function (errResp) {
                var msg = errResp.data.message;
                if (errResp.status === 500) {
                    msg = "A server error occurred.  Please try again";
                }
                me.addAlertMsg(msg);
            });
            return eqPrms;
        };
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
    }
})();
//# sourceMappingURL=sessionProfile.svc.profileSvc.js.map