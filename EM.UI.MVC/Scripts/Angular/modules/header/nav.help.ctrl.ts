class HelpController {

    chatEnabled = false;
    spinnerActive = false;
    iframeID = "";
    serviceID = 280;
    queueID = 24553;
    authKey = "CD9F1DB2C2EFB74FF3D1B976C14A5EE5";
    customerName = "";
    customerPhone = "";
    customerEmail = "noUserEmailDefined@email.com";
    netsuiteInternalId = 0;
    chatScreenPop = "";
    caseId = "";
    customerLogo: string;
    customerStylesheet = "";
    errorMessage = "";
    showContactUs = false;
    companyName: string;
    userId: number;
    brokerPartner: any;

    static readonly $inject = [
        "$uibModal",
        "$uibModalInstance",
        "netSuiteURL",
        "$timeout",
        "gatewaySvc",
        "$q",
        "$window",
        "profileState",
    ];

    constructor(
        private readonly $uibModal: ng.ui.bootstrap.IModalService,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        public readonly helpURL: string,
        private readonly $timeout: ng.ITimeoutService,
        private readonly gatewaySvc: GatewayService,
        private readonly $q: IQService,
        private readonly $window,
        private readonly profileState: ProfileState
    ) {
        this.customerLogo = window.location.protocol + "//" + window.location.hostname + "/em/Content/assets/certent/trans-background.png";

        this.spinnerActive = true;
        this.profileState.getUserSession().then(userSession => {
            if (userProfile && userProfile["brokerPartner"]) {
                this.brokerPartner = userProfile["brokerPartner"];
            }

            if (userProfile && userProfile["showChat"]) {
                this.chatEnabled = true;
            }

            if (userSession.userEmail) {
                this.customerEmail = userSession.userEmail;
            }

            if (userProfile && userProfile["netsuiteInternalId"]) {
                this.netsuiteInternalId = userProfile["netsuiteInternalId"];
            }

            if (userSession.loginId) {
                this.customerName = userSession.loginId;
            }

            if (userProfile && userProfile["companyName"]) {
                this.companyName = userProfile["companyName"];
            }

            if (userSession.userId) {
                this.userId = userSession.userId;
            }
        }).finally(() => this.spinnerActive = false);
    }

    public isTdaBrand() {
        return this.$window.document.body.classList.contains('tda');
    }

    public caseNumberModal() {
        GetAvailableAgents(this.authKey, this.AvailabilityCallBack, this.serviceID, this.queueID);
    }

    public back() {
        this.showContactUs = false;
    }

    public close() {
        this.$uibModalInstance.dismiss();
    }

    public AvailabilityCallBack(serviceID, queueID, retVal1, retVal2) {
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
            this.close();

            // This feature will be added in for a another sprint
            var modalInstance = this.$uibModal.open({
                templateUrl: '/em/scripts/Angular/modules/header/nav.modal.netsuiteCase.html',
                controller: 'netsuiteController',
                controllerAs: 'ctrl',
                size: 'sm'
            });
            modalInstance.result.then(result => {
                this.spinnerActive = true;
                if (result) {
                    this.caseId = "SC" + result;
                    this.chatScreenPop = "CaseSearch";
                } else {
                    this.chatScreenPop = "NewCaseCallID";
                }
                // Gets the full name of the user
                var userNamePromise = this.gatewaySvc.createResource('/em/api/account/name').query().$promise;
                this.$q.all([userNamePromise])
                    .then(results => {
                        if (results[0] && results[0].data) {
                            this.customerName = results[0].data;
                        }
                        this.spinnerActive = false;
                        this.getChat();
                    });
            });
        }

        // Needed to allow the error message to update 
        this.$timeout(() => {
            this.errorMessage = message;
        });
    }

    public getChat() {
        ContivioSetLogoUrl(this.customerLogo);
        ContivioCustomizeEmailButton("none");
        ContivioCustomizeCustomerNameField("Customer Name", this.customerName, false);
        ContivioCustomizeCustomerEmailField("Email Address", this.customerEmail, false);
        ContivioCustomizeCustomerPhoneField("Phone", this.customerPhone, "false");
        ContivioAddAdditionalFields("CRMCaseID", "Netsuite ID", "input", "", false);
        ContivioAddAdditionalFields("CaseNumber", "Netsuite ID", "input", this.caseId, false);
        ContivioAddAdditionalFields("CRMContactID", "Contact ID", "input", "", false);
        ContivioAddAdditionalFields("CRMAccountID", "Internal ID", "input", this.netsuiteInternalId, false);
        ContivioAddAdditionalFields("OverrideCrmScreenPOP", "Screen Pop", "input", this.chatScreenPop, false);
        ContivioStartChat(this.serviceID, this.queueID, this.iframeID);
    }

    public helpAction() {
        this.$uibModalInstance.dismiss();
        window.currentContext.go(this.profileState.storage.roleId);
    }

    public caseAction() {
        this.$uibModalInstance.dismiss();
        this.$window.open(this.helpURL, '_blank');
    }

    public chatAction() {
        this.caseNumberModal();
    }

    public contactAction() {
        this.showContactUs = true;
    }

    public holidayHoursAction() {
        this.$uibModalInstance.dismiss();
        this.$window.open(window.location.protocol + "//" + window.location.hostname + "/em/help/Content/D_Resources/Support/support.htm", '_blank');
    }

    public getCompanyAndIssuerSubject() {
        return (this.companyName && this.userId) ? '?subject=[' + this.companyName + ', IS' + this.userId + ']' : '';
    }
}

angular.module('nav').controller('helpController', HelpController);
