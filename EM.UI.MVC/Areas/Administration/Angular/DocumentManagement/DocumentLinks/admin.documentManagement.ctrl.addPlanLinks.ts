namespace admin.documentManagement {

    class DocumentManagementAddGrantLinkController implements ng.IController {

        spinner: boolean;
        selectedRows = [];
        gridOptions: uiGrid.IGridOptionsOf<any>;
        excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "docMgmtSvc",
            "packageLinks",
            "packageType",
            "packageName",
        ];

        constructor(
            private readonly $uibModalInstance: any,
            private readonly docMgmtSvc: DocumentManagementService,
            private readonly packageLinks: Array<any>,
            private readonly packageType: documentPackages.PackageType,
            private readonly packageName: string,
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);

            if (this.isExerciseAgreement) {
                this.gridOptions = {
                    columnDefs: [
                        {
                            field: 'sequenceNumber',
                            displayName: 'Id #',
                            type: 'number',
                            visible: true,
                            width: 80,
                        },
                        {
                            field: 'planName',
                            displayName: 'Plan Name',
                            visible: true,
                        },
                        {
                            field: 'security.securityName',
                            displayName: 'Security Name',
                            visible: true,
                        },
                        {
                            field: 'effectiveDate',
                            displayName: 'Effective Date',
                            visible: true,
                            type: 'date',
                            cellFilter: 'companyDate'
                        },
                        {
                            field: 'currentReserveShares',
                            displayName: 'Current Reserve Shares',
                            visible: true,
                            type: 'number',
                            cellFilter: 'number',
                            cellClass: 'grid-align-number-right',
                            headerCellClass: 'grid-align-number-right-header'
                        },
                        {
                            field: 'packageName',
                            displayName: 'Linked To Package',
                            visible: true,
                            cellTemplate: '<div class="ui-grid-cell-contents"><a ng-if="!row.entity.isLinkedToThisPackage" ng-href="/em/Administration/DocumentManagement/DocumentPackageDetails/{{row.entity.packageId}}">{{COL_FIELD}}</a><span ng-if="row.entity.isLinkedToThisPackage">{{COL_FIELD}}</span></div>'
                        },
                    ],
                    enableCellEdit: false,
                    enableColumnMenus: false,
                };

                this.spinner = true;
                this.docMgmtSvc.getPlans()
                    .finally(() => this.spinner = false)
                    .then(results => {
                        this.gridOptions.data = results.data?.map(x => {
                            x.isLinkedToThisPackage = this.excludedIds.indexOf(x.id) >= 0;
                            x.isCheckboxRemoved = !!x.packageId || x.isLinkedToThisPackage;
                            if (x.isLinkedToThisPackage) {
                                x.packageName = this.packageName ? `${this.packageName} (this package)` : '(this package)';
                            }
                            return x;
                        });
                    });
            }
        }

        public get isExerciseAgreement() {
            return this.packageType === documentPackages.PackageType.ExerciseAgreement;
        }

        public closeModal() {
            this.$uibModalInstance.close();
        }

        public addSelectedPlans() {
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddPlanLinkController', DocumentManagementAddGrantLinkController);
    })();
}