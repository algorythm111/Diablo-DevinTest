namespace admin.status {
    class CImpLayoutModifyController {
        initialized: boolean = false;
        cImpLayoutId: number;
        layoutName: string;
        fileTypeId: number;
        tableRows: CustomImportMappingRow[] = [];
        mappingFields: settings.utilities.MappingField[] = [];
        customImportOperations: settings.utilities.CustomImportOperationType[] = [
            {
                name: "Insert",
                value: settings.utilities.CustomImportOperation.Insert
            },
            {
                name: "Update",
                value: settings.utilities.CustomImportOperation.Update
            },
            {
                name: "Insert and Update",
                value: settings.utilities.CustomImportOperation.InsertAndUpdate
            }
        ];
        selectedOperationType: settings.utilities.CustomImportOperation;
        connectorFileId: number;
        public static $inject: string[] = [
            "statusGateway",
            "$scope",
            "$uibModalInstance",
            "gatewaySvc",
            "cImplog",
            "$confirm"
        ];
        constructor(
            private readonly statusGateway,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly gatewaySvc,
            private readonly cImplog: CImpLog,
            private readonly $confirm
        ) {
            this.init();
        }
        //#region Methods: Private
        private init(): void {
            this.cImpLayoutId = this.cImplog.layoutId;
            this.layoutName = this.cImplog.layoutName;
            this.fileTypeId = this.cImplog.fileTypeId;
            var mappingFieldsPromise = this.statusGateway.getMappingFields(this.fileTypeId);
            mappingFieldsPromise.then((result) => {
                this.mappingFields = result.value;
                return this.statusGateway.getCustomImportLayoutById(this.cImpLayoutId);
            }).then((result) => {
                this.tableRows = result.value.layoutColumns.map(x => ({
                    selectedMappingField: this.mappingFields.find(mf => mf.id === x.columnId),
                    columnOrder: x.columnOrder,
                    title: x.title,
                    updateWithNull: x.updateWithNull
                }));
                this.selectedOperationType = result.value.operationType;
                this.connectorFileId = result.value.connectorFileId;
                this.initialized = true;
            });
        }
        //#endregion
        //#region Methods: Public
        public updateLayout(): void {
            var columnOrderSet = new Set(this.tableRows.map(x => x.columnOrder));
            if (columnOrderSet.size !== this.tableRows.length) {
                this.$confirm({ text: 'Column order must be unique.', title: 'Error' },
                    { size: 'sm' }, {})
                    .then(() => {
                        return;
                    });
                return;
            }
            var mappingFieldSet =
                new Set(this.tableRows.filter(x => x.selectedMappingField).map(x => x.selectedMappingField.id));
            if (mappingFieldSet.size !== this.tableRows.length) {
                this.$confirm({ text: 'Mapping fields must be unique.', title: 'Error' },
                    { size: 'sm' }, {})
                    .then(() => {
                        return;
                    });
                return;
            }
            var layout: CustomImportLayout = {
                fileTypeId: this.fileTypeId,
                layoutName: this.layoutName,
                connectorFileId: this.connectorFileId,
                operationType: this.selectedOperationType,
                layoutColumns: this.tableRows.filter(x => x.selectedMappingField).map((x, index) => {
                    return {
                        columnId: x.selectedMappingField.id,
                        columnOrder: x.columnOrder,
                        title: x.title,
                        updateWithNull: x.updateWithNull
                    };
                }),
                actionType: this.cImplog.actionType
            };
            this.initialized = false;
            var saveLayoutResultPromise = this.statusGateway.saveLayout(layout);
            saveLayoutResultPromise.then((res) => {
                this.$uibModalInstance.close(res);
            });
        }
        public close(): void {
            this.$confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title: 'Warning' },
                { size: 'sm' }, {})
                .then(() => {
                    this.$uibModalInstance.close(null);
                }, () => {
                    return;
                });
        }
        //#endregion
    }
    (function () {
        angular.module('admin.status')
            .controller('cImpLayoutModifyModalController', CImpLayoutModifyController);
    })();
}