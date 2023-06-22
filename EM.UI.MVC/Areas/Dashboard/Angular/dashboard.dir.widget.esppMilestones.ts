module Dashboard {

    function controller(): void {
        const OPUrl = "/em/Administration/ESPPOfferingPeriods/Detail/";
        // bindings
        const vm = this;
        vm.isLoading = true;
        vm.data = [];

        this.$onInit = () : void => {
            this.dataPromise = this.datasourcepromise;

            (vm.dataPromise as ng.IPromise<any>).then((result: any) => {
                result.data.forEach((item: any) => {
                    const d = new Date(item.milestoneDate);
                    item.day = d.getDate();
                    item.month = moment(d).format("MMM");

                    if (item.category === 'O') {
                        item.url = `${OPUrl}${item.offeringPeriodId}#/Profile`;
                    } else if (item.category === 'P') {
                        item.url = `${OPUrl}${item.offeringPeriodId}#/PurchasePeriods/${item.ppepId}/Profile`;
                    } else if (item.category === "E") {
                        item.url = `${OPUrl}${item.offeringPeriodId}#/EnrollmentPeriods`;
                    }
                });

                vm.data = result.data;
            }).catch((error: any) => {
                //console.log(`Encountered a problem getting data: ${JSON.stringify(error)}`);
            }).finally(() => {
                vm.isLoading = false;
            });
        }
    }

    dashboardModule.directive("widgetEsppMilestones", 
        (): ng.IDirective => {
            return {
                restrict: 'EA',
                scope: {
                    // array of data that will be displayed in the grid
                    datasourcepromise: '=datasourcepromise'
                },
                controller: controller,
                controllerAs: 'vm',
                bindToController: true,
                templateUrl: "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.esppMilestones.html";
            }
        }
    );
}