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
            taxPayment: ICard;
        };

        interface ICard {
            isOpen: boolean
        }

        interface IProfitInterestControllerScope extends ng.IScope {
            profitInterestForm: ng.IFormController;
        }

        interface IPiuTaxPayoutMethod {
            description: string,
            value: string
        }

        class ProfitInterestController implements ng.IController {

            enableControls: boolean;
            showWarning: boolean
            cards: ICardCollection;
            expandAll: boolean;
            stockDistRoundingRule: RoundingRule;

            taxPayoutMethods: IPiuTaxPayoutMethod[] = [
                {
                    description: "No Withholding Required",
                    value: ""
                }, {
                    description: "Cash/Check",
                    value: "Cash/Check"
                }, {
                    description: "Withhold to Cover",
                    value: "Withhold to Cover"
                }
            ];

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
                    },
                    taxPayment: {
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

                this.stockDistRoundingRule = this.getStockDistRoundingRule()?.roundingRule || RoundingRule.Standard54;
                this.updateStockDistRounding();
            }

            getToggleText(): string {
                return this.expandAll ? "Collapse All" : "Expand All";
            }

            toggleAllCards(): void {
                this.expandAll = !this.expandAll;

                this.cards.general.isOpen = this.expandAll;
                this.cards.taxPayment.isOpen = this.expandAll;
            }

            updateStockDistRounding(): void {
                let rule = this.getStockDistRoundingRule();

                if (rule === null) {
                    // If the rule didn't exist already, add it
                    this.planSvc.planRoundingRules.push({
                        roundingPurpose: "PIU Stock Distribution",
                        roundingRule: this.stockDistRoundingRule,
                        roundingCategory: RoundingCategory.ShareCalculation,
                        roundingResidualTreatment: RoundingResidualTreatment.Ignore,
                        displayName: ""
                    });
                } else {
                    rule.roundingRule = this.stockDistRoundingRule
                }
            }

            getStockDistRoundingRule(): IRoundingRuleOption {
                let piuRoundingRule = this.planSvc.planRoundingRules.filter(rule => rule.roundingPurpose === "PIU Stock Distribution");
                if (piuRoundingRule.length === 0) {
                    return null;
                } else {
                    return piuRoundingRule[0];
                }
            }

            // Uses the taxEvent property to generate an Id suitable for HTML markup.
            // Strips whitespace and non-word characters
            getTaxControlId(option: ITaxPaymentConfigurationDTO): string {
                return option.taxEvent.replace(/(\s|[^\w])+/g, '');
            }

            get stockDistRoundingOptions(): RoundingRule[] {
                return _.values(RoundingRule);
            }

            get vestingTypeOptions(): PiuVestingType[] {
                return _.values(PiuVestingType);
            }

            get distributionMethodOptions(): PiuDistributionMethod[] {
                return _.values(PiuDistributionMethod);
            }
        }
    })();
}