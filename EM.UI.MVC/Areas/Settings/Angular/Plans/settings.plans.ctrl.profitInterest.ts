namespace settings.plans {
    (function() {

        angular.module("settings.plans")
            .controller("settingsPlansProfitInterestController", [
                "$scope",
                "$window",
                "$q",
                "planSvc",
                "validationService",
                ($scope, $window, $q, planSvc, validationService) => new ProfitInterestController($scope, $window, $q, planSvc, validationService)]);

        interface ICardCollection {
            general: ICard;
        };

        interface ICard {
            isOpen: boolean
        }

        interface IProfitInterestControllerScope extends ng.IScope {
            profitInterestForm: ng.IFormController;
        }

        class ProfitInterestController implements ng.IController {

            enableControls: boolean;
            showWarning: boolean
            cards: ICardCollection;
            expandAll: boolean;
            piuRoundingRule: RoundingRule;

            constructor(
                private $scope: IProfitInterestControllerScope,
                $window: ng.IWindowService,
                $q: ng.IQService,
                private planSvc: IPlanService,
                validationService: any) {

                this.enableControls = false;
                this.showWarning = false;
                this.expandAll = true;

                this.cards = {
                    general: {
                        isOpen: this.expandAll
                    }
                };

                let pathArray = $window.location.pathname.split('/');
                let planId = pathArray.pop();

                if (planId === "Detail") {
                    this.planSvc.loadDefaults();
                    this.setControllerState();
                }
                else {
                    let planIdNum = parseInt(planId);

                    if (this.planSvc.planId !== planIdNum) {
                        $q.when(this.planSvc.initializeData(planIdNum))
                            .then(() => {
                                this.setControllerState();
                            });
                    } else {
                        this.setControllerState();
                    }
                }

                this.$scope.$watch((scope: IProfitInterestControllerScope) => scope.profitInterestForm.$valid, (value: boolean) => {
                    if (!angular.isUndefined(value)) {
                        this.planSvc.validationContext.profitInterestForm = value;
                    }

                    //Force the field validation
                    if (this.planSvc.validationContext.persistTabErrors) {
                        validationService.setFormDirty(this.$scope.profitInterestForm);
                    }
                });

                this.$scope.$on("manualValidation", (event, data) => {
                    validationService.setFormDirty(this.$scope.profitInterestForm);
                });
            }

            private setControllerState() {
                // Find the security in the list of available securities
                let security = _.filter(this.planSvc.securityList, sec => sec.id === this.planSvc.planDetail.security.id);

                // Make sure it's a security type that allows profit interest functionality
                if (security.length === 1) {
                    let allowedSecurityTypes = [
                        "Common Stock",
                        "Preferred Stock - Convertible",
                        "Preferred Stock - Nonconvertible"
                    ];

                    this.enableControls = _.contains(allowedSecurityTypes, security[0].securityType);
                    this.showWarning = !this.enableControls;
                } else {
                    // This shouldn't happen
                    this.enableControls = false;
                    this.showWarning = true;
                }

                this.piuRoundingRule = this.getPiuRoundingRule()?.roundingRule || RoundingRule.Standard54
            }

            getToggleText(): string {
                return this.expandAll ? "Collapse All" : "Expand All";
            }

            toggleAllCards(): void {
                this.expandAll = !this.expandAll;

                this.cards.general.isOpen = this.expandAll;
            }

            updatePiuRounding(): void {
                let piuRoundingRule = this.getPiuRoundingRule();

                if (piuRoundingRule === null) {
                    this.planSvc.planRoundingRules.push({
                        roundingPurpose: "PIU Stock Distribution",
                        roundingRule: this.piuRoundingRule,
                        roundingCategory: RoundingCategory.ShareCalculation,
                        roundingResidualTreatment: RoundingResidualTreatment.Ignore,
                        displayName: ""
                    });
                } else {
                    piuRoundingRule.roundingRule = this.piuRoundingRule
                }
            }

            getPiuRoundingRule(): IRoundingRuleOption {
                let piuRoundingRule = this.planSvc.planRoundingRules.filter(rule => rule.roundingPurpose === "PIU Stock Distribution");
                if (piuRoundingRule.length === 0) {
                    return null;
                } else {
                    return piuRoundingRule[0];
                }
            }

            get stockDistRoundingOptions(): string[] {
                return Object.values(RoundingRule);
            }

            get vestingTypeOptions(): string[] {
                return Object.values(PiuVestingType);
            }

            get distributionMethodOptions(): string[] {
                return Object.values(PiuDistributionMethod);
            }
        }

    })();
}