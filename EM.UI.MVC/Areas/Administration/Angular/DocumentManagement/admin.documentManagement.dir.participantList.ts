namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').directive('particpantSelectorList', [() => {
            var ddo: ng.IDirective = {
                restrict: "E",
                scope: {
                   selectedRows : "=",
                   onRowsSelection: "&"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.dir.participantList.html",
                controller: [
                    "$scope",
                    "$state",
                    "docMgmtSvc",
                    ($scope, $state, docMgmtSvc) => new ParticipantSelectorListDirective($scope, $state, docMgmtSvc)]
            };
            return ddo;
        }]);

        interface IParticipantSelectorListDirectiveScope extends ng.IScope {
            getParticipantsDataPager: () => void,
            participantDataPager: any;
            participantActionList: any;
            participantColumnDefs: any;
            dataTransformer: any;
            addSelectedEquityholders: () => void,
            onRowsSelection: (rows: any) => void,
            selectedRows: [];
        }

        class ParticipantSelectorListDirective implements ng.IController {

            constructor(private $scope: IParticipantSelectorListDirectiveScope,
                $state: any,
                private docMgmtSvc: IDocumentManagementService) {

                this.$scope.participantColumnDefs = [
                    { field: "displayName", displayName: "NAME", visible: true, minWidth: 200, name: "NAME" },
                    { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true, name: "equityHolderCode" },
                    { field: "firstName", displayName: "FIRST NAME", visible: true, name: "firstName" },
                    { field: "middleName", displayName: "MIDDLE NAME", visible: true, name: "middleName" },
                    { field: "lastName", displayName: "LAST NAME", visible: true, name: "lastName" }
                ];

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
                console.log("directive scope selected rows: ",this.$scope.selectedRows);
                this.$scope.onRowsSelection(this.$scope.selectedRows);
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