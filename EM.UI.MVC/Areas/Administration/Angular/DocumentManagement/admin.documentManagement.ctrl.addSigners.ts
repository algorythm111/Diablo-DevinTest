namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSignersController', [
            "$scope",
            "$state",
            "docMgmtSvc",
            "$uibModalInstance",
            ($scope, $state, docMgmtSvc, $uibModalInstance) => new DocumentManagementAddSignersController($scope, $state, docMgmtSvc, $uibModalInstance)]);

        interface IDocumentManagementAddSignersControllerScope extends ng.IScope {
            addSignerSource: string,
            onSignerSourceSelectionChange: () => void,
            getParticipantsDataPager: () => void,
            participantDataPager: any;
            participantActionList: any;
            participantColumnDefs: any;
            dataTransformer: any;
            participantSelectedRows: [];
            addSelectedEquityholders: () => void
        }

        class DocumentManagementAddSignersController implements ng.IController {

            constructor(private $scope: IDocumentManagementAddSignersControllerScope,
                $state: any,
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any) {
                $scope.addSignerSource = "P";

                $scope.participantSelectedRows = [];

                this.$scope.participantColumnDefs = [
                    { field: "displayName", displayName: "NAME", visible: true, minWidth: 200, name: "NAME" },
                    { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true, name: "equityHolderCode" },
                    { field: "firstName", displayName: "FIRST NAME", visible: true, name: "firstName" },
                    { field: "middleName", displayName: "MIDDLE NAME", visible: true, name: "middleName" },
                    { field: "lastName", displayName: "LAST NAME", visible: true, name: "lastName" }
                ];

                this.$scope.onSignerSourceSelectionChange = this.onSignerSourceSelectionChange.bind(this);
                this.$scope.getParticipantsDataPager = this.getParticipantsDataPager.bind(this);
                this.$scope.dataTransformer = this.dataTransformer.bind(this);
                this.$scope.addSelectedEquityholders = this.addSelectedEquityholders.bind(this);

                this.$scope.participantDataPager = this.$scope.getParticipantsDataPager();

                this.$scope.participantActionList = [
                    {
                        displayName: "Add Selected",
                        action: this.$scope.addSelectedEquityholders,
                        disabled: false,
                        safeForReadOnly: false
                    }
                ];
            }

            private onSignerSourceSelectionChange(value) {
                console.log(value);
            }

            private getParticipantsDataPager() {
                return (pageSize, pageNum, theDate, filters) => {
                    var asOfDate = null;
                    if (angular.isUndefined(theDate)) {
                        if (angular.isUndefined(asOfDate)) {
                            theDate = new Date();
                        } else {
                            theDate = asOfDate;
                        }
                    }
                    var promise = this.docMgmtSvc.searchParticipants(pageSize, pageNum, theDate, filters);

                    return promise;
                }
            }

            private addSelectedEquityholders() {
                this.$uibModalInstance.close(this.$scope.participantSelectedRows);
            };

            // transforms the list page data after it has been received by the list page directive
            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(function (item) {
                    // modify data here
                    newData.push(item);
                });
                return newData;
            }

            private setCallingDataPagerFn(directiveFn) {
                let callingDataPagerDirFn = null;
                callingDataPagerDirFn = directiveFn;
            }



        }

    })();
}