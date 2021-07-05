(function () {
    angular.module("settings.util")
        .controller("settingsVestingTemplateListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["vestingTemplateSvc", "$scope", "uiAlertsService", "deleteService", "$state"];
    function ctrlFn(vestingTemplateSvc, $scope, uiAlertsService, deleteService, $state) {

        var vm = this;

        vm.templateSvc = vestingTemplateSvc;
        vm.pageName = "Vesting Schedule Template";

        vm.datasource = { data: [] };

        $scope.selectedTemplates = { rows: [] };

        vm.templateSvc.utilitiesMainService.isInitialized.intialized = true;

        vm.columnDefs = [
            {
                field: 'scheduleName',
                displayName: 'VESTING SCHEDULE TEMPLATE NAME',
                visible: true,
                enableColumnMenu: false
            },
            { field: 'numberOfSegments', displayName: 'SEGMENTS', visible: true, enableColumnMenu: false },
            {
                field: 'isDefault',
                displayName: 'DEFAULT',
                visible: true,
                enableColumnMenu: false,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center',
                cellTemplate: '<div class="checkbox">' +
                    '<input disabled type="checkbox" ng-model="row.entity.isDefault" ng-checked="{{COL_FIELD}}"/>' +
                    '<label></label>' +
                    '</div>'
            }
        ];

        //new template
        vm.newTemplate = function () {

            uiAlertsService.clearAlerts();

            vm.templateSvc.templateId = 0;
            vm.templateSvc.isNewTemplate = true;
            vm.templateSvc.templateDetail = {
                id: 0,
                scheduleName: '',
                description: '',
                isDefault: false,
                numberOfSegments: 1,
                vestingTemplateSegments: [
                    {
                        segmentNumber: 1,
                        vestFrequency: '',
                        periodicUnits: 1,
                        periodicUnitType: '',
                        vestingPercent: 100
                    }
                ]
            };
            $state.go("VestingTemplates.Details");
        };

        //delete templates
        vm.deleteTemplates = function () {

            uiAlertsService.clearAlerts();
            var isNeedConfirm = $scope.selectedTemplates.rows.some(function (row) {
                return row.isAwardDepend;
            });
            var template = $scope.selectedTemplates.rows.length > 1
                ? "vesting templates"
                : "vesting template";
            if (isNeedConfirm) {               

                var modifier = $scope.selectedTemplates.rows.length > 1 ? "these" : "this";

                deleteService.confirmAndDelete(
                    'Deleting ' + modifier + ' ' + template + ' will cause existing grants utilizing this template to show the vesting schedule name as Custom. Continue?',
                    'sm',
                    $scope.selectedTemplates.rows,
                    template,
                    vm,
                    vm.templateSvc.utilitiesMainService.isInitialized.intialized,
                    uiAlertsService,
                    deleteTemplate);
            }
            else {
                deleteService.delete(
                    $scope.selectedTemplates.rows,
                    template,
                    vm,
                    uiAlertsService,
                    deleteTemplate);
            }
            
        };

        function deleteTemplate(templateId) {
            return vm.templateSvc.deleteTemplate(templateId).catch(function (e) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(e);
                throw e;
            });
        }

        vm.reloadData = function () {
            vm.templateSvc.utilitiesMainService.isInitialized.intialized = false;
            var dataPromise = vm.templateSvc.getVestingTemplateList();
            vm.datasourcePromise = dataPromise;
            dataPromise.then(function () {
                $scope.selectedTemplates = { rows: [] };
                vm.templateSvc.utilitiesMainService.isInitialized.intialized = true;
            });
        }

        vm.viewDetail = function (rowEntity) {

            uiAlertsService.clearAlerts();

            vm.templateSvc.templateId = 0;
            vm.templateSvc.templateDetail = {
                id: 0,
                scheduleName: '',
                description: '',
                isDefault: false,
                numberOfSegments: 1,
                vestingTemplateSegments: [
                    {
                        segmentNumber: 1,
                        vestFrequency: '',
                        periodicUnits: 1,
                        periodicUnitType: '',
                        vestingPercent: 100
                    }
                ]
            };
            $state.go("VestingTemplates.Details", { id: rowEntity.id });
        };

        // action list to be passed into the list page directive
        vm.actionList = [
            {
                displayName: 'New Vesting Template',
                action: vm.newTemplate,
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: vm.deleteTemplates,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        var dataPromise = vm.templateSvc.getVestingTemplateList();
        vm.datasourcePromise = dataPromise;

        $scope.$watch('selectedTemplates.rows', function () {
            if ($scope.selectedTemplates.rows.length === 0) {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === 'DELETE SELECTED')
                        item.disabled = true;
                });
            }
            else {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === "DELETE SELECTED") {
                        item.disabled = false;
                    }
                });
            }
        });

    };
})();
