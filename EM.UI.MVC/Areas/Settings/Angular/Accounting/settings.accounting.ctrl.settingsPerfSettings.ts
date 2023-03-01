(() => {
    interface AccordionSections {
        apf: boolean;
        epf:boolean;
        evf: boolean;
        flags:boolean;
    }

    const collapseAllText = "Collapse All";
    const expandAllText = "Expand All";

    function ctrlFn(accountingSvc: any, $timeout: ng.ITimeoutService, $localStorage: LocalStorageService, $scope: ng.IScope) {
        accountingSvc.isInitialized.initialized = true;
        
        this.accordions = {
            apf: true,
            evf: true,
            epf: true,
            flags: true
        } as AccordionSections;

        this.toggleAllText = collapseAllText;
        this.capTableAnalyticsEnabled = $localStorage["userProfileLocal"].capTableAnalyticsEnabled;

        this.toggleAll = (): void => {
            if (this.toggleAllText === collapseAllText) {
                this.accordions.apf = this.accordions.evf = this.accordions.epf = this.accordions.flags = false;
                this.toggleAllText = expandAllText;
            } else {
                this.accordions.apf = this.accordions.evf = this.accordions.epf = this.accordions.flags = true;
                this.toggleAllText = collapseAllText;
            }
        };

        // AngularJS 1.8.3 upgrade - hack to force ui-grid instances to resize themselves when
        // the ui-grid is inside an accordion/collapsible
        $scope.$watchCollection(
            () => { return this.accordions; },
            (newValue: AccordionSections, oldValue: AccordionSections) => {
                if ((newValue.apf && !oldValue.apf) || (newValue.epf && !oldValue.epf) || 
                    (newValue.evf && !oldValue.evf) || (newValue.flags && !oldValue.flags)) {
                    $(".ui-grid").delay(250).trigger("resize");
                }
            }
        );

        $timeout(() => { this.toggleAll(); }, 0);
    }

    ctrlFn.$inject = ["accountingSvc", "$timeout", "$localStorage", "$scope"];
    angular.module('settings.accounting').controller('settingsPerfSettings', ctrlFn);
})();
