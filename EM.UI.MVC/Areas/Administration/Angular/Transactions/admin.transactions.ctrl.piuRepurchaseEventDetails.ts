namespace admin.Transactions {
    (() => {
        interface IPiuRepurchaseScope extends ng.IScope {
            piuRepurchaseEventForm: { eventDetailForm: ng.IFormController};
        }

        class PiuRepurchaseController implements ng.IController {
            safeForReadOnly: boolean;

            participantDetail: IUibAccordionGroupOpenStatusObject;
            grantDetail: IUibAccordionGroupOpenStatusObject;
            eventDetailSection: IUibAccordionGroupOpenStatusObject;

            toggleAllText: string;

            constructor(private transactionSvc: any,
                uiAlertsService: uic.UiAlertsService,
                private $scope: IPiuRepurchaseScope,
                validationService: any,
                $localStorage: Storage) {

                this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

                this.participantDetail = { open: true };
                this.grantDetail = { open: true };
                this.eventDetailSection = { open: true };

                this.toggleAllText = 'Collapse All';

                this.transactionSvc.initializePiuRepurchaseEvent();

                this.$scope.$on('manualValidation',
                    value => {
                        if (angular.isDefined(value)) {
                            validationService.setFormDirty(this.$scope.piuRepurchaseEventForm.eventDetailForm);
                        }
                    });
            }

            toggleAll = () => {
                if (this.toggleAllText === 'Collapse All') {
                    this.participantDetail.open = this.grantDetail.open = this.eventDetailSection.open = false;
                    this.toggleAllText = 'Expand All';
                } else {
                    this.participantDetail.open = this.grantDetail.open = this.eventDetailSection.open = true;
                    this.toggleAllText = 'Collapse All';
                }
            };
        }

        angular.module("admin.transactions")
            .controller("adminTransactionsPiuRepurchaseEventDetailsController", ["transactionSvc", "uiAlertsService", "$scope", "validationService", "$localStorage",
                (transactionSvc, uiAlertsService, $scope, validationService, $localStorage) => new PiuRepurchaseController(transactionSvc, uiAlertsService, $scope, validationService, $localStorage)]);

    })();
}