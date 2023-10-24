(() => {
    interface AccordionSections {
        expectedTermSection: boolean;
        dividendSection: boolean;
        volatilitiesSection: boolean;
        esppVolatilityRates:boolean;
        pgvSection: boolean;
        peerGroupProfile: boolean;
    }
    
    const collapseAllText = "Collapse All";
    const expandAllText = "Expand All";

    function ctrlFn(accountingSvc, $scope, $timeout, $localStorage, roleEnum, uiAlertsService) {

        uiAlertsService.clearAlerts();

        accountingSvc.isInitialized.initialized = true;

        this.accordions = {
            expectedTermSection: true,
            dividendSection: true,
            volatilitiesSection: true,
            esppVolatilityRates: true,
            pgvSection: true,
            peerGroupProfile: true

        } as AccordionSections;


        this.isEsppRole = false;

        if ((userProfile.roleId === roleEnum.ESPP_Plan_Admin) ||
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS) || 
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            this.isEsppRole = true;
        }

        this.toggleAllText = collapseAllText;
        this.enablePGV = $localStorage.userProfileLocal.enablePGV;

        this.toggleAll = (): void => {
            if (this.toggleAllText == collapseAllText) {
                this.accordions.expectedTermSection = this.accordions.dividendSection = this.accordions.esppVolatilityRates = this.accordions.volatilitiesSection = this.accordions.pgvSection = this.accordions.peerGroupProfile = false;
                this.toggleAllText = expandAllText;
            } else {
                this.accordions.expectedTermSection = this.accordions.dividendSection = this.accordions.esppVolatilityRates = this.accordions.volatilitiesSection = this.accordions.pgvSection = this.accordions.peerGroupProfile = true;
                this.toggleAllText = collapseAllText;
            }
        };

        $scope.$on('AnExpectedTermAdded', function () {
            $scope.$broadcast('refreshVolatilityRates');
        });

        $scope.$watchCollection(
            () => { return this.accordions; },
            (newValue: AccordionSections, oldValue: AccordionSections) => {
                
                $timeout(() => {
                    $(".ui-grid").parent().trigger("resize");
                }, 10);
            }
        );
        $timeout(() => { this.toggleAll(); }, 0);
    }
    ctrlFn.$inject = ["accountingSvc", "$scope", "$timeout", "$localStorage", "roleEnum", "uiAlertsService"];
    angular.module('settings.accounting').controller('settingsValAssumpController', ctrlFn);
})();
