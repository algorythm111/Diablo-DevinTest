(() => {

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

        expandAll: boolean = true;
        cards: CardCollection = {
            general: { isOpen: this.expandAll },
            taxPayment: { isOpen: this.expandAll },
            termination: { isOpen: this.expandAll },
            accounting: { isOpen: this.expandAll },
            fmv: { isOpen: this.expandAll },
        };

        stockDistRoundingRule: settings.plans.RoundingRule;
        taxPayoutMethods: SelectOption[] = [
            {
                description: "No Withholding Required",
                value: settings.plans.TaxPayoutMethod.Unspecified
            }, {
                description: "Cash/Check",
                value: settings.plans.TaxPayoutMethod.CashCheck
            }, {
                description: "Withhold to Cover",
                value: settings.plans.TaxPayoutMethod.WithholdToCover
            }
        ];

        private allowedSecurityTypes = [
            "Common Stock",
            "Preferred Stock - Convertible",
            "Preferred Stock - Nonconvertible"
        ];

        // Injection notation needed for proper minification
        static readonly $inject = [
            "$scope",
            "$window",
            "$q",
            "planSvc",
            "validationService",
        ];

        constructor(
            private readonly $scope: ProfitInterestControllerScope,
            readonly $window: ng.IWindowService,
            readonly $q: ng.IQService,
            private readonly planSvc: settings.plans.PlanService,
            private readonly validationService: ValidationService,
        ) {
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

            this.$scope.$watch(_ => this.$scope.profitInterestForm?.$valid, (value) => {
                if (!angular.isUndefined(value) && this.planSvc.isInitialized.initialized) {
                    this.planSvc.validationContext.profitInterestForm = value;
                }

                // Force the field validation
                if (this.planSvc.validationContext.persistTabErrors) {
                    validationService.setFormDirty(this.$scope.profitInterestForm);
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.validationService.setFormDirty(this.$scope.profitInterestForm);
            });
        }

        public get enableControls() {
            const security = this.planSvc.securityList?.find(sec => sec.id === this.planSvc.planDetail?.security.id);
            return !security || this.allowedSecurityTypes.indexOf(security.securityType) > -1;
        }

        private setControllerState() {
            const stockDistRoundingRule = this.getStockDistRoundingRule();
            this.stockDistRoundingRule = stockDistRoundingRule && stockDistRoundingRule.roundingRule;
            this.updateStockDistRounding();
        }


        getToggleText() {
            return this.expandAll ? "Collapse All" : "Expand All";
        }


        toggleAllCards() {
            this.expandAll = !this.expandAll;

            for (let cardKey in this.cards) {
                let card: Card = this.cards[cardKey];
                card.isOpen = this.expandAll;
            }
        }


        updateStockDistRounding() {
            let rule = this.getStockDistRoundingRule();
            rule.roundingRule = this.stockDistRoundingRule;
        }


        get distributionAccountingTypeOptions() {
            return [
                settings.plans.PiuDistributionAccountingType.BlackScholesModel,
                settings.plans.PiuDistributionAccountingType.IntrinsicValueMethod
            ];
        }


        get distributionAccountingMethodOptions() {
            return [
                settings.plans.PiuDistributionAccountingMethod.Fixed,
                settings.plans.PiuDistributionAccountingMethod.Variable
            ];
        }

        getTaxPayoutMethods(taxConfig: settings.plans.ITaxPaymentConfiguration) {

            if (taxConfig.taxEvent === settings.plans.TaxEventType.CPSUNormalVestingWithPayout || taxConfig.taxEvent === settings.plans.TaxEventType.CRSUNormalVestingWithPayout) {
                return this.taxPayoutMethods.filter(payout => payout.value !== settings.plans.TaxPayoutMethod.WithholdToCover);
            }

            return this.taxPayoutMethods;
        }


        // Strips whitespace and non-word characters to create an id suitable for HTML markup
        getControlId(name: string) {
            return name.replace(/(\s|[^\w])+/g, '');
        }


        getTaxEventDescription = (taxConfig: settings.plans.ITaxPaymentConfiguration) => {
            return this.mapTaxEventProperties(taxConfig).description;
        }


        getTaxEventDisplayOrder = (taxConfig: settings.plans.ITaxPaymentConfiguration) => {
            return this.mapTaxEventProperties(taxConfig).displayOrder;
        }


        get stockDistRoundingOptions() {
            return [
                settings.plans.RoundingRule.Down,
                settings.plans.RoundingRule.Standard54,
                settings.plans.RoundingRule.Up
            ];
        }


        get vestingTypeOptions() {
            return [
                settings.plans.PiuVestingType.TimeBased,
                settings.plans.PiuVestingType.PerformanceBased
            ];
        }


        get distributionMethodOptions() {
            return [
                settings.plans.PiuDistributionMethod.Unspecified,
                settings.plans.PiuDistributionMethod.Cash,
                settings.plans.PiuDistributionMethod.Stock
            ];
        }


        get terminationActionOptions() {
            return [
                settings.plans.TerminationAction.Forfeit,
                settings.plans.TerminationAction.Accelerate,
                settings.plans.TerminationAction.ContinueVest
            ];
        }


        get piuTerminationConfigurations() {
            let piuTermConfig = this.planSvc.planTerminationConfigs
                .filter(tc => tc.awardType === "PIU")
                .map(tc => tc.terminationConfigurations);

            if (piuTermConfig.length === 0) {
                return null;
            }

            return piuTermConfig[0];
        }


        get piuFmvConfigurations() {
            let piuFmvConfigs = this.planSvc.planFMVDefinitions
                .filter(fmv => fmv.fairMarketValueType.fairMarketValueCategory === settings.plans.FmvCategory.ProfitInterest);

            return piuFmvConfigs;
        }


        get piuFmvBasisOptions() {
            return [
                settings.plans.FmvBasis.Average,
                settings.plans.FmvBasis.Close,
                settings.plans.FmvBasis.Special
            ];
        }


        get piuFmvPriceDayOptions() {
            return [
                settings.plans.PriceDay.PriorDay,
                settings.plans.PriceDay.TransactionDay
            ];
        }


        // Finds the PIU Stock Distribution rounding rule in the plan service
        private getStockDistRoundingRule() {
            const piuRoundingRule = this.planSvc.planRoundingRules.filter(rule => rule.roundingPurpose === "PIU Stock Distribution");
            return piuRoundingRule[0];
        }


        // Uses the properties of a tax payment config to determine the PIU tax event description and display order
        private mapTaxEventProperties(taxConfig: settings.plans.ITaxPaymentConfiguration) {
            if (taxConfig.taxEvent === settings.plans.TaxEventType.CRSUNormalVestingWithPayout) {
                return { description: "Time Based - Cash Payout", displayOrder: 3 };
            } else if (taxConfig.taxEvent === settings.plans.TaxEventType.CPSUNormalVestingWithPayout) {
                return { description: "Performance Based - Cash Payout", displayOrder: 1 };
            } else if (taxConfig.taxEvent === settings.plans.TaxEventType.NormalVestingWithRelease) {
                if (taxConfig.piuVestingType === settings.plans.PiuVestingType.TimeBased) {
                    return { description: "Time Based - Stock Payout", displayOrder: 4 };
                } else if (taxConfig.piuVestingType === settings.plans.PiuVestingType.PerformanceBased) {
                    return { description: "Performance Based - Stock Payout", displayOrder: 2 };
                }
            }
        }
    }

    angular.module("settings.plans")
        .controller("settingsPlansProfitInterestController", ProfitInterestController);

})();