namespace admin.documentManagement {

    class DocumentManagementAddSecurityController implements ng.IController {

        spinner: boolean;
        selectedRows: [];
        gridOptions: uiGrid.IGridOptions;
        excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "docMgmtSvc",
            "uiGridConstants",
            "packageLinks",
            "packageName",
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly docMgmtSvc: DocumentManagementService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly packageLinks: Array<any>,
            private readonly packageName: string,
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);

            this.gridOptions = {
                columnDefs: [
                    {
                        field: "sequenceNumber",
                        displayName: "ID Number",
                        type: "number",
                    },
                    {
                        field: "displaySecurityName",
                        displayName: "Security Name",
                    },
                    {
                        field: "tickerSymbol",
                        displayName: "Ticker Symbol",
                    },
                    {
                        field: "dateCreated",
                        displayName: "Date Created",
                        cellFilter: "companyDate",
                        type: "date",
                        cellClass: "grid-align-center",
                        headerCellClass: "grid-align-center",
                    },
                    {
                        field: "generatedStockCert",
                        displayName: "Generated Stock Certificate",
                        cellFilter: "friendlyBoolFilter",
                        filterCellFiltered: true,
                        filter: {
                            type: this.uiGridConstants.filter.SELECT,
                            selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                        },
                    },
                    {
                        field: "packageName",
                        displayName: "Linked To Package",
                        cellTemplate: '<div class="ui-grid-cell-contents"><a ng-if="!row.entity.isLinkedToThisPackage" ng-href="/em/Administration/DocumentManagement/DocumentPackageDetails/{{row.entity.packageId}}">{{COL_FIELD}}</a><span ng-if="row.entity.isLinkedToThisPackage">{{COL_FIELD}}</span></div>'
                    },
                ],
                enableCellEdit: false,
                enableColumnMenus: false,
            };

            this.spinner = true;
            this.docMgmtSvc.getSecurities()
                .then(results => {
                    this.gridOptions.data = results.data?.map(x => {
                        x.isLinkedToThisPackage = !!this.packageLinks?.some(y => y.entityId === x.id);
                        x.isCheckboxRemoved = !x.generatedStockCert || !!x.packageId || x.isLinkedToThisPackage;
                        if (x.isLinkedToThisPackage) {
                            x.packageName = this.packageName ? `${this.packageName} (this package)` : '(this package)';
                        }
                        return x;
                    });
                }).finally(() => this.spinner = false);
        }

        get addSelectedDisabled() {
            return !this.selectedRows?.length;
        }

        closeModal() {
            this.$uibModalInstance.close();
        }

        addSelectedSecurities() {
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSecurityLinkController', DocumentManagementAddSecurityController);
    })();
}