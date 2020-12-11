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

        interface CardCollection {
            general: Card;
            taxPayment: Card;
            termination: Card;
            accounting: Card;
            fmv: Card;
        };

        interface Card {
            isOpen: boolean;
        }

        interface ProfitInterestControllerScope extends ng.IScope {
            profitInterestForm: ng.IFormController;
        }

        interface SelectOption {
            description: string;
            value: string;
        }

        class ProfitInterestController implements ng.IController {

            enableControls: boolean;
            showWarning: boolean
            cards: CardCollection;
            expandAll: boolean;
            stockDistRoundingRule: RoundingRule;
            taxPayoutMethods: SelectOption[] = [
                {
                    description: "No Withholding Required",
                    value: TaxPayoutMethod.Unspecified
                }, {
                    description: "Cash/Check",
                    value: TaxPayoutMethod.CashCheck
                }, {
                    description: "Withhold to Cover",
                    value: TaxPayoutMethod.WithholdToCover
                }
            ];

            constructor(
                private $scope: ProfitInterestControllerScope,
                $window: ng.IWindowService,
                $q: ng.IQService,
                private planSvc: PlanService,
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
                    },
                    termination: {
                        isOpen: this.expandAll
                    },
                    accounting: {
                        isOpen: this.expandAll
                    },
                    fmv: {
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

                this.$scope.$watch((scope: ProfitInterestControllerScope) => scope.profitInterestForm.$valid, (value: boolean) => {
                    if (!angular.isUndefined(value)) {
                        this.planSvc.validationContext.profitInterestForm = value;
                    }

                    // Force the field validation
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

                const stockDistRoundingRule = this.getStockDistRoundingRule();
                this.stockDistRoundingRule = stockDistRoundingRule && stockDistRoundingRule.roundingRule;
                this.updateStockDistRounding();
            }


            getToggleText(): string {
                return this.expandAll ? "Collapse All" : "Expand All";
            }


            toggleAllCards(): void {
                this.expandAll = !this.expandAll;

                for (let cardKey in this.cards) {
                    let card: Card = this.cards[cardKey];
                    card.isOpen = this.expandAll;
                }
            }


            updateStockDistRounding(): void {
                let rule = this.getStockDistRoundingRule();
                rule.roundingRule = this.stockDistRoundingRule;
            }


            get distributionAccountingTypeOptions(): PiuDistributionAccountingType[] {
                return [
                    PiuDistributionAccountingType.BlackScholesModel,
                    PiuDistributionAccountingType.IntrinsicValueMethod
                ];
            }


            get distributionAccountingMethodOptions(): PiuDistributionAccountingMethod[] {
                return [
                    PiuDistributionAccountingMethod.Fixed,
                    PiuDistributionAccountingMethod.Variable
                ];
            }

            getTaxPayoutMethods(taxConfig: TaxPaymentConfigurationDTO): SelectOption[] {

                if (taxConfig.taxEvent === TaxEventType.CPSUNormalVestingWithPayout || taxConfig.taxEvent === TaxEventType.CRSUNormalVestingWithPayout) {
                    return this.taxPayoutMethods.filter(payout => payout.value !== TaxPayoutMethod.WithholdToCover);
                }

                return this.taxPayoutMethods;
            }


            // Strips whitespace and non-word characters to create an id suitable for HTML markup
            getControlId(name: string): string {
                return name.replace(/(\s|[^\w])+/g, '');
            }


            getTaxEventDescription = (taxConfig: TaxPaymentConfigurationDTO): string => {
                return this.mapTaxEventProperties(taxConfig).description;
            }


            getTaxEventDisplayOrder = (taxConfig: TaxPaymentConfigurationDTO): number => {
                return this.mapTaxEventProperties(taxConfig).displayOrder;
            }


            get stockDistRoundingOptions(): RoundingRule[] {
                return [
                    RoundingRule.Down,
                    RoundingRule.Standard54,
                    RoundingRule.Up
                ];
            }


            get vestingTypeOptions(): PiuVestingType[] {
                return [
                    PiuVestingType.TimeBased,
                    PiuVestingType.PerformanceBased
                ];
            }


            get distributionMethodOptions(): PiuDistributionMethod[] {
                return [
                    PiuDistributionMethod.Unspecified,
                    PiuDistributionMethod.Cash,
                    PiuDistributionMethod.Stock
                ];
            }


            get terminationActionOptions(): TerminationAction[] {
                return [
                    TerminationAction.Forfeit,
                    TerminationAction.Accelerate,
                    TerminationAction.ContinueVest
                ];
            }


            get piuTerminationConfigurations(): TerminationConfigurationDTO[] {
                let piuTermConfig = this.planSvc.planTerminationConfigs
                    .filter(tc => tc.awardType === "PIU")
                    .map(tc => tc.terminationConfigurations);

                if (piuTermConfig.length === 0) {
                    return null;
                }

                return piuTermConfig[0];
            }


            get piuFmvConfigurations(): FairMarketValueDefinitionDTO[] {
                let piuFmvConfigs = this.planSvc.planFMVDefinitions
                    .filter(fmv => fmv.fairMarketValueType.fairMarketValueCategory === FmvCategory.ProfitInterest);

                return piuFmvConfigs;
            }


            get piuFmvBasisOptions(): FmvBasis[] {
                return [
                    FmvBasis.Average,
                    FmvBasis.Close,
                    FmvBasis.Special
                ];
            }


            get piuFmvPriceDayOptions(): PriceDay[] {
                return [
                    PriceDay.PriorDay,
                    PriceDay.TransactionDay
                ];
            }


            // Finds the PIU Stock Distribution rounding rule in the plan service
            private getStockDistRoundingRule(): RoundingRuleDefinitionDTO {
                let piuRoundingRule = this.planSvc.planRoundingRules.filter(rule => rule.roundingPurpose === "PIU Stock Distribution");
                return piuRoundingRule[0];
            }


            // Uses the properties of a tax payment config to determine the PIU tax event description and display order
            private mapTaxEventProperties(taxConfig: TaxPaymentConfigurationDTO): { description: string, displayOrder: number } {
                if (taxConfig.taxEvent === TaxEventType.CRSUNormalVestingWithPayout) {
                    return { description: "Time Based - Cash Payout", displayOrder: 3 };
                } else if (taxConfig.taxEvent === TaxEventType.CPSUNormalVestingWithPayout) {
                    return { description: "Performance Based - Cash Payout", displayOrder: 1 };
                } else if (taxConfig.taxEvent === TaxEventType.NormalVestingWithRelease) {
                    if (taxConfig.piuVestingType === PiuVestingType.TimeBased) {
                        return { description: "Time Based - Stock Payout", displayOrder: 4 };
                    } else if (taxConfig.piuVestingType === PiuVestingType.PerformanceBased) {
                        return { description: "Performance Based - Stock Payout", displayOrder: 2 };
                    }
                }
            }
        }
    })();
}