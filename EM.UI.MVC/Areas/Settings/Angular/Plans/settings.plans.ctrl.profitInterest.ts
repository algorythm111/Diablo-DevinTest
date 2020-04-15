namespace settings.plans.types.profitInterest {
    (function() {

        angular.module("settings.plans")
            .controller("settingsPlansProfitInterestController", [
                "$scope",
                "$window",
                "$q",
                "planSvc",
                ($scope, $window, $q, planSvc) => new ProfitInterestController($scope, $window, $q, planSvc)]);

        interface ICardCollection {
            general: ICard<IGeneralSettings>;
        };

        interface ICard<T> {
            isOpen: boolean,
            settings: T,
            defaults: Readonly<T>
        }

        interface IGeneralSettings {
            vestingType: VestingType;
            distributionMethod: DistributionMethod;
            require100PctVesting: boolean;
            stockDistributionRounding: StockDistributionRounding;
            includeInCapTable: boolean;
            withholdDistributionAtPayout: boolean;
        }

        enum VestingType {
            TimeBased = "Time Based",
            PerformanceBased = "Performance Based"
        }

        enum DistributionMethod {
            Unspecified = "",
            Cash = "Cash",
            Stock = "Stock"
        }

        enum StockDistributionRounding {
            Down = "Down",
            Standard54 = "Standard 5/4",
            Up = "Up"
        }

        class ProfitInterestController implements ng.IController {

            enableControls: boolean;
            showWarning: boolean
            cards: ICardCollection;
            expandAll: boolean;

            constructor(
                private $scope: ng.IScope,
                $window: ng.IWindowService,
                $q: ng.IQService,
                private planSvc: IPlanService) {

                this.enableControls = false;
                this.showWarning = false;
                this.expandAll = true;

                this.cards = {
                    general: {
                        isOpen: this.expandAll,
                        defaults: {
                            vestingType: VestingType.TimeBased,
                            distributionMethod: DistributionMethod.Unspecified,
                            stockDistributionRounding: StockDistributionRounding.Standard54,
                            includeInCapTable: false,
                            withholdDistributionAtPayout: false,
                            require100PctVesting: false
                        },
                        settings: {} as IGeneralSettings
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

                // Apply defaults where needed
                for (let cardKey in this.cards) {
                    let card: ICard<object> = this.cards[cardKey];
                    card.settings = { ...card.defaults, ...card.settings };
                }
            }

            getToggleText(): string {
                return this.expandAll ? "Collapse All" : "Expand All";
            }

            toggleAllCards(): void {
                this.expandAll = !this.expandAll;

                this.cards.general.isOpen = this.expandAll;
            }

            get stockDistRoundingOptions(): string[] {
                return Object.values(StockDistributionRounding);
            }

            get vestingTypeOptions(): string[] {
                return Object.values(VestingType);
            }

            get distributionMethodOptions(): string[] {
                return Object.values(DistributionMethod);
            }
        }

    })();
}