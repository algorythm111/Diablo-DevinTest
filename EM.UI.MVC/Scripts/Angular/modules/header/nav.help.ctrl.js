(function () {
    angular.module('nav').controller('helpController', ctrlFn);

    ctrlFn.$inject = ["$uibModal", "$uibModalInstance", "netSuiteURL", "$timeout", "gatewaySvc", "$q", "$window", "profileState"];

    function ctrlFn($uibModal, $uibModalInstance, netSuiteUrl, $timeout, gatewaySvc, $q, $window, profileState) {
        var me = this;
        me.chatEnabled = false;
        me.spinnerActive = false;
        me.helpURL = netSuiteUrl;
        me.iframeID = "";
        me.serviceID = 280;
        me.queueID = 24553;
        me.authKey = "CD9F1DB2C2EFB74FF3D1B976C14A5EE5";
        me.customerName = "";
        me.customerPhone = "";
        me.customerEmail = "noUserEmailDefined@email.com";
        me.netsuiteInternalId = 0;
        me.chatScreenPop = "";
        me.caseId = "";
        me.customerLogo = window.location.protocol + "//" + window.location.hostname + "/em/Content/assets/certent/trans-background.png";
        me.customerStylesheet = "";
        me.errorMessage = "";
        me.profileState = profileState;
        me.showContactUs = false;

        if (userProfile && userProfile["brokerPartner"]) {
            me.brokerPartner = userProfile["brokerPartner"];
        }

        if (userProfile && userProfile["showChat"]) {
            me.chatEnabled = true;
        }

        if (userProfile && userProfile["netsuiteInternalId"]) {
            me.netsuiteInternalId = userProfile["netsuiteInternalId"];
        }

        if (userProfile && userProfile["companyName"]) {
            me.companyName = userProfile["companyName"];
        }

        me.spinnerActive = true;
        profileState.getUserSession().then(function (userSession) {
            // Personal Identifiable Information (PII), like userEmail, loginId, userId 
            // must not be stored in localStorage. It can be stored encoded in session storage.
            if (userSession.userEmail) me.customerEmail = userSession.userEmail;
            if (userSession.loginId) me.customerName = userSession.loginId;
            if (userSession.userId) me.userId = userSession.userId;
        }).finally(function () {
            me.spinnerActive = false;
        });

        me.isTdaBrand = function () {
            return $window.document.body.classList.contains('tda');
        };

        me.isSiebertBrand = function () {
            return $window.document.body.classList.contains('siebert');
        };

        me.caseNumberModal = function () {
            GetAvailableAgents(me.authKey, me.AvailabilityCallBack, me.serviceID, me.queueID);
        };

        me.back = function () {
            me.showContactUs = false;
        }

        me.close = function () {
            $uibModalInstance.dismiss();
        }

        me.AvailabilityCallBack = function (serviceID, queueID, retVal1, retVal2) {
            var message = "Chat is currently unavailable. Please open a case or give us a call.";
            switch (retVal1) {
                case "HOLIDAY":
                    break;
                case "CLOSED":
                    message = "Certent support is currently closed.";
                    break;
                case "ERROR":
                    break;
                default:
                    if (retVal2 > 0) {
                        message = "";
                    }
                    break;
            }
            if (!message) {
                me.close();

                // This feature will be added in for a another sprint
                var modalInstance = $uibModal.open({
                    templateUrl: '/em/scripts/Angular/modules/header/nav.modal.netsuiteCase.html',
                    controller: 'netsuiteController',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
                modalInstance.result.then(function (result) {
                    me.spinnerActive = true;
                    if (result) {
                        me.caseId = "SC" + result;
                        me.chatScreenPop = "CaseSearch";
                    } else {
                        me.chatScreenPop = "NewCaseCallID";
                    }
                    // Gets the full name of the user
                    var userNamePromise = gatewaySvc.createResource('/em/api/account/name').query().$promise;
                    $q.all([userNamePromise])
                        .then(function (results) {
                            if (results[0] && results[0].data) {
                                me.customerName = results[0].data;
                            }
                            me.spinnerActive = false;
                            me.getChat();
                        });
                });
            }

            // Needed to allow the error message to update 
            $timeout(function () {
                me.errorMessage = message;
            });
        }

        me.getChat = function () {
            ContivioSetLogoUrl(me.customerLogo);
            ContivioCustomizeEmailButton("none");
            ContivioCustomizeCustomerNameField("Customer Name", me.customerName, false);
            ContivioCustomizeCustomerEmailField("Email Address", me.customerEmail, false);
            ContivioCustomizeCustomerPhoneField("Phone", me.customerPhone, "false");
            ContivioAddAdditionalFields("CRMCaseID", "Netsuite ID", "input", "", false);
            ContivioAddAdditionalFields("CaseNumber", "Netsuite ID", "input", me.caseId, false);
            ContivioAddAdditionalFields("CRMContactID", "Contact ID", "input", "", false);
            ContivioAddAdditionalFields("CRMAccountID", "Internal ID", "input", me.netsuiteInternalId, false);
            ContivioAddAdditionalFields("OverrideCrmScreenPOP", "Screen Pop", "input", me.chatScreenPop, false);
            ContivioStartChat(me.serviceID, me.queueID, me.iframeID);
        }

        me.helpAction = function () {
            $uibModalInstance.dismiss();
            window.currentContext.go(me.profileState.storage.roleId);
        }

        me.caseAction = function () {
            $uibModalInstance.dismiss();
            $window.open(me.helpURL, '_blank');
        }

        me.chatAction = function () {
            me.caseNumberModal();
        }

        me.contactAction = function () {
            me.showContactUs = true;
        }

        me.holidayHoursAction = function () {
            $uibModalInstance.dismiss();
            $window.open(window.location.protocol + "//" + window.location.hostname + "/em/help/Content/D_Resources/Support/support.htm", '_blank');
        }

        me.getCompanyAndIssuerSubject = function () {
            return (me.companyName && me.userId) ? '?subject=[' + me.companyName + ', IS' + me.userId + ']' : '';
        }
    }
})();
