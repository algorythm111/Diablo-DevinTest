(function () {
    'use strict';
    angular.module("admin.status").controller("cImpLayoutModifyModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "cImplog", "$confirm","$log"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, cImplog, $confirm,$log) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.initialized = false;
        me.cImpLayoutId = cImplog.layoutId;
        me.layoutName = cImplog.layoutName;
        $log.log(cImplog);
        me.fileTypeId = cImplog.fileTypeId;
        me.tableRows = [];
        me.mappingFields = [];
        me.customImportOperations = [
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
        ]
        var mappingFieldsPromise = statusGateway.getMappingFields(me.fileTypeId);
        mappingFieldsPromise.then((result) => {
            me.mappingFields = result.value;
            return statusGateway.getCustomImportLayoutById(me.cImpLayoutId);
        }).then((result) => {
            me.tableRows = result.value.layoutColumns.map(x => ({
                selectedMappingField: me.mappingFields.find(mf => mf.id === x.columnId),
                columnOrder: x.columnOrder,
                title: x.title,
                updateWithNull: x.updateWithNull
            }));
            me.selectedOperationType = result.value.operationType;
            me.connectorFileId=result.value.connectorFileId;
            me.initialized = true;
        });
        me.updateLayout = function () {
            var columnOrderSet = new Set(me.tableRows.map(x => x.columnOrder));
            if(columnOrderSet.size !== me.tableRows.length) {
                $confirm({ text: 'Column order must be unique.', title: 'Error' },
                    { size: 'sm' }, {})
                    .then(() => {
                        return;
                    });
                return;
            }
            var mappingFieldSet =
                new Set(me.tableRows.filter(x => x.selectedMappingField).map(x => x.selectedMappingField.id));
            if (mappingFieldSet.size !== me.tableRows.length) {
                $confirm({ text: 'Mapping fields must be unique.', title: 'Error' },
                        { size: 'sm' }, {})
                    .then(() => {
                        return;
                    });
                return;
            }
            var layout = {
                fileTypeId: me.fileTypeId,
                layoutName: me.layoutName,
                connectorFileId: me.connectorFileId,
                operationType: me.selectedOperationType,
                layoutColumns: me.tableRows.filter(x => x.selectedMappingField).map((x, index) => {
                    return {
                        columnId: x.selectedMappingField.id,
                        columnOrder: x.columnOrder,
                        title: x.title,
                        updateWithNull: x.updateWithNull
                    };
                }),
                actionType: cImplog.actionType
            };
            var saveLayoutResultPromise = statusGateway.saveLayout(layout);
            saveLayoutResultPromise.then((res) => {
                $uibModalInstance.close(res);
            });
        }
        me.close = function () {
            $confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title: 'Warning' },
                    { size: 'sm' }, {})
                .then( () =>{
                    $uibModalInstance.close(null);
                },() =>{
                    return;
                });

        }
    }

})();