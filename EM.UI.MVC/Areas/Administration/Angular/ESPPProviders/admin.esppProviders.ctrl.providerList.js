(function () {
    'use strict';

    angular.module("admin.esppProviders").controller("providerListController", ctrlFn);
    ctrlFn.$inject = ["esppProviderService", "$state", "uiAlertsService", "$confirm"];

    function ctrlFn(esppProviderService, $state, uiAlertsService, $confirm) {
        var me = this;
        me.providerService = esppProviderService;
        me.spinnerStatus = { active: true };
        me.selectedProviders = [];

        uiAlertsService.clearAlerts();

        // name of the page to be passed into the list page directive
        me.pageName = "Provider List";

        // data to be passed into the list page directive
        me.datasourcePromise = me.providerService.getProviderList();

        me.columnDefs = [
            {
                field: 'companyName', onClick: true, displayName: 'Broker Name', visible: true, enableFiltering: false, cellTemplate:
                    '<div class="ui-grid-cell-contents"><span class="highlight">{{row.entity.companyName}}</span></div>'
            },
            { field: 'relationship', displayName: 'Relationship', visible: true, enableFiltering: false },
            { field: 'importSchedule.window', displayName: 'Import Window', visible: true, enableFiltering: false },
            { field: 'importSchedule.scheduleSubCode', displayName: 'Import Frequency', visible: true, enableFiltering: false },
            { field: 'exportSchedule.window', displayName: 'Export Window', visible: true, enableFiltering: false },
            { field: 'exportSchedule.scheduleSubCode', displayName: 'Export Frequency', visible: true, enableFiltering: false }
        ];

        // this function will be called if any of the above columnDefs define onClick as true
        me.onclickColFunc = function (row, field) {
            if (field === 'companyName') {
                me.editEsppProvider(row);
            }
        }
        
        me.editEsppProvider = function (row) {
            $state.go('Configuration', { 'providerInfo': row });
        }

        // functions MUST appear above the action list due to hoisting issues
        me.editAction = function () {
            if (me.selectedProviders.length != 1) {
                $confirm({ text: "Please select a single provider entry to edit.", title: "Error" },
                    { size: "sm" });
                return;
            }

            if (me.selectedProviders.length == 1) {
                me.editEsppProvider(me.selectedProviders[0]);
            }
        };

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'EDIT PROVIDER',
                action: me.editAction,
                safeForReadOnly: false
            }
        ];
    }
})();