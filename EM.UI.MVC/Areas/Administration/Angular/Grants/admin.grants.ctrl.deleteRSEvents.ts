(() => {
    class AdminGrantsDeleteRSEventsController implements ng.IController {
        public filterItems: any;
        public grantPackageCodeListOptions: any[];
        public results: any;

        static readonly $inject = ["$uibModalInstance", "grantService", "gatewaySvc", "$scope"];

        constructor(
            private readonly $uibModalInstance: any,
            private readonly grantService: any,
            private readonly gatewaySvc: any,
            private readonly $scope: any
        ) {
            this.grantService.isInitialized.intialized = false;

            this.filterItems = {
                fromDate: null,
                toDate: null,
                grantPackageCodeId: null,
                awardTypeCode: 'NonPerformanceRS',
                dateType: 'E'
            };

            this.grantPackageCodeListOptions = [];
            this.results = { alerts: [] };

            this.initGrantPackageCodeOptions();

            $scope.deleteEventFilterForm = {};
        }

        initGrantPackageCodeOptions() {
            const getPromise = this.grantService.getEventOptionsForRS();
            getPromise.then((result: any) => {
                const eventItems = this.gatewaySvc.propToArray(result.grantPackageCodes);
                eventItems.forEach((item: any) => {
                    item.id = item.id;
                    this.grantPackageCodeListOptions.push(item);
                });
                this.grantService.isInitialized.intialized = true;
            });
        }

        executeDelete() {
            const alert: IAlert = {} as IAlert;

            const activeForm = this.$scope.deleteEventFilterForm;
            if (activeForm.$invalid) {
                this.results.alerts = [{
                    type: "danger",
                    message: "There are missing fields required for save. See the tabs and fields indicated below."
                }];
                return;
            } else if (this.filterItems.fromDate.getTime() > this.filterItems.toDate.getTime()) {
                this.results.alerts = [{
                    type: "danger",
                    message: "From Date cannot be prior to To Date."
                }];
                return;
            } else {
                if (!this.filterItems.grantPackageCodeId) {
                    this.filterItems.grantPackageCodeId = 0;
                }

                const deletePromise = this.grantService.deleteEventsForRS(
                    this.filterItems.awardTypeCode,
                    this.filterItems.fromDate,
                    this.filterItems.toDate,
                    this.filterItems.grantPackageCodeId,
                    this.filterItems.dateType
                );

                deletePromise.then((result: any) => {
                    console.log(result);
                });
                deletePromise.catch((err: any) => {
                    console.error(err);
                });
                deletePromise.finally(() => {
                    this.grantService.isInitialized.intialized = true;
                    this.$uibModalInstance.close();
                });
            }
        }

        cancel() {
            this.$uibModalInstance.dismiss();
        }
    }

    angular.module('admin.grants').controller('adminGrantsDeleteRSEventsController', AdminGrantsDeleteRSEventsController);
})();